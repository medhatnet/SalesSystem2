using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using MediatR;
using FluentValidation;

namespace SalesSystem.Application.Behaviors
{
    /// <summary>
    /// سلوك التحقق من الطلبات عبر FluentValidation قبل تنفيذ الـ Handler.
    /// إن وُجدت أخطاء، يُرمى ValidationException واحد يحتوي كل الأخطاء.
    /// </summary>
    public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            // إن لم يوجد مُتحقّقون، أعبر مباشرة
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);

            // نفّذ كل المراجعات بالتوازي
            var results = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            // اجمع كل الأخطاء غير الفارغة
            var failures = results
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            // إن وُجدت أخطاء، ارْمِ استثناء FluentValidation القياسي
            if (failures.Count > 0)
            {
                // يمكنك تخصيص الرسالة، لكن تمرير الأخطاء يكفي
                throw new FluentValidation.ValidationException(failures);
            }

            // لا أخطاء → انتقل للخطوة التالية في الـ pipeline
            return await next();
        }
    }
}