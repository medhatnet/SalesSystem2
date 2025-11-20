namespace SalesSystem.Application.Features.Payments.DTOs
{
    /// <summary>
    /// طلب دفع بقيمة فقط على فاتورة معينة.
    /// </summary>
    public class CreateAmountOnlyPaymentRequest
    {
        public int SaleId { get; set; }                 // رقم الفاتورة
        public decimal Amount { get; set; }             // المبلغ المدفوع
        public int CreatedByUserId { get; set; }        // المستخدم الذي سجّل الدفع
        public string? Notes { get; set; }              // ملاحظات اختيارية
    }
}