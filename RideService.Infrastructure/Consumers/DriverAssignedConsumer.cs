using MassTransit;
using MediatR;
using RideService.Application.Commands;
using UrbanRide.Contracts.Events;

namespace RideService.Infrastructure.Consumers
{
    public class DriverAssignedConsumer
        : IConsumer<DriverAssigned>
    {
        private readonly IMediator _mediator;

        public DriverAssignedConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(
            ConsumeContext<DriverAssigned> context)
        {
            var message = context.Message;

            await _mediator.Send(
                new AffecterConducteurCommand(
                    message.CourseId,
                    message.ConducteurId),
                context.CancellationToken);
        }
    }
}