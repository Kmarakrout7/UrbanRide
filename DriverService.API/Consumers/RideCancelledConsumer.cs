using MassTransit;
using DriverService.API.Repositories;
using UrbanRide.Contracts.Events;

namespace DriverService.API.Consumers
{
    public class RideCancelledConsumer
        : IConsumer<RideCancelled>
    {
        private readonly IAffectationRepository _repository;

        public RideCancelledConsumer(
            IAffectationRepository repository)
        {
            _repository = repository;
        }

        public async Task Consume(
            ConsumeContext<RideCancelled> context)
        {
            await _repository.LibererAsync(
                context.Message.CourseId,
                true,
                context.CancellationToken);
        }
    }
}