using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities; // تأكد من الـ namespace الصحيح
using SalesSystem.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Users.Commands.Register
{
    public class RegisterCommandHandler
    {
        private readonly IApplicationDbContext _context;

        public RegisterCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // ===== 1) Normalize للمدخلات =====
            var normalizedUsername = (request.Username ?? string.Empty).Trim().ToLowerInvariant();
            var normalizedEmail = (request.Email ?? string.Empty).Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(normalizedUsername))
                throw new InvalidOperationException("اسم المستخدم مطلوب.");

            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new InvalidOperationException("البريد الإلكتروني مطلوب.");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new InvalidOperationException("كلمة المرور مطلوبة.");

            // ===== 2) تحقق من عدم وجود مستخدم بنفس الاسم أو البريد =====
            var exists = await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.UsernameNormalized == normalizedUsername
                            || u.EmailNormalized == normalizedEmail, cancellationToken);

            if (exists)
                throw new InvalidOperationException("اسم المستخدم أو البريد الإلكتروني موجود مسبقًا.");

            // ===== 3) إنشاء المستخدم =====
            var user = new User
            {
                Username = request.Username.Trim(),
                UsernameNormalized = normalizedUsername,
                Email = request.Email.Trim(),
                EmailNormalized = normalizedEmail,
                FullName = (request.FullName ?? string.Empty).Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                // BCrypt يتولّى توليد الـ Salt داخليًا
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            // ===== 4) إضافة الأدوار (إن وُجدت) =====
            if (request.RoleIds != null && request.RoleIds.Any())
            {
                // اجلب الأدوار المطلوبة فقط وبطريقة غير متتبّعة
                var roles = await _context.Roles
                    .AsNoTracking()
                    .Where(r => request.RoleIds.Contains(r.Id) && r.IsActive)
                    .ToListAsync(cancellationToken);

                if (roles.Count != request.RoleIds.Distinct().Count())
                    throw new InvalidOperationException("بعض الأدوار المحددة غير موجودة أو غير مفعّلة.");

                user.UserRoles = new List<UserRole>();
                foreach (var role in roles)
                {
                    user.UserRoles.Add(new UserRole
                    {
                        RoleId = role.Id,
                        Role = role
                    });
                }
            }

            // ===== 5) حفظ =====
            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                // في حال كسر فهرس فريد (سباق بين طلبين متزامنين)
                // يمكنك فحص SqlException رقم الكود، أو ترجع رسالة عامة
                throw new InvalidOperationException("فشل إنشاء المستخدم بسبب تعارض فهرس فريد (اسم المستخدم/البريد).", ex);
            }

            return user.Id;
        }
    }

    // نموذج الأمر
    public record RegisterCommand(string Username, string Email, string Password, string? FullName, int[] RoleIds);
}