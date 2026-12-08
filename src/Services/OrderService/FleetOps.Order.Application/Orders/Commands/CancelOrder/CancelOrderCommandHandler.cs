using FleetOps.Order.Application.Abstractions;
using FleetOps.Order.Application.IntegrationEvents.Drivers.FleetOps.Order.Application.IntegrationEvents.Drivers;
using FleetOps.Order.Domain.Common;
using FleetOps.Order.Domain.Orders;
using FleetOps.Order.Domain.Outbox;
using MediatR;

namespace FleetOps.Order.Application.Orders.Commands.CancelOrder
{
    public sealed class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderRepository _orderRepository;
        private readonly IOutboxRepository _outboxRepository;

        public CancelOrderCommandHandler(IUnitOfWork unitOfWork, IOrderRepository orderRepository,IOutboxRepository outboxRepository )
        {
            _unitOfWork = unitOfWork;
            _orderRepository = orderRepository;
            _outboxRepository = outboxRepository;
        }

        public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            if (request.OrderId == Guid.Empty) return OrderErrors.OrderIdRequired;

            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
            if (order is null) return OrderErrors.NotFound(request.OrderId);


            var result=  order.Cancel(request.Reason);
            if (result.IsFailure) return result;
            if(order.DriverId.HasValue)
            {
                var releaseDriver = new ReleaseDriverRequested(
                    SagaId:Guid.Empty,
                    OrderId:order.Id,
                    DriverId:order.DriverId.Value);

                var outbox = new OutboxMessage(
                    nameof(ReleaseDriverRequested),
                    System.Text.Json.JsonSerializer.Serialize(releaseDriver),
                    DateTime.UtcNow);
                await _outboxRepository.AddAsync(outbox, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success;
        }
    }
}
