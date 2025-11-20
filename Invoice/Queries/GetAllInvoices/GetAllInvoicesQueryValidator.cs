// Application/Features/Invoices/Queries/GetAllInvoices/GetAllInvoicesQueryValidator.cs
using FluentValidation;
using System;

namespace SalesSystem.Application.Features.Invoices.Queries.GetAllInvoices
{
    public class GetAllInvoicesQueryValidator : AbstractValidator<GetAllInvoicesQuery>
    {
        public GetAllInvoicesQueryValidator()
        {
            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(x => x.EndDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
                .WithMessage("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية");

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
                .WithMessage("تاريخ النهاية يجب أن يكون بعد أو يساوي تاريخ البداية");

            RuleFor(x => x.Status)
                .MaximumLength(50)
                .WithMessage("حالة الفاتورة يجب ألا تزيد عن 50 حرف");
        }
    }
}