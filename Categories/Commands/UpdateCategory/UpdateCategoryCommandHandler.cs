using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        public UpdateCategoryCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(UpdateCategoryCommand request, CancellationToken ct)
        {
            var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
            if (entity is null) throw new KeyNotFoundException($"Category {request.Id} not found.");

            // تفرد الاسم إن تغيّر
            var nameTaken = await _db.Categories
                .AnyAsync(c => c.Id != request.Id && c.Name == request.Name, ct);
            if (nameTaken) throw new InvalidOperationException($"Category '{request.Name}' already exists.");

            if (request.ParentId.HasValue)
            {
                var parentExists = await _db.Categories.AnyAsync(c => c.Id == request.ParentId.Value, ct);
                if (!parentExists) throw new KeyNotFoundException($"Parent category {request.ParentId} not found.");
            }

            entity.Name = request.Name.Trim();
            entity.Description = request.Description?.Trim();
            entity.IsActive = request.IsActive;
            // entity.ParentId = request.ParentId;  ← إن كان متاحًا في الكيان

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}