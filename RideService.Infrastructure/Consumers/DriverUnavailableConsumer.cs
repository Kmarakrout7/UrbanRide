using MassTransit;
using MediatR;
using RideService.Application.Commands;
using UrbanRide.Contracts.Events;

namespace RideService.Infrastructure.Consumers
{
    public class DriverUnavailableConsumer
        : IConsumer<DriverUnavailable>
    {
        private readonly IMediator _mediator;

        public DriverUnavailableConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(
            ConsumeContext<DriverUnavailable> context)
        {
            await _mediator.Send(
                new ConducteurIndisponibleCommand(
                    context.Message.CourseId),
                context.CancellationToken);
        }
    }
}