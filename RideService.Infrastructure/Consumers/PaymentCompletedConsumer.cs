using MassTransit;
using MediatR;
using RideService.Application.Commands;
using UrbanRide.Contracts.Events;

namespace RideService.Infrastructure.Consumers
{
    public class PaymentCompletedConsumer
        : IConsumer<PaymentCompleted>
    {
        private readonly IMediator _mediator;

        public PaymentCompletedConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(
            ConsumeContext<PaymentCompleted> context)
        {
            var message = context.Message;

            await _mediator.Send(
                new ConfirmerPaiementCommand(
                    message.CourseId,
                    message.PaiementId,
                    message.Montant),
                context.CancellationToken);
        }
    }
}