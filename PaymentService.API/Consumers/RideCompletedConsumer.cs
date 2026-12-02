using MassTransit;
using PaymentService.API.Models;
using PaymentService.API.Repositories;
using UrbanRide.Contracts.Events;

namespace PaymentService.API.Consumers
{
    public class RideCompletedConsumer
        : IConsumer<RideCompleted>
    {
        private readonly IPaiementRepository _repository;

        private readonly ILogger<RideCompletedConsumer>
            _logger;

        public RideCompletedConsumer(
            IPaiementRepository repository,
            ILogger<RideCompletedConsumer> logger)
        {
            _repository = repository;

            _logger = logger;
        }

        public async Task Consume(
            ConsumeContext<RideCompleted> context)
        {
            var message = context.Message;

            _logger.LogInformation(
                "RideCompleted recu pour la course {CourseId}",
                message.CourseId);

            if (message.CourseId <= 0 ||
                message.ConducteurId <= 0 ||
                message.Montant < 0)
            {
                throw new InvalidOperationException(
                    "Evenement RideCompleted invalide.");
            }

            var paiement = new Paiement
            {
                CourseId = message.CourseId,

                Montant = message.Montant,

                DatePaiement = DateTime.UtcNow,

                Statut = "Effectue",

                ModePaiement = "Simulation"
            };

            paiement = await _repository
                .CreatePaiementAsync(
                    paiement,
                    context.CancellationToken);

            if (paiement.Montant != message.Montant)
            {
                throw new InvalidOperationException(
                    "Le montant du paiement existant " +
                    "ne correspond pas au montant recu.");
            }

            await context.Publish(
                new PaymentCompleted(
                    paiement.CourseId,
                    paiement.PaiementId,
                    paiement.Montant),
                context.CancellationToken);

            _logger.LogInformation(
                "Paiement {PaiementId} confirme pour " +
                "la course {CourseId}",
                paiement.PaiementId,
                paiement.CourseId);
        }
    }
}