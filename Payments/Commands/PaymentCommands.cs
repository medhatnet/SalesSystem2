// SalesSystem.Application/Features/Payments/Commands/PaymentCommands.cs
using MediatR;
using SalesSystem.Application.Features.Payments.DTDcs;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Payments.Commands
{
    public class CreatePaymentCommand : IRequest<int>
    {
        public CreatePaymentRequest Request { get; set; } = null!;
        public int UserId { get; set; }
    }

    public class ProcessPaymentCommand : IRequest<bool>
    {
        public int PaymentId { get; set; }
        public ProcessPaymentRequest Request { get; set; } = null!;
        public int UserId { get; set; }
    }

    public class AllocatePaymentCommand : IRequest<bool>
    {
        public int PaymentId { get; set; }
        public List<PaymentAllocationRequest> Allocations { get; set; } = new();
        public int UserId { get; set; }
    }

    public class CreateRefundCommand : IRequest<int>
    {
        public int PaymentId { get; set; }
        public CreateRefundRequest Request { get; set; } = null!;
        public int UserId { get; set; }
    }

    public class UpdatePaymentStatusCommand : IRequest<bool>
    {
        public int PaymentId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Reason { get; set; }
        public int UserId { get; set; }
    }

    public class CancelPaymentCommand : IRequest<bool>
    {
        public int PaymentId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}