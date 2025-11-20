using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Security;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler
    {
        private readonly IApplicationDbContext _context;
        private readonly IAccountLockoutService _lockoutService;

        public LoginCommandHandler(IApplicationDbContext context, IAccountLockoutService lockoutService)
        {
            _context = context;
            _lockoutService = lockoutService;
        }

        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken ct)
        {
            var normalizedUsername = (request.Username ?? string.Empty).Trim().ToLowerInvariant();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UsernameNormalized == normalizedUsername, ct);

            // لا تكشف إذا كان المستخدم غير موجود (تفادي enumeration)
            if (user == null)
                return LoginResult.Failed("اسم المستخدم أو كلمة المرور غير صحيحة.");

            // هل الحساب مقفول حالياً؟
            if (await _lockoutService.IsLockedAsync(user, ct))
            {
                var remaining = user.LockoutEndUtc!.Value - DateTime.UtcNow;
                var mins = Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes));
                return LoginResult.Failed($"تم قفل الحساب مؤقتًا. الرجاء المحاولة بعد {mins} دقيقة.");
            }

            // تحقق كلمة المرور
            var isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isValidPassword)
            {
                await _lockoutService.RegisterFailedAttemptAsync(user, request.IpAddress, ct);
                return LoginResult.Failed("اسم المستخدم أو كلمة المرور غير صحيحة.");
            }

            // نجاح: إعادة ضبط القفل
            await _lockoutService.ResetOnSuccessAsync(user, ct);

            // تابع إنشاء التوكن/الجلسة...
            var token = "JWT_OR_SESSION"; // مثال
            return LoginResult.Success(token);
        }
    }


    public class LoginResult
    {
        public bool Succeeded { get; init; }
        public string? Error { get; init; }
        public string? Token { get; init; }

        public static LoginResult Success(string token) => new() { Succeeded = true, Token = token };
        public static LoginResult Failed(string error) => new() { Succeeded = false, Error = error };
    }
}