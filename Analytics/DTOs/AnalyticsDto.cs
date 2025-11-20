using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Analytics.DTOs
{
    public class SystemAnalyticsDto
    {
        public DateTime ReportDate { get; set; }
        public SystemStatsDto SystemStats { get; set; } = new SystemStatsDto();
        public PerformanceStatsDto PerformanceStats { get; set; } = new PerformanceStatsDto();
        public UserActivityDto UserActivity { get; set; } = new UserActivityDto();
        public BusinessMetricsDto BusinessMetrics { get; set; } = new BusinessMetricsDto();
    }

    public class SystemStatsDto
    {
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalInvoices { get; set; }
        public int TotalUsers { get; set; }
        public int ActiveSessions { get; set; }
        public decimal DatabaseSizeMB { get; set; }
    }

    public class PerformanceStatsDto
    {
        public decimal AverageResponseTime { get; set; }
        public int RequestsPerMinute { get; set; }
        public int ErrorRate { get; set; }
        public decimal UptimePercentage { get; set; }
        public decimal CpuUsage { get; set; }
        public decimal MemoryUsage { get; set; }
    }

    public class UserActivityDto
    {
        public int ActiveUsersToday { get; set; }
        public int NewUsersThisWeek { get; set; }
        public List<UserSessionDto> RecentSessions { get; set; } = new List<UserSessionDto>();
        public List<MostActiveUserDto> MostActiveUsers { get; set; } = new List<MostActiveUserDto>();
    }

    public class BusinessMetricsDto
    {
        public decimal MonthlyRecurringRevenue { get; set; }
        public decimal CustomerLifetimeValue { get; set; }
        public decimal CustomerAcquisitionCost { get; set; }
        public decimal ChurnRate { get; set; }
        public List<RevenueTrendDto> RevenueTrend { get; set; } = new List<RevenueTrendDto>();
    }

    public class UserSessionDto
    {
        public string Username { get; set; } = string.Empty;
        public DateTime LoginTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public string IpAddress { get; set; } = string.Empty;
    }

    public class MostActiveUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int InvoiceCount { get; set; }
        public int ActivityCount { get; set; }
    }

    public class RevenueTrendDto
    {
        public string Period { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public decimal Growth { get; set; }
    }
}