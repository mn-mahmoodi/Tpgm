using Application.DTOs.Asset;
using Application.Interfaces.Common;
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
            // ===== AssetAttribute =====
            CreateMap<AssetAttributeEntity, AssetAttributeDto>()
                .ForMember(d => d.AssetName, o => o.MapFrom(s =>
                    s.Asset != null && s.Asset.Catalog != null
                        ? s.Asset.Catalog.Title + " " + s.Asset.Title
                        : (s.Asset != null ? s.Asset.AssetNumber : null)))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AttributeTypeName, o => o.MapFrom(s => s.AttributeType != null ? s.AttributeType.Name : null))
                .ForMember(d => d.AttributeValueName, o => o.MapFrom(s => s.AttributeValue != null ? s.AttributeValue.Name : null));
            CreateMap<AssetAttributeDto, AssetAttributeEntity>()
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.AttributeType, o => o.Ignore())
                .ForMember(d => d.AttributeValue, o => o.Ignore());

            // ===== AssetLocationHistory =====
            CreateMap<AssetLocationHistoryEntity, AssetLocationHistoryDto>()
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.HolderName, o => o.MapFrom(s =>
                    s.Holder != null && s.Holder.People != null
                        ? s.Holder.People.Name + " " + s.Holder.People.LastName
                        : null))
                .ForMember(d => d.ChangedByName, o => o.MapFrom(s => s.ChangedBy != null ? s.ChangedBy.UserName : null));

            // ===== Asset → AssetDto =====
            CreateMap<AssetEntity, AssetDto>()
                .ForMember(d => d.Components, o => o.MapFrom(s => s.Components))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : string.Empty))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.MaintenanceActivities, o => o.MapFrom(s => s.MaintenanceActivities))
                .ForMember(d => d.CurrentHolderName, o => o.MapFrom(s =>
                    s.CurrentHolder != null && s.CurrentHolder.People != null
                        ? s.CurrentHolder.People.Name + " " + s.CurrentHolder.People.LastName
                        : null));

            // ===== Asset → AssetListDto =====
            CreateMap<AssetEntity, AssetListDto>()
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : string.Empty))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.ConditionName, o => o.MapFrom(s =>
                    s.Condition.HasValue ? labels.GetTitle(s.Condition.Value) : null))
                .ForMember(d => d.PrimaryImageUrl, o => o.Ignore())
                .ForMember(d => d.ImageSource, o => o.Ignore());

            // ===== AssetDto → AssetEntity =====
            CreateMap<AssetDto, AssetEntity>()
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.CurrentHolder, o => o.Ignore())
                .ForMember(d => d.Transactions, o => o.Ignore())
                .ForMember(d => d.MaintenanceRecords, o => o.Ignore())
                .ForMember(d => d.Reservations, o => o.Ignore())
                .ForMember(d => d.Taggings, o => o.Ignore())
                .ForMember(d => d.Attributes, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivities, o => o.Ignore())
                .ForMember(d => d.Components, o => o.Ignore())
                .ForMember(d => d.ParentAsset, o => o.Ignore())
                .ForMember(d => d.ChildAssets, o => o.Ignore())
                .ForMember(d => d.StatusHistory, o => o.Ignore())
                .ForMember(d => d.LocationHistory, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.IsUnderWarranty, o => o.Ignore())
                .ForMember(d => d.AgeInDays, o => o.Ignore())
                .ForMember(d => d.RowVersion, o => o.Ignore());

            CreateMap<AssetListDto, AssetEntity>()
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.CurrentHolder, o => o.Ignore())
                .ForMember(d => d.Transactions, o => o.Ignore())
                .ForMember(d => d.MaintenanceRecords, o => o.Ignore())
                .ForMember(d => d.Reservations, o => o.Ignore())
                .ForMember(d => d.Taggings, o => o.Ignore())
                .ForMember(d => d.Attributes, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivities, o => o.Ignore())
                .ForMember(d => d.Components, o => o.Ignore())
                .ForMember(d => d.ParentAsset, o => o.Ignore())
                .ForMember(d => d.ChildAssets, o => o.Ignore())
                .ForMember(d => d.StatusHistory, o => o.Ignore())
                .ForMember(d => d.LocationHistory, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.IsUnderWarranty, o => o.Ignore())
                .ForMember(d => d.AgeInDays, o => o.Ignore())
                .ForMember(d => d.RowVersion, o => o.Ignore());

            // ===== AssetComponent =====
            CreateMap<AssetComponentEntity, AssetComponentDto>()
                .ForMember(d => d.CatalogItemId, o => o.MapFrom(s => s.CatalogId))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.CatalogItem != null ? s.CatalogItem.Code : null))
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s => s.CatalogItem != null ? s.CatalogItem.Title : null))
                .ForMember(d => d.ChildAssetNumber, o => o.MapFrom(s => s.ChildAsset != null ? s.ChildAsset.AssetNumber : null));

            CreateMap<AssetComponentDto, AssetComponentEntity>()
                .ForMember(d => d.CatalogId, o => o.MapFrom(s => s.CatalogItemId))
                .ForMember(d => d.ParentAsset, o => o.Ignore())
                .ForMember(d => d.CatalogItem, o => o.Ignore())
                .ForMember(d => d.ChildAsset, o => o.Ignore());

            // ===== AssetStatus =====
            CreateMap<AssetStatusHistoryEntity, AssetStatusDto>()
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.PreviousStatusName, o => o.MapFrom(s =>
                    s.PreviousStatus.HasValue ? labels.GetTitle(s.PreviousStatus.Value) : null))
                .ForMember(d => d.ChangeSourceTypeName, o => o.MapFrom(s => labels.GetTitle(s.ChangeSourceType)))
                .ForMember(d => d.ChangedByName, o => o.MapFrom(s => s.ChangedBy != null ? s.ChangedBy.UserName : null));

            CreateMap<CreateAssetStatusDto, AssetStatusHistoryEntity>()
                .ForMember(d => d.PreviousStatus, o => o.Ignore())
                .ForMember(d => d.ChangedAt, o => o.Ignore())
                .ForMember(d => d.ChangedBy, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.ActivityReport, o => o.Ignore())
                .ForMember(d => d.ActivityReportItem, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.SourceMaintenanceActivityResult, o => o.Ignore())
                .ForMember(d => d.ChecklistResults, o => o.Ignore())
                .ForMember(d => d.FromDate, o => o.Ignore())
                .ForMember(d => d.ToDate, o => o.Ignore());

            // ===== AssetTransaction =====
            CreateMap<AssetTransactionEntity, AssetTransactionDto>()
                .ForMember(d => d.AssetId, o => o.MapFrom(s => s.PhysicalAssetId))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s =>
                    s.Asset != null && s.Asset.Catalog != null ? s.Asset.Catalog.Title : null))
                .ForMember(d => d.MemberName, o => o.MapFrom(s =>
                    s.Member != null && s.Member.People != null
                        ? s.Member.People.Name + " " + s.Member.People.LastName
                        : null))
                .ForMember(d => d.TransactionTypeName, o => o.MapFrom(s => labels.GetTitle(s.TransactionType)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.ReturnDate, o => o.MapFrom(s => s.ActualReturnDate))
                .ForMember(d => d.Notes, o => o.MapFrom(s => s.CheckOutNotes))
                .ForMember(d => d.FineAmount, o => o.MapFrom(s => (decimal?)((s.LateFee ?? 0) + (s.DamageFee ?? 0) + (s.ProcessingFee ?? 0))))
                .ForMember(d => d.IsFineCleared, o => o.MapFrom(s => s.FeesPaid));

            CreateMap<AssetTransactionDto, AssetTransactionEntity>()
                .ForMember(d => d.PhysicalAssetId, o => o.MapFrom(s => s.AssetId))
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Member, o => o.Ignore())
                .ForMember(d => d.IssuedBy, o => o.Ignore())
                .ForMember(d => d.ReceivedBy, o => o.Ignore())
                .ForMember(d => d.Renewals, o => o.Ignore())
                .ForMember(d => d.Fines, o => o.Ignore())
                .ForMember(d => d.StatusChanges, o => o.Ignore())
                .ForMember(d => d.ActualReturnDate, o => o.MapFrom(s => s.ReturnDate))
                .ForMember(d => d.CheckOutNotes, o => o.MapFrom(s => s.Notes))
                .ForMember(d => d.FeesPaid, o => o.MapFrom(s => s.IsFineCleared))
                .ForMember(d => d.LateFee, o => o.Ignore())
                .ForMember(d => d.DamageFee, o => o.Ignore())
                .ForMember(d => d.ProcessingFee, o => o.Ignore());
        }
    }
}