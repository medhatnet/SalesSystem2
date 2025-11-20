using Microsoft.Extensions.Logging;

namespace SalesSystem.Application.Common.Logging
{
    /// <summary>
    /// تعريف ثابت للأحداث (EventId) لاستخدامها مع ILogger
    /// </summary>
    public static class AppLogEvents
    {
        // عام
        public static readonly EventId Start = new(1000, nameof(Start));
        public static readonly EventId Success = new(1001, nameof(Success));
        public static readonly EventId Validation = new(1002, nameof(Validation));
        public static readonly EventId NotFound = new(1003, nameof(NotFound));
        public static readonly EventId BusinessRule = new(1004, nameof(BusinessRule));
        public static readonly EventId Exception = new(1099, nameof(Exception));

        public static EventId DbSaveChanges { get; internal set; }

        // مجموعة مخصّصة للمدفوعات (اختياري للتنظيم)
        public static class Payments
        {
            public static readonly EventId Start = new(2000, "Payments.Start");
            public static readonly EventId Alloc = new(2001, "Payments.Allocation");
            public static readonly EventId Complete = new(2002, "Payments.Complete");
            public static readonly EventId Failed = new(2099, "Payments.Failed");
        }
    }
}