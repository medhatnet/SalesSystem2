using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Categories.Commands.DeleteCategory
{
    public sealed class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        public DeleteCategoryCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
            if (entity is null) return false;

            // إن كان هناك منتجات مرتبطة بهذه الفئة، قد يمنع FK الحذف
            var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == request.Id, ct);
            if (hasProducts)
                throw new InvalidOperationException("Cannot delete a category that has products. Disable it instead.");

            _db.Categories.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}