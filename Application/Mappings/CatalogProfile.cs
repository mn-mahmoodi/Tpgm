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
            CreateMap<CatalogCategoryEntity, WarehouseCatalogCategoryDto>()
                .ForMember(d => d.ParentName, o => o.MapFrom(s => s.Parent != null ? s.Parent.Name : null))
                .ForMember(d => d.Children, o => o.MapFrom(s =>
                    s.Children.Where(c => !c.IsDeleted).OrderBy(c => c.DisplayOrder).ToList()));

            CreateMap<WarehouseCatalogCategoryDto, CatalogCategoryEntity>()
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.Children, o => o.Ignore())
                .ForMember(d => d.CatalogItems, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore());

            // Catalog (Type/CirculationMode are enums → auto-maps)
            CreateMap<CatalogEntity, CatalogDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.SubCategoryName, o => o.MapFrom(s => s.SubCategory != null ? s.SubCategory.Name : null))
                .ForMember(d => d.AttributeValues, o => o.MapFrom(s => s.AttributeValues));

            CreateMap<CatalogDto, CatalogEntity>()
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.SubCategory, o => o.Ignore())
                .ForMember(d => d.PrimaryWarehouse, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore())
                .ForMember(d => d.Assets, o => o.Ignore())
                .ForMember(d => d.InventoryBalances, o => o.Ignore())
                .ForMember(d => d.BorrowingPolicies, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivities, o => o.Ignore());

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
        }
    }
}