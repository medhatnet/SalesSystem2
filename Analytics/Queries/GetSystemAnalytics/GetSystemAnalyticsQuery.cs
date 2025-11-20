using MediatR;
using SalesSystem.Application.Features.Analytics.DTOs;
using System;

namespace SalesSystem.Application.Features.Analytics.Queries.GetSystemAnalytics
{
    public class GetSystemAnalyticsQuery : IRequest<SystemAnalyticsDto>
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}