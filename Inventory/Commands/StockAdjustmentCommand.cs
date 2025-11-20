// SalesSystem.Application/Features/Inventory/Commands/StockAdjustmentCommands.cs
using MediatR;
using SalesSystem.Application.Features.Inventory.DTDcs;

namespace SalesSystem.Application.Features.Inventory.Commands
{
    public class CreateStockAdjustmentCommand : IRequest<int>
    {
        public CreateStockAdjustmentRequest Request { get; set; } = null!;
        public int UserId { get; set; }
    }

    public class UpdateStockAdjustmentStatusCommand : IRequest<bool>
    {
        public int AdjustmentId { get; set; }
        public UpdateStockAdjustmentStatusRequest Request { get; set; } = null!;
        public int UserId { get; set; }
    }

    public class DeleteStockAdjustmentCommand : IRequest<bool>
    {
        public int AdjustmentId { get; set; }
        public int UserId { get; set; }
    }
}