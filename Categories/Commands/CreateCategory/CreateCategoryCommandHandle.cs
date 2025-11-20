using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly IApplicationDbContext _db;
        public CreateCategoryCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            // تأكد من تفرد الاسم
            var exists = await _db.Categories.AnyAsync(c => c.Name == request.Name, ct);
            if (exists) throw new InvalidOperationException($"Category '{request.Name}' already exists.");

            // تحقق Parent إن وُجد
            if (request.ParentId.HasValue)
            {
                var parentExists = await _db.Categories.AnyAsync(c => c.Id == request.ParentId.Value, ct);
                if (!parentExists) throw new KeyNotFoundException($"Parent category {request.ParentId} not found.");
            }

            var entity = new Domain.Entities.Category
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                // ParentId = request.ParentId  ← إن كان متاحًا في الكيان
            };

            await _db.Categories.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity.Id;
        }
    }
}