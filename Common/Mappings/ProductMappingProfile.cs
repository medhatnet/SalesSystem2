// 📁 SalesSystem.Application/Common/Mappings/ProductMappingProfile.cs
using AutoMapper;
using SalesSystem.Application.Features.Products.DTOs;
using SalesSystem.Domain.Entities.Inventory;
using System;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SalesSystem.Application.Common.Mappings;

/// <summary>
/// ملف تعيين تلقائي للمنتجات (AutoMapper Profile)
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        // تعيين من CreateProductDto إلى Product
        CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.Barcodes, opt => opt.Ignore()) // نتجاهل الباركود هنا لأنه يعالج في ال Command
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

        // تعيين من UpdateProductDto إلى Product
        CreateMap<UpdateProductDto, Product>()
            .ForMember(dest => dest.ProductCode, opt => opt.Ignore()) // لا نسمح بتعديل الكود
            .ForMember(dest => dest.StockQuantity, opt => opt.Ignore()) // الكمية تعدل من خلال حركات المخزون
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

        // تعيين من Product إلى ProductDto
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : null))
            .ForMember(dest => dest.PrimaryBarcode, opt => opt.MapFrom(src =>
                src.Barcodes.FirstOrDefault(b => b.IsPrimary) != null ?
                src.Barcodes.First(b => b.IsPrimary).BarcodeValue : null));
    }
}