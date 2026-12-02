using MassTransit;
using DriverService.API.Repositories;
using UrbanRide.Contracts.Events;

namespace DriverService.API.Consumers
{
    public class RideRequestedConsumer
        : IConsumer<RideRequested>
    {
        private readonly IAffectationRepository _repository;

        public RideRequestedConsumer(
            IAffectationRepository repository)
        {
            _repository = repository;
        }

        public async Task Consume(
            ConsumeContext<RideRequested> context)
        {
            var message = context.Message;

            var affectation = await _repository
                .ReserverAsync(
                    message.CourseId,
                    context.CancellationToken);

            if (affectation.Statut == "Active" &&
                affectation.ConducteurId.HasValue)
            {
                await context.Publish(
                    new DriverAssigned(
                        message.CourseId,
                        affectation.ConducteurId.Value),
                    context.CancellationToken);
            }
            else if (affectation.Statut == "Indisponible")
            {
                await context.Publish(
                    new DriverUnavailable(
                        message.CourseId),
                    context.CancellationToken);
            }
        }
    }
}