using System;

namespace SalesSystem.Application.Features.Customers.Dtos
{
    public sealed class CustomerDto
    {
        public int Id { get; init; }
        public string? CustomerName { get; init; }
        public string? Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
        public string? CustomerType { get; init; }
        public string? CustomerCode { get; init; }
        public bool IsActive { get; init; }
        public decimal Balance { get; init; }
        public DateTime CreatedAt { get; init; }
        public int CustomerId { get; internal set; }
    }
}