using FleetOps.Order.Application.Abstractions;
using FleetOps.Order.Application.IntegrationEvents.Drivers.FleetOps.Order.Application.IntegrationEvents.Drivers;
using FleetOps.Order.Domain.Common;
using FleetOps.Order.Domain.Orders;
using FleetOps.Order.Domain.Outbox;
using MediatR;
using System.Text.Json;

namespace FleetOps.Order.Application.Orders.Commands.MarkOrderAsDelivered
{
    public sealed class MarkOrderAsDeliveredCommandHandler : IRequestHandler<MarkOrderAsDeliveredCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderRepository _orderRepository;
        private readonly IOutboxRepository _outboxRepository;

        public MarkOrderAsDeliveredCommandHandler(IUnitOfWork unitOfWork, IOrderRepository orderRepository, IOutboxRepository  outboxRepository)
        {
            _unitOfWork = unitOfWork;
            _orderRepository = orderRepository;
            _outboxRepository = outboxRepository;
        }

        public async Task<Result> Handle(MarkOrderAsDeliveredCommand request, CancellationToken cancellationToken)
        {
            
            if (request.OrderId == Guid.Empty) return OrderErrors.OrderIdRequired;

            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
            if (order is null) return OrderErrors.NotFound(request.OrderId);

            var result= order.MarkAsDelivered(request.DriverId);
            if (result.IsFailure) return result;

            var releaseDriver = new ReleaseDriverRequested(
                SagaId:Guid.Empty,
                OrderId:order.Id,
                DriverId:request.DriverId);
                
            var outbox = new OutboxMessage(
                nameof(ReleaseDriverRequested),
                JsonSerializer.Serialize(releaseDriver),
                DateTime.UtcNow);

            await _outboxRepository.AddAsync(outbox, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success;
        }
    }
}
