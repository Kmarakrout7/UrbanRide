using MassTransit;
using DriverService.API.Repositories;
using UrbanRide.Contracts.Events;

namespace DriverService.API.Consumers
{
    public class RideCompletedConsumer
        : IConsumer<RideCompleted>
    {
        private readonly IAffectationRepository _repository;

        public RideCompletedConsumer(
            IAffectationRepository repository)
        {
            _repository = repository;
        }

        public async Task Consume(
            ConsumeContext<RideCompleted> context)
        {
            await _repository.LibererAsync(
                context.Message.CourseId,
                false,
                context.CancellationToken);
        }
    }
}