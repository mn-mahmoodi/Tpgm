using Application.DTOs.Asset;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
using Core.Enums;

namespace Application.Mappings
{
    public class AssetProfile : Profile
    {
        public AssetProfile(IEnumLabelProvider labels)
        {
            // =========================================================
            //  Asset
            // =========================================================

            // Entity → Detail DTO
            CreateMap<AssetEntity, AssetDto>()
                .ForMember(d => d.CatalogCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.ParentAssetNumber, o => o.MapFrom(s => s.ParentAsset != null ? s.ParentAsset.AssetNumber : null))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.CurrentHolderName, o => o.MapFrom(s =>
                    s.CurrentHolder != null
                        ? s.CurrentHolder.Name + " " + s.CurrentHolder.LastName
                        : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.CriticalityName, o => o.MapFrom(s =>
                    s.Criticality.HasValue ? labels.GetTitle(s.Criticality.Value) : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.ConditionName, o => o.MapFrom(s =>
                    s.Condition.HasValue ? labels.GetTitle(s.Condition.Value) : null))
                .ForMember(d => d.LifecycleStateName, o => o.MapFrom(s =>
                    s.LifecycleState.HasValue ? labels.GetTitle(s.LifecycleState.Value) : null))
                .ForMember(d => d.OriginName, o => o.MapFrom(s => labels.GetTitle(s.Origin)))
                .ForMember(d => d.VisibilityName, o => o.MapFrom(s => labels.GetTitle(s.Visibility)))
                .ForMember(d => d.IsUnderWarranty, o => o.MapFrom(s => s.IsUnderWarranty));

            // Entity → List DTO
            CreateMap<AssetEntity, AssetListDto>()
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.ConditionName, o => o.MapFrom(s =>
                    s.Condition.HasValue ? labels.GetTitle(s.Condition.Value) : null))
                .ForMember(d => d.CriticalityName, o => o.MapFrom(s =>
                    s.Criticality.HasValue ? labels.GetTitle(s.Criticality.Value) : null));

            // Create DTO → Entity
            CreateMap<AssetCreateDto, AssetEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreateDate, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.ModifyDate, o => o.Ignore())
                .ForMember(d => d.ModifiedById, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.ParentAsset, o => o.Ignore())
                .ForMember(d => d.ChildAssets, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.CurrentHolder, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.LocationHistory, o => o.Ignore())
                .ForMember(d => d.StatusHistory, o => o.Ignore())
                .ForMember(d => d.Taggings, o => o.Ignore())
                .ForMember(d => d.Attributes, o => o.Ignore())
                .ForMember(d => d.Components, o => o.Ignore())
                .ForMember(d => d.Loans, o => o.Ignore())
                .ForMember(d => d.WorkOrders, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivities, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore())
                .ForMember(d => d.IsUnderWarranty, o => o.Ignore())
                .ForMember(d => d.AgeInDays, o => o.Ignore())
                .ForMember(d => d.RowVersion, o => o.Ignore())
                // KPIها معمولاً توسط Job به‌روز می‌شوند
                .ForMember(d => d.LastPMDate, o => o.Ignore())
                .ForMember(d => d.NextPMDate, o => o.Ignore())
                .ForMember(d => d.LastCorrectiveDate, o => o.Ignore())
                .ForMember(d => d.LastFailureDate, o => o.Ignore())
                .ForMember(d => d.CurrentOperatingHours, o => o.Ignore())
                .ForMember(d => d.TotalOperatingHours, o => o.Ignore())
                .ForMember(d => d.TotalFailureCount, o => o.Ignore())
                .ForMember(d => d.MTBFHours, o => o.Ignore())
                .ForMember(d => d.MTTRHours, o => o.Ignore())
                .ForMember(d => d.AvailabilityPercent, o => o.Ignore())
                .ForMember(d => d.TotalMaintenanceCost, o => o.Ignore())
                .ForMember(d => d.OpenWorkOrderCount, o => o.Ignore())
                .ForMember(d => d.LastCalibrationDate, o => o.Ignore())
                .ForMember(d => d.NextCalibrationDate, o => o.Ignore())
                .ForMember(d => d.KpiLastUpdated, o => o.Ignore());

