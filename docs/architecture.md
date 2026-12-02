
# Architecture du projet UrbanRide

## 1. Architecture générale

```mermaid
flowchart TB

    Admin["Administrateur"]
    Driver["Conducteur"]
    Passenger["Passager"]

    Admin --> Frontend
    Driver --> Frontend
    Passenger --> Frontend

    subgraph Docker["Environnement Docker Compose"]

        Frontend["Angular + Nginx<br/>Port 8088"]

        Gateway["Gateway.API<br/>Ocelot - Identity - JWT"]

        Frontend -->|HTTP REST / JWT| Gateway

        DS["DriverService.API"]
        PS["PricingService.API"]
        RS["RideService.API"]
        PMS["PaymentService.API"]

        Gateway -->|HTTP REST| DS
        Gateway -->|HTTP REST| PS
        Gateway -->|HTTP REST| RS
        Gateway -->|HTTP REST| PMS

        RS -->|HTTP - Estimation| PS

        RabbitMQ["RabbitMQ + MassTransit"]

        RS -->|RideRequested| RabbitMQ
        RabbitMQ -->|RideRequested| DS

        DS -->|DriverAssigned| RabbitMQ
        RabbitMQ -->|DriverAssigned| RS

        RS -->|RideCompleted| RabbitMQ
        RabbitMQ -->|RideCompleted| PMS
        RabbitMQ -->|RideCompleted| DS

        PMS -->|PaymentCompleted| RabbitMQ
        RabbitMQ -->|PaymentCompleted| RS

        subgraph SQL["SQL Server"]
            IdentityDb[("IdentityDb")]
            DriverDb[("DriverDb")]
            PricingDb[("PricingDb")]
            RideDb[("RideDb")]
            PaymentDb[("PaymentDb")]
        end

        Gateway --> IdentityDb
        DS --> DriverDb
        PS --> PricingDb
        RS --> RideDb
        PMS --> PaymentDb

    end

    classDef frontend fill:#FEE2E2,stroke:#DC2626,color:#111827
    classDef gateway fill:#DBEAFE,stroke:#2563EB,color:#111827
    classDef service fill:#D1FAE5,stroke:#059669,color:#111827
    classDef queue fill:#FFEDD5,stroke:#EA580C,color:#111827
    classDef database fill:#F1F5F9,stroke:#64748B,color:#111827

    class Frontend frontend
    class Gateway gateway
    class DS,PS,RS,PMS service
    class RabbitMQ queue
    class IdentityDb,DriverDb,PricingDb,RideDb,PaymentDb database
```

## 2. Communications synchrones

Les communications synchrones utilisent HTTP REST.

RideService communique avec PricingService afin
d'obtenir une estimation du prix d'une course.

Le Gateway communique avec les microservices
pour le routage et la verification des autorisations.

## 3. Communications asynchrones

| Evenement | Producteur | Consommateur |
|---|---|---|
| RideRequested | RideService | DriverService |
| DriverAssigned | DriverService | RideService |
| RideCompleted | RideService | PaymentService, DriverService |
| PaymentCompleted | PaymentService | RideService |

RabbitMQ assure le transport des evenements.
MassTransit facilite leur publication et leur consommation.

## 4. Scenario de bout en bout

```mermaid
sequenceDiagram
    actor P as Passager
    actor C as Conducteur
    participant G as Gateway
    participant R as RideService
    participant T as PricingService
    participant Q as RabbitMQ
    participant D as DriverService
    participant M as PaymentService

    P->>G: Demander une course
    G->>R: HTTP POST Course
    R->>T: Demander estimation
    T-->>R: Prix estime
    R->>R: Enregistrer la course
    R->>Q: RideRequested
    R-->>G: Course creee
    G-->>P: Confirmation

    Q-->>D: RideRequested
    D->>D: Rechercher conducteur disponible
    D->>Q: DriverAssigned
    Q-->>R: DriverAssigned
    R->>R: Enregistrer affectation

    C->>G: Consulter les missions
    G->>R: HTTP GET
    R-->>G: Missions du conducteur
    G-->>C: Course affectee

    C->>G: Demarrer la course
    G->>R: HTTP PATCH
    R->>R: Statut En cours
    R-->>G: Confirmation
    G-->>C: Course demarree

    C->>G: Terminer la course
    G->>R: HTTP PATCH
    R->>R: Statut Terminee
    R->>Q: RideCompleted

    Q-->>D: RideCompleted
    D->>D: Liberer le conducteur

    Q-->>M: RideCompleted
    M->>M: Creer paiement simule
    M->>Q: PaymentCompleted
    Q-->>R: PaymentCompleted
    R->>R: Paiement effectue

    P->>G: Consulter historique
    G->>R: HTTP GET
    R-->>G: Historique des courses
    G-->>P: Course terminee et payee
```

## 5. Organisation de RideService

RideService est organise selon les principes
de la Clean Architecture.

```mermaid
flowchart TB

    API["RideService.API"]
    Application["RideService.Application<br/>CQRS - MediatR"]
    Domain["RideService.Domain<br/>Entites et regles metier"]
    Infrastructure["RideService.Infrastructure<br/>EF Core - Repositories - Unit of Work"]
    Database[("RideDb")]

    API --> Application
    API --> Infrastructure
    Application --> Domain
    Infrastructure --> Application
    Infrastructure --> Domain
    Infrastructure --> Database
```

## 6. Securite

Le Gateway centralise l'authentification avec Identity
et controle les autorisations grace aux tokens JWT.

Les trois roles sont Admin, Conducteur et Passager.

Les microservices sont accessibles sur le reseau
interne Docker.

Le frontend utilise des guards et un intercepteur HTTP.

## 7. Deploiement

Les huit conteneurs sont :

- frontend
- gateway
- driver
- pricing
- ride
- payment
- rabbitmq
- sqlserver

Le deploiement est realise avec Docker Compose.
