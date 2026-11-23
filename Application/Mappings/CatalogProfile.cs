using Application.DTOs.Catalog;
using Application.DTOs.Common;
using Application.DTOs.Warehouse;
using AutoMapper;
using Core.Entities;

namespace Application.Mappings
{
    public class CatalogProfile : Profile
    {
        public CatalogProfile()
        {
            // CatalogCategory
            CreateMap<CatalogCategoryEntity, CatalogCategoryDto>()
                .ForMember(d => d.ParentName, o => o.MapFrom(s => s.Parent != null ? s.Parent.Name : null))
                .ForMember(d => d.Children, o => o.MapFrom(s =>
                    s.Children.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder).ToList()));

            CreateMap<CatalogCategoryDto, CatalogCategoryEntity>()
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.Children, o => o.Ignore())
                .ForMember(d => d.CatalogItems, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore());

            // Attribute
            CreateMap<AttributeEntity, AttributeDto>();
            CreateMap<AttributeDto, AttributeEntity>()
                .ForMember(d => d.AttributeValues, o => o.Ignore());

            // CatalogAttributeValue
            CreateMap<CatalogAttributeValueEntity, CatalogAttributeValueDto>()
                .ForMember(d => d.AttributeName, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.AttributeName : null))
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.DisplayName : null))
                .ForMember(d => d.DataType, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.DataType.ToString() : null));

            CreateMap<CatalogAttributeValueDto, CatalogAttributeValueEntity>()
                .ForMember(d => d.CatalogItem, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore());





            // ===== Entity → DTO =====
            CreateMap<CatalogEntity, CatalogDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.SubCategoryName, o => o.MapFrom(s => s.SubCategory != null ? s.SubCategory.Name : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.PrimaryWarehouseName, o => o.MapFrom(s => s.PrimaryWarehouse != null ? s.PrimaryWarehouse.Name : null))
                // فیلدهای read-only که از Enrich پر می‌شوند
                .ForMember(d => d.PrimaryImageUrl, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.MapFrom(s => s.AttributeValues));

            CreateMap<CatalogEntity, CatalogListDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.SubCategoryName, o => o.MapFrom(s => s.SubCategory != null ? s.SubCategory.Name : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.PrimaryWarehouseName, o => o.MapFrom(s => s.PrimaryWarehouse != null ? s.PrimaryWarehouse.Name : null))
                .ForMember(d => d.PrimaryImageUrl, o => o.Ignore());

            // ===== DTO → Entity =====
            CreateMap<CatalogCreateDto, CatalogEntity>()
                // فیلدهای سیستمی/حسابرسی دست نمی‌خورند
                .ForMember(e => e.Id, o => o.Ignore())
                .ForMember(e => e.CreateDate, o => o.Ignore())
                .ForMember(e => e.CreatedById, o => o.Ignore())
                .ForMember(e => e.ModifyDate, o => o.Ignore())
                .ForMember(e => e.ModifiedById, o => o.Ignore())
                .ForMember(e => e.VisibilityChangedDate, o => o.Ignore())
                .ForMember(e => e.VisibilityChangedById, o => o.Ignore())
                .ForMember(e => e.IsObsolete, o => o.Ignore())
                .ForMember(e => e.ObsoleteDate, o => o.Ignore())
                .ForMember(e => e.ReplacementCode, o => o.Ignore())
                .ForMember(e => e.IsSystemDefault, o => o.Ignore())
                // Navigationها را نادیده بگیر
                .ForMember(e => e.Category, o => o.Ignore())
                .ForMember(e => e.SubCategory, o => o.Ignore())
                .ForMember(e => e.PrimaryWarehouse, o => o.Ignore())
                .ForMember(e => e.OwnerOrgUnit, o => o.Ignore())
                .ForMember(e => e.VisibilityChangedBy, o => o.Ignore())
                .ForMember(e => e.AttributeValues, o => o.Ignore())
                .ForMember(e => e.Attachments, o => o.Ignore())
                .ForMember(e => e.Assets, o => o.Ignore())
                .ForMember(e => e.InventoryBalances, o => o.Ignore())
                .ForMember(e => e.BorrowingPolicies, o => o.Ignore())
                .ForMember(e => e.ChecklistAssignments, o => o.Ignore());

            // Update → Entity (فقط فیلدهای مجاز)
            CreateMap<CatalogUpdateDto, CatalogEntity>()
                .ForMember(e => e.Id, o => o.Ignore())
                .ForMember(e => e.Code, o => o.Ignore()) // Code معمولاً immutable
                .ForMember(e => e.CreateDate, o => o.Ignore())
                .ForMember(e => e.CreatedById, o => o.Ignore())
                .ForMember(e => e.ModifyDate, o => o.Ignore())
                .ForMember(e => e.ModifiedById, o => o.Ignore())
                .ForMember(e => e.VisibilityChangedDate, o => o.Ignore())
                .ForMember(e => e.VisibilityChangedById, o => o.Ignore())
                .ForMember(e => e.IsSystemDefault, o => o.Ignore())
                .ForMember(e => e.Category, o => o.Ignore())
                .ForMember(e => e.SubCategory, o => o.Ignore())
                .ForMember(e => e.PrimaryWarehouse, o => o.Ignore())
                .ForMember(e => e.OwnerOrgUnit, o => o.Ignore())
                .ForMember(e => e.VisibilityChangedBy, o => o.Ignore())
                .ForMember(e => e.AttributeValues, o => o.Ignore())
                .ForMember(e => e.Attachments, o => o.Ignore())
                .ForMember(e => e.Assets, o => o.Ignore())
                .ForMember(e => e.InventoryBalances, o => o.Ignore())
                .ForMember(e => e.BorrowingPolicies, o => o.Ignore())
                .ForMember(e => e.ChecklistAssignments, o => o.Ignore());
        }
    }
}