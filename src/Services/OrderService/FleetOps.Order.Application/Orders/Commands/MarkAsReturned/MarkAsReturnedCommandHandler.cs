using FleetOps.Order.Application.Abstractions;
using FleetOps.Order.Application.Common;
using FleetOps.Order.Application.IntegrationEvents.Drivers.FleetOps.Order.Application.IntegrationEvents.Drivers;
using FleetOps.Order.Application.Orders.Commands.MarkDeliveryFailed;
using FleetOps.Order.Domain.Common;
using FleetOps.Order.Domain.Orders;
using FleetOps.Order.Domain.Outbox;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FleetOps.Order.Application.Orders.Commands.MarkAsReturned
{
    public sealed class MarkAsReturnedCommandHandler : IRequestHandler<MarkAsReturnedCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderRepository _orderRepository;
        private readonly IOutboxRepository _outboxRepository;

        public MarkAsReturnedCommandHandler(IUnitOfWork unitOfWork, IOrderRepository orderRepository, IOutboxRepository outboxRepository)
        {
            _unitOfWork = unitOfWork;
            _orderRepository = orderRepository;
            _outboxRepository  = outboxRepository;
        }

        public async Task<Result> Handle(MarkAsReturnedCommand request, CancellationToken cancellationToken)
        {
            if (request.OrderId == Guid.Empty) return OrderErrors.OrderIdRequired;

            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
            if (order is null) return OrderErrors.NotFound(request.OrderId);

            var result= order.MarkAsReturned(request.DriverId);
            if (result.IsFailure) return result;

            var releaseDriver=new ReleaseDriverRequested(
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