            // Update DTO → Entity
            CreateMap<AssetUpdateDto, AssetEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CatalogId, o => o.Ignore()) // معمولاً تغییر نمی‌کند
                .ForMember(d => d.AssetNumber, o => o.Ignore()) // شماره دارایی ثابت است
                .ForMember(d => d.CreateDate, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.ParentAsset, o => o.Ignore())
                .ForMember(d => d.ChildAssets, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.CurrentHolder, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.LocationHistory, o => o.Ignore())
                .ForMember(d => d.StatusHistory, o => o.Ignore())
                .ForMember(d => d.Taggings, o => o.Ignore())
                .ForMember(d => d.Attributes, o => o.Ignore())
                .ForMember(d => d.Components, o => o.Ignore())
                .ForMember(d => d.Loans, o => o.Ignore())
                .ForMember(d => d.WorkOrders, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivities, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore())
                .ForMember(d => d.IsUnderWarranty, o => o.Ignore())
                .ForMember(d => d.AgeInDays, o => o.Ignore())
                .ForMember(d => d.RowVersion, o => o.Ignore())
                .ForMember(d => d.LastPMDate, o => o.Ignore())
                .ForMember(d => d.NextPMDate, o => o.Ignore())
                .ForMember(d => d.LastCorrectiveDate, o => o.Ignore())
                .ForMember(d => d.LastFailureDate, o => o.Ignore())
                .ForMember(d => d.CurrentOperatingHours, o => o.Ignore())
                .ForMember(d => d.TotalOperatingHours, o => o.Ignore())
                .ForMember(d => d.TotalFailureCount, o => o.Ignore())
                .ForMember(d => d.MTBFHours, o => o.Ignore())
                .ForMember(d => d.MTTRHours, o => o.Ignore())
                .ForMember(d => d.AvailabilityPercent, o => o.Ignore())
                .ForMember(d => d.TotalMaintenanceCost, o => o.Ignore())
                .ForMember(d => d.OpenWorkOrderCount, o => o.Ignore())
                .ForMember(d => d.LastCalibrationDate, o => o.Ignore())
                .ForMember(d => d.NextCalibrationDate, o => o.Ignore())
                .ForMember(d => d.KpiLastUpdated, o => o.Ignore());

            // =========================================================
            //  AssetAttribute
            // =========================================================

            CreateMap<AssetAttributeEntity, AssetAttributeDto>()
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AttributeTypeName, o => o.MapFrom(s => s.AttributeType != null ? s.AttributeType.Name : null))
                .ForMember(d => d.AttributeValueName, o => o.MapFrom(s => s.AttributeValue != null ? s.AttributeValue.Name : null));

            CreateMap<AssetAttributeCreateDto, AssetAttributeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.AttributeType, o => o.Ignore())
                .ForMember(d => d.AttributeValue, o => o.Ignore());

            // =========================================================
            //  AssetComponent
            // =========================================================

            CreateMap<AssetComponentEntity, AssetComponentDto>()
                .ForMember(d => d.ParentAssetNumber, o => o.MapFrom(s => s.ParentAsset != null ? s.ParentAsset.AssetNumber : null))
                .ForMember(d => d.ComponentTypeName, o => o.MapFrom(s => labels.GetTitle(s.ComponentType)))
                .ForMember(d => d.CatalogCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.ChildAssetNumber, o => o.MapFrom(s => s.ChildAsset != null ? s.ChildAsset.AssetNumber : null));

            CreateMap<AssetComponentCreateDto, AssetComponentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ParentAsset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.ChildAsset, o => o.Ignore());

            // =========================================================
            //  AssetTagging
            // =========================================================

            CreateMap<AssetTaggingEntity, AssetTaggingDto>()
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.TagTypeName, o => o.MapFrom(s => labels.GetTitle(s.TagType)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.TaggedByName, o => o.MapFrom(s => s.TaggedBy != null ? s.TaggedBy.UserName : null))
                .ForMember(d => d.VerifiedByName, o => o.MapFrom(s => s.VerifiedBy != null ? s.VerifiedBy.UserName : null));

            CreateMap<AssetTaggingCreateDto, AssetTaggingEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.TaggedBy, o => o.Ignore())
                .ForMember(d => d.VerifiedBy, o => o.Ignore())
                .ForMember(d => d.ToDate, o => o.Ignore())
                .ForMember(d => d.VerifiedById, o => o.Ignore())
                .ForMember(d => d.VerifiedDate, o => o.Ignore());

            // =========================================================
            //  AssetLocationHistory
            // =========================================================

            CreateMap<AssetLocationHistoryEntity, AssetLocationHistoryDto>()
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.HolderName, o => o.MapFrom(s =>
                    s.Holder != null
                        ? s.Holder.Name + " " + s.Holder.LastName
                        : null));

            // =========================================================
            //  AssetStatusHistory
            // =========================================================

            CreateMap<AssetStatusHistoryEntity, AssetStatusHistoryDto>()
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.PreviousStatusName, o => o.MapFrom(s =>
                    s.PreviousStatus.HasValue ? labels.GetTitle(s.PreviousStatus.Value) : null))
                .ForMember(d => d.ChangeSourceTypeName, o => o.MapFrom(s => labels.GetTitle(s.ChangeSourceType)));


            CreateMap<CreateAssetStatusDto, AssetStatusHistoryEntity>()
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.FromDate, o => o.MapFrom(_ => DateTime.UtcNow));

            CreateMap<AssetAttributeDto, AssetAttributeEntity>()
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.AttributeType, o => o.Ignore())
                .ForMember(d => d.AttributeValue, o => o.Ignore());

        }
    }
}