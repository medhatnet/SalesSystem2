using System;

namespace SalesSystem.Application.Features.Inventory.DTOs
{
    /// <summary>
    /// عنصر واحد في كارت الصنف: يمثل حركة مخزون
    /// </summary>
    public class StockCardEntryDto
    {
        /// <summary>معرّف الحركة</summary>
        public long MovementId { get; set; }

        /// <summary>تاريخ الحركة</summary>
        public DateTime MovementDate { get; set; }

        /// <summary>نوع الحركة: In / Out / Adjustment / Transfer</summary>
        public string MovementType { get; set; } = string.Empty;

        /// <summary>معرّف مخزن المصدر</summary>
        public int WarehouseId { get; set; }

        /// <summary>اسم مخزن المصدر</summary>
        public string WarehouseName { get; set; } = string.Empty;

        /// <summary>معرّف مخزن الوجهة (للتحويل فقط)</summary>
        public int? ToWarehouseId { get; set; }

        /// <summary>اسم مخزن الوجهة (للتحويل فقط)</summary>
        public string? ToWarehouseName { get; set; }

        /// <summary>الكمية المتحركة</summary>
        public decimal Quantity { get; set; }

        /// <summary>تكلفة الوحدة (لأغراض التحليل/التقارير)</summary>
        public decimal UnitCost { get; set; }

        /// <summary>إجمالي التكلفة = Quantity * UnitCost</summary>
        public decimal TotalCost { get; set; }

        /// <summary>نوع المستند المصدر (نصي)</summary>
        public string SourceDocument { get; set; } = string.Empty;

        /// <summary>رقم مرجعي مثل رقم الفاتورة/التحويل</summary>
        public string? ReferenceNumber { get; set; }

        /// <summary>ملاحظات الحركة</summary>
        public string? Notes { get; set; }
    }
}