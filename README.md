
# UrbanRide — Covoiturage urbain à la demande

## 1. Présentation du projet

UrbanRide est une application de covoiturage urbain à la demande,
développée dans le cadre du projet académique .NET Microservices
(Sujet 5).

L'application permet aux passagers de demander des courses,
aux conducteurs de gérer leur disponibilité et leurs missions,
et aux administrateurs de gérer les données de la plateforme.

La solution repose sur une architecture microservices intégrant
des communications synchrones et asynchrones.

## 2. Objectifs

- Gérer les conducteurs et leurs véhicules.
- Gérer les zones géographiques et les tarifs.
- Estimer le prix des courses.
- Affecter automatiquement un conducteur disponible.
- Gérer le cycle de vie des courses.
- Simuler automatiquement les paiements.
- Sécuriser les accès selon les rôles des utilisateurs.
- Consulter les historiques avec pagination.
- Déployer l'ensemble de la solution avec Docker Compose.

## 3. Technologies utilisées

### Backend

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT
- Ocelot API Gateway
- AutoMapper
- RabbitMQ
- MassTransit
- MediatR

### Frontend

- Angular
- TypeScript
- HTML
- SCSS
- Reactive Forms
- HttpClient
- Intercepteurs HTTP
- Guards

### Déploiement et outils

- Docker
- Docker Compose
- Nginx
- Visual Studio
- Visual Studio Code
- Swagger
- Postman
- Git

## 4. Architecture générale

La solution est composée de quatre microservices métier,
d'un API Gateway et d'une application frontend Angular.

Le Gateway constitue le point d'entrée des API.

Chaque microservice métier possède sa propre base de données.

Les communications synchrones sont réalisées via HTTP,
tandis que les communications asynchrones utilisent RabbitMQ.

## 5. Structure de la solution

    UrbanRide/
    |
    |-- DriverService.API/
    |-- PricingService.API/
    |
    |-- RideService.Domain/
    |-- RideService.Application/
    |-- RideService.Infrastructure/
    |-- RideService.API/
    |
    |-- PaymentService.API/
    |-- Gateway.API/
    |-- UrbanRide.Contracts/
    |
    |-- UrbanRide.Frontend/
    |-- docker/
    |
    |-- Dockerfile.backend
    |-- docker-compose.yml
    |-- .dockerignore
    |-- .gitignore
    |-- README.md

## 6. Description des microservices

### DriverService

Responsabilités :

- Gestion des conducteurs.
- Gestion des véhicules.
- Gestion de la disponibilité.
- Affectation automatique des conducteurs.
- Libération des conducteurs après la fin des courses.

Base de données : DriverDb.

### PricingService

Responsabilités :

- Gestion des zones.
- Gestion des tarifs.
- Estimation du prix des courses.

Base de données : PricingDb.

### RideService

Responsabilités :

- Création des demandes de course.
- Communication avec PricingService.
- Gestion des affectations.
- Gestion des statuts des courses.
- Consultation des historiques.
- Suivi de l'état des paiements.

Base de données : RideDb.

### PaymentService

Responsabilités :

- Consommation des événements RideCompleted.
- Création des paiements simulés.
- Publication des événements PaymentCompleted.
- Consultation des paiements.

Base de données : PaymentDb.

### Gateway

Responsabilités :

- Authentification des utilisateurs.
- Gestion des comptes avec ASP.NET Core Identity.
- Génération des tokens JWT.
- Autorisation selon les rôles.
- Routage des requêtes vers les microservices.
- Vérification des droits d'accès aux ressources.
- Création coordonnée des comptes conducteurs.

Base de données : IdentityDb.

## 7. Communications interservices

### Communication synchrone

RideService communique avec PricingService via HTTP
pour obtenir une estimation du prix de la course.

Le Gateway communique également avec les services
nécessaires à la vérification des droits d'accès
et à la création des profils conducteurs.

### Communications asynchrones

RabbitMQ assure la transmission des événements métier.

| Événement | Producteur | Consommateur |
|---|---|---|
| RideRequested | RideService | DriverService |
| DriverAssigned | DriverService | RideService |
| RideCompleted | RideService | PaymentService et DriverService |
| PaymentCompleted | PaymentService | RideService |

## 8. Rôles des utilisateurs

### Administrateur

- Gérer les conducteurs et leurs comptes.
- Gérer les véhicules.
- Gérer les zones.
- Gérer les tarifs.
- Consulter les paiements.

### Conducteur

- Se connecter à son espace personnel.
- Gérer sa disponibilité.
- Consulter ses missions.
- Démarrer une course.
- Terminer une course.
- Consulter son historique.

### Passager

- Créer un compte.
- Se connecter.
- Estimer le prix d'une course.
- Demander une course.
- Suivre son statut.
- Consulter son historique.
- Consulter ses paiements.

## 9. Sécurité

L'authentification repose sur ASP.NET Core Identity
et les tokens JWT.

Trois rôles sont définis :

- Admin
- Conducteur
- Passager

Le Gateway applique les règles d'autorisation.

Le frontend utilise des guards pour protéger les routes
et un intercepteur HTTP pour transmettre le token JWT.

Les mots de passe sont stockés sous forme de hachage
par ASP.NET Core Identity.

## 10. Patterns et organisation du code

La solution utilise notamment :

- Repository Pattern
- Data Transfer Objects (DTO)
- AutoMapper
- Injection de dépendances
- Clean Architecture pour RideService
- Unit of Work
- CQRS
- MediatR

RideService est organisé en quatre couches :

- Domain
- Application
- Infrastructure
- API

## 11. Prérequis

- Docker Desktop
- Docker Compose
- Git

Pour le développement local :

- SDK .NET 10
- Node.js
- npm
- Visual Studio ou Visual Studio Code

## 12. Configuration

Créer le fichier .env à la racine du projet
avec les variables nécessaires à Docker Compose.

Les informations sensibles doivent être configurées
localement et ne doivent pas être publiées sur Git.

## 13. Lancement avec Docker Compose

Depuis la racine du projet :

    docker compose up -d --build --wait

Vérifier les conteneurs :

    docker compose ps

Consulter les journaux :

    docker compose logs --tail=100

Arrêter l'application :

    docker compose down

Les données sont conservées dans les volumes Docker.

## 14. Services Docker

| Service | Responsabilité |
|---|---|
| sqlserver | Bases de données |
| rabbitmq | Messagerie asynchrone |
| driver | Gestion des conducteurs |
| pricing | Gestion des tarifs |
| ride | Gestion des courses |
| payment | Gestion des paiements |
| gateway | Authentification et routage |
| frontend | Interface Angular |

## 15. Accès à l'application

| Interface | Adresse |
|---|---|
| Application UrbanRide | http://localhost:8088 |
| API via Gateway | http://localhost:8088/api |
| RabbitMQ Management | http://localhost:15673 |

Les microservices communiquent sur le réseau interne Docker.

## 16. Comptes de démonstration

| Rôle | Email |
|---|---|
| Admin | admin@urbanride.test |
| Conducteur initial | conducteur@urbanride.test |

Les mots de passe des comptes initialisés sont définis
dans la configuration locale.

Un administrateur peut créer de nouveaux conducteurs
depuis son dashboard.

Les passagers peuvent créer leurs comptes directement
depuis la page d'inscription.

## 17. Scénario de démonstration

1. Se connecter en tant qu'administrateur.
2. Créer un conducteur avec son compte utilisateur.
3. Ajouter un véhicule au conducteur.
4. Créer une zone et un tarif.
5. Se connecter en tant que conducteur.
6. Activer la disponibilité.
7. Créer un compte passager.
8. Estimer le prix d'une course.
9. Demander une course.
10. Vérifier l'affectation automatique du conducteur.
11. Démarrer la course.
12. Terminer la course.
13. Vérifier la création automatique du paiement.
14. Consulter les historiques et les paiements.

## 18. Tests

Les tests fonctionnels portent sur :

- Les opérations CRUD.
- L'authentification et les autorisations.
- L'isolation des données entre les utilisateurs.
- La pagination.
- L'estimation des tarifs.
- L'affectation automatique.
- Le cycle de vie des courses.
- Les communications RabbitMQ.
- Le paiement simulé.
- Le lancement avec Docker Compose.

## 19. Conclusion

UrbanRide illustre la mise en œuvre d'une architecture
microservices sécurisée combinant des API REST,
des communications événementielles, des bases de
données indépendantes et une interface web Angular.

Le projet couvre le scénario métier de covoiturage
urbain, depuis la demande de course jusqu'à la
génération automatique du paiement simulé.

## Documentation technique

- [Diagrammes d'architecture et communications](docs/architecture.md)


## Collection Postman

La collection Postman permet de tester les API
UrbanRide via le Gateway.

- [Télécharger la collection Postman](postman/UrbanRide.postman_collection.json)

Adresse du Gateway : http://localhost:8088/api

Configurer les variables d'authentification avant
d'exécuter les requêtes.

## 20. Réalisation

Projet académique .NET Microservices.

Sujet 5 : Covoiturage urbain à la demande.

Réalisé par :

- [Akrout kmar]
- [Dammak yassine ]

Année universitaire : 2026-2027.
