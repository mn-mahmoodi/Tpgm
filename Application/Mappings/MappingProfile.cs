using Application.DTOs;
using Application.DTOs.Asset;
using Application.DTOs.Auth;
using Application.DTOs.Catalog;
using Application.DTOs.Common;
using Application.DTOs.HSE;
using Application.DTOs.Library;
using Application.DTOs.Maintenance;
using Application.DTOs.OperationReport;
using Application.DTOs.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Generic mapping for all entities to their DTOs
            CreateMap(typeof(BaseEntity<>), typeof(BaseDto<>))
                .ForMember("Id", opt => opt.MapFrom("Id")); // Explicitly map Id

            // User mappings - using Identity User, mapping from People entity
            CreateMap<UserEntity, UserDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.People != null ? src.People.Email ?? src.Email ?? string.Empty : src.Email ?? string.Empty))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.People != null ? src.People.Name : string.Empty))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.People != null ? src.People.LastName : string.Empty))
                .ForMember(dest => dest.Roles, opt => opt.Ignore()); // Roles are handled separately via UserManager

            // UserRegisterDto is handled directly in AuthService using UserManager, no mapping needed

            // Attachment mappings
            CreateMap<AttachmentEntity, AttachmentDto>();
                //.ForMember(dest => dest.FileUrl, opt => opt.MapFrom(src => $"/api/attachments/{src.Id}/download"));

            CreateMap<AttachmentDto, AttachmentEntity>()
                .ForMember(dest => dest.ReferenceTypeId, opt => opt.MapFrom(src => src.ReferenceTypeId))
                .ForMember(dest => dest.AttachmentTypeId, opt => opt.MapFrom(src => src.AttachmentTypeId))
                .ForMember(dest => dest.ReferenceType, opt => opt.Ignore())
                .ForMember(dest => dest.AttachmentType, opt => opt.Ignore());

            CreateMap<HSERecordEntity, HSERecordDto>();
            CreateMap<HSERecordDto, HSERecordEntity>();

            CreateMap<LocationEntity, LocationDto>();
            CreateMap<LocationDto, LocationEntity>();

            // ========== OPERATION REPORT MAPPINGS ==========
            ConfigureOperationReportMappings();

            // ========== ASSET MAPPINGS ==========
            ConfigureAssetMappings();

            // ========== WAREHOUSE MAPPINGS ==========
            ConfigureWarehouseMappings();
        }

        private void ConfigureOperationReportMappings()
        {
            CreateMap<OperationReportEntity, OperationReportDto>()
                .ForMember(dest => dest.ShiftTypeName, opt => opt.MapFrom(src => src.ShiftType != null ? src.ShiftType.Name : null))
                .ForMember(dest => dest.ShiftName, opt => opt.MapFrom(src => src.Shift != null ? src.Shift.Name : null))
                .ForMember(dest => dest.ShiftEngineerName, opt => opt.MapFrom(src => src.ShiftEngineer != null && src.ShiftEngineer.People != null ? src.ShiftEngineer.People.Name + " " + src.ShiftEngineer.People.LastName : src.ShiftEngineer != null ? src.ShiftEngineer.UserName : null));

            CreateMap<OperationReportEntity, OperationReportListDto>()
                .ForMember(dest => dest.ShiftTypeName, opt => opt.MapFrom(src => src.ShiftType != null ? src.ShiftType.Name : null))
                .ForMember(dest => dest.ShiftName, opt => opt.MapFrom(src => src.Shift != null ? src.Shift.Name : null))
                .ForMember(dest => dest.ShiftTypeTitle, opt => opt.MapFrom(src => src.ShiftType != null ? src.ShiftType.Title : null))
                .ForMember(dest => dest.ShiftTitle, opt => opt.MapFrom(src => src.Shift != null ? src.Shift.Title : null))
                .ForMember(dest => dest.ShiftFullTitle, opt => opt.MapFrom(src => src.Shift != null ? src.Shift.Title + ' ' + src.ShiftType.Title : null))
                .ForMember(dest => dest.ShiftEngineerName, opt => opt.MapFrom(src => src.ShiftEngineer != null && src.ShiftEngineer.People != null ? src.ShiftEngineer.People.Name + " " + src.ShiftEngineer.People.LastName : src.ShiftEngineer != null ? src.ShiftEngineer.UserName : null));

            CreateMap<OperationReportDto, OperationReportEntity>()
                .ForMember(dest => dest.ShiftType, opt => opt.Ignore())
                .ForMember(dest => dest.ShiftEngineer, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ReportItems, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalEquipmentStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalOperationVisits, opt => opt.Ignore())
                .ForMember(dest => dest.Attachments, opt => opt.Ignore());

            CreateMap<OperationReportItemEntity, OperationReportItemDto>()
                .ForMember(dest => dest.FuelTypeName, opt => opt.MapFrom(src => src.FuelType != null ? src.FuelType.Name : null))
                .ForMember(dest => dest.EquipmentStatuses, opt => opt.MapFrom(src => src.EquipmentStatuses))
                .ForMember(dest => dest.OperationVisits, opt => opt.MapFrom(src => src.OperationVisits));
            CreateMap<OperationReportItemDto, OperationReportItemEntity>()
                .ForMember(dest => dest.OperationReport, opt => opt.Ignore())
                .ForMember(dest => dest.FuelType, opt => opt.Ignore())
                .ForMember(dest => dest.EquipmentStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.OperationVisits, opt => opt.Ignore());

            CreateMap<EquipmentStatusEntity, EquipmentStatusDto>()
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null && src.Asset.Catalog != null ? src.Asset.Catalog.Title + " " + src.Asset.Title : src.Asset.AssetNumber))
                .ForMember(dest => dest.AssetNumber, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetNumber : null))
                .ForMember(dest => dest.EquipmentStatusName, opt => opt.MapFrom(src => src.EquipmentStatus != null ? src.EquipmentStatus.Name : null));
            CreateMap<EquipmentStatusDto, EquipmentStatusEntity>()
                .ForMember(dest => dest.OperationReport, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportItem, opt => opt.Ignore())
                .ForMember(dest => dest.Asset, opt => opt.Ignore())
                .ForMember(dest => dest.EquipmentStatus, opt => opt.Ignore());

            CreateMap<OperationVisitEntity, OperationVisitDto>()
                .ForMember(dest => dest.VisitTypeName, opt => opt.MapFrom(src => src.VisitType != null ? src.VisitType.Name : null));
            CreateMap<OperationVisitDto, OperationVisitEntity>()
                .ForMember(dest => dest.ReportItem, opt => opt.Ignore())
                .ForMember(dest => dest.VisitType, opt => opt.Ignore());

            CreateMap<OperationVisitEntity, GlobalOperationVisitDto>()
                .ForMember(dest => dest.VisitTypeName, opt => opt.MapFrom(src => src.VisitType != null ? src.VisitType.Name : null));

            // ===== Create =====
            CreateMap<CreateOperationReportDto, OperationReportEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ModifyDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ReportItems, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalEquipmentStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalOperationVisits, opt => opt.Ignore());

            CreateMap<CreateOperationReportItemDto, OperationReportItemEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportId, opt => opt.Ignore())
                .ForMember(dest => dest.EquipmentStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.OperationVisits, opt => opt.Ignore());

            CreateMap<CreateEquipmentStatusDto, EquipmentStatusEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportId, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportItemId, opt => opt.Ignore());

            CreateMap<CreateOperationVisitDto, OperationVisitEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportId, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportItemId, opt => opt.Ignore())
                .ForMember(dest => dest.ReportItem, opt => opt.Ignore())
                .ForMember(dest => dest.VisitType, opt => opt.Ignore());

            // ===== Update =====
            CreateMap<UpdateOperationReportDto, OperationReportEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ModifyDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ReportItems, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalEquipmentStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalOperationVisits, opt => opt.Ignore());

            CreateMap<UpdateOperationReportItemDto, OperationReportItemEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportId, opt => opt.Ignore())
                .ForMember(dest => dest.EquipmentStatuses, opt => opt.Ignore())
                .ForMember(dest => dest.OperationVisits, opt => opt.Ignore());

            CreateMap<UpdateEquipmentStatusDto, EquipmentStatusEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportId, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportItemId, opt => opt.Ignore());

            CreateMap<UpdateOperationVisitDto, OperationVisitEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportId, opt => opt.Ignore())
                .ForMember(dest => dest.OperationReportItemId, opt => opt.Ignore())
                .ForMember(dest => dest.ReportItem, opt => opt.Ignore())
                .ForMember(dest => dest.VisitType, opt => opt.Ignore());

// ===== Response =====

            CreateMap<OperationReportItemEntity, OperationReportItemDto>();
            CreateMap<EquipmentStatusEntity, EquipmentStatusDto>()
                .ForMember(dest => dest.EquipmentStatusName, opt => opt.MapFrom(src => src.EquipmentStatus != null ? src.EquipmentStatus.Name : null));
            CreateMap<OperationVisitEntity, OperationVisitDto>();

            // ===== OperationReportAttribute =====
            CreateMap<OperationReportAttributeEntity, OperationReportAttributeDto>()
                .ForMember(dest => dest.RequirementTypeName, opt => opt.MapFrom(src => src.RequirementType != null ? src.RequirementType.Name : null))
                .ForMember(dest => dest.AssetNumber, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetNumber : null))
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null && src.Asset.Catalog != null ? src.Asset.Catalog.Title + " " + src.Asset.Title : null))
                .ForMember(dest => dest.AllowedStatusName, opt => opt.MapFrom(src => src.AllowedStatus != null ? src.AllowedStatus.Name : null));
            CreateMap<OperationReportAttributeDto, OperationReportAttributeEntity>()
                .ForMember(dest => dest.RequirementType, opt => opt.Ignore())
                .ForMember(dest => dest.Asset, opt => opt.Ignore())
                .ForMember(dest => dest.VisitType, opt => opt.Ignore())
                .ForMember(dest => dest.AllowedStatus, opt => opt.Ignore());
        }

        private void ConfigureAssetMappings()
        {
            CreateMap<AssetAttributeEntity, AssetAttributeDto>()
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset != null && src.Asset.Catalog != null ? src.Asset.Catalog.Title + " " + src.Asset.Title : (src.Asset != null ? src.Asset.AssetNumber : null)))
                .ForMember(dest => dest.AssetNumber, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetNumber : null))
                .ForMember(dest => dest.AttributeTypeName, opt => opt.MapFrom(src => src.AttributeType != null ? src.AttributeType.Name : null))
                .ForMember(dest => dest.AttributeValueName, opt => opt.MapFrom(src => src.AttributeValue != null ? src.AttributeValue.Name : null));
            CreateMap<AssetAttributeDto, AssetAttributeEntity>()
                .ForMember(dest => dest.Asset, opt => opt.Ignore())
                .ForMember(dest => dest.AttributeType, opt => opt.Ignore())
                .ForMember(dest => dest.AttributeValue, opt => opt.Ignore());

        }

        private void ConfigureWarehouseMappings()
        {
            // Category mappings
            CreateMap<CatalogCategoryEntity, WarehouseCatalogCategoryDto>()
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null))
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children));
            CreateMap<WarehouseCatalogCategoryDto, CatalogCategoryEntity>()
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.CatalogItems, opt => opt.Ignore());

            // Warehouse mappings
            CreateMap<WarehouseEntity, WarehouseDto>()
                .ForMember(dest => dest.AvailableCapacity, opt => opt.MapFrom(src => src.TotalCapacity - src.UsedCapacity));
            CreateMap<WarehouseDto, WarehouseEntity>()
                .ForMember(dest => dest.Locations, opt => opt.Ignore())
                .ForMember(dest => dest.InventoryBalances, opt => opt.Ignore())
                .ForMember(dest => dest.Staff, opt => opt.Ignore());

            // StorageLocation mappings
            CreateMap<LocationEntity, StorageLocationDto>()
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.Name : null))
                .ForMember(dest => dest.AvailableCapacity, opt => opt.MapFrom(src => src.Capacity - src.UsedCapacity));
            CreateMap<StorageLocationDto, LocationEntity>()
                .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
                .ForMember(dest => dest.InventoryBalances, opt => opt.Ignore())
                .ForMember(dest => dest.Assets, opt => opt.Ignore());

            // CatalogItem mappings
            CreateMap<CatalogEntity, CatalogDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                .ForMember(dest => dest.SubCategoryName, opt => opt.MapFrom(src => src.SubCategory != null ? src.SubCategory.Name : null))
                .ForMember(dest => dest.AttributeValues, opt => opt.MapFrom(src => src.AttributeValues));
            CreateMap<CatalogDto, CatalogEntity>()
                .ForMember(dest => dest.EntryType, opt => opt.Ignore())
                .ForMember(dest => dest.CirculationMode, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.SubCategory, opt => opt.Ignore())
                .ForMember(dest => dest.PrimaryWarehouse, opt => opt.Ignore())
                .ForMember(dest => dest.AttributeValues, opt => opt.Ignore())
                .ForMember(dest => dest.Assets, opt => opt.Ignore())
                .ForMember(dest => dest.InventoryBalances, opt => opt.Ignore())
                .ForMember(dest => dest.BorrowingPolicies, opt => opt.Ignore());

            // Attribute mappings
            CreateMap<AttributeEntity, AttributeDto>();
            CreateMap<AttributeDto, AttributeEntity>()
                .ForMember(dest => dest.AttributeValues, opt => opt.Ignore());

            // CatalogAttributeValue mappings
            CreateMap<CatalogAttributeValueEntity, CatalogAttributeValueDto>()
                .ForMember(dest => dest.AttributeName, opt => opt.MapFrom(src => src.Attribute != null ? src.Attribute.AttributeName : null))
                .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Attribute != null ? src.Attribute.DisplayName : null))
                .ForMember(dest => dest.DataType, opt => opt.MapFrom(src => src.Attribute != null ? src.Attribute.DataType.ToString() : null));
            CreateMap<CatalogAttributeValueDto, CatalogAttributeValueEntity>()
                .ForMember(dest => dest.CatalogItem, opt => opt.Ignore())
                .ForMember(dest => dest.Attribute, opt => opt.Ignore());

            // MaintenanceActivity mappings
            CreateMap<MaintenanceActivityEntity, MaintenanceActivityDto>()
                .ForMember(dest => dest.ActivityTypeName, opt => opt.MapFrom(src => src.ActivityType != null ? src.ActivityType.Title : null))
                .ForMember(dest => dest.TaskTypeName, opt => opt.MapFrom(src => src.TaskType != null ? src.TaskType.Title : null))
                .ForMember(dest => dest.CriticalityName, opt => opt.MapFrom(src => src.Criticality != null ? src.Criticality.Title : null))
                .ForMember(dest => dest.TriggerTypeName, opt => opt.MapFrom(src => src.TriggerType != null ? src.TriggerType.Title : null))
                .ForMember(dest => dest.RiskLevelName, opt => opt.MapFrom(src => src.RiskLevel != null ? src.RiskLevel.Title : null))
                .ForMember(dest => dest.SourceActivityName, opt => opt.MapFrom(src => src.SourceActivity != null ? src.SourceActivity.Name : null))
                .ForMember(dest => dest.SourceLevel, opt => opt.MapFrom(src =>
                    src.CatalogCategoryId.HasValue ? "Category" :
                    src.CatalogId.HasValue ? "Catalog" :
                    src.AssetId.HasValue ? "Asset" : null));
            CreateMap<MaintenanceActivityDto, MaintenanceActivityEntity>()
                .ForMember(dest => dest.Schedule, opt => opt.Ignore())
                .ForMember(dest => dest.CatalogCategory, opt => opt.Ignore())
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.Asset, opt => opt.Ignore())
                .ForMember(dest => dest.SourceActivity, opt => opt.Ignore())
                .ForMember(dest => dest.ActivityType, opt => opt.Ignore())
                .ForMember(dest => dest.TaskType, opt => opt.Ignore())
                .ForMember(dest => dest.TriggerType, opt => opt.Ignore())
                .ForMember(dest => dest.Criticality, opt => opt.Ignore())
                .ForMember(dest => dest.RequiredSkillLevel, opt => opt.Ignore())
                .ForMember(dest => dest.ExecutionLevel, opt => opt.Ignore())
                .ForMember(dest => dest.RiskLevel, opt => opt.Ignore())
                .ForMember(dest => dest.InheritedActivities, opt => opt.Ignore())
                .ForMember(dest => dest.ChecklistItems, opt => opt.Ignore())
                .ForMember(dest => dest.PermitRequirements, opt => opt.Ignore())
                .ForMember(dest => dest.HSERequirements, opt => opt.Ignore());

            // Asset mappings
            CreateMap<AssetEntity, AssetDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (AssetStatus)src.StatusId))
                .ForMember(dest => dest.Condition, opt => opt.MapFrom(src => (Condition)src.ConditionId))
                .ForMember(dest => dest.CatalogItemCode, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Code : null))
                .ForMember(dest => dest.CatalogTitle, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Title : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : null))
                .ForMember(dest => dest.CurrentHolderName, opt => opt.MapFrom(src => src.CurrentHolder != null ? src.CurrentHolder.People.Name + " " + src.CurrentHolder.People.LastName : null));
            CreateMap<AssetEntity, AssetListDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (AssetStatus)src.StatusId))
                .ForMember(dest => dest.Condition, opt => opt.MapFrom(src => (Condition)src.ConditionId))
                .ForMember(dest => dest.CatalogTitle, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Title : null));
            CreateMap<AssetDto, AssetEntity>()
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Condition, opt => opt.Ignore())
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.Location, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentHolder, opt => opt.Ignore())
                .ForMember(dest => dest.Transactions, opt => opt.Ignore())
                .ForMember(dest => dest.MaintenanceRecords, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore())
                .ForMember(dest => dest.Taggings, opt => opt.Ignore())
                .ForMember(dest => dest.MaintenanceSchedules, opt => opt.Ignore())
                .ForMember(dest => dest.Attributes, opt => opt.Ignore());

            CreateMap<AssetListDto, AssetEntity>()
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Condition, opt => opt.Ignore())
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.Location, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentHolder, opt => opt.Ignore())
                .ForMember(dest => dest.Transactions, opt => opt.Ignore())
                .ForMember(dest => dest.MaintenanceRecords, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore())
                .ForMember(dest => dest.Taggings, opt => opt.Ignore())
                .ForMember(dest => dest.MaintenanceSchedules, opt => opt.Ignore())
                .ForMember(dest => dest.Attributes, opt => opt.Ignore());
            // StockBalance mappings
            CreateMap<InventoryBalanceEntity, StockBalanceDto>()
                .ForMember(dest => dest.CatalogItemCode, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Code : null))
                .ForMember(dest => dest.CatalogItemTitle, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Title : null))
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.Name : null))
                .ForMember(dest => dest.StorageLocationName, opt => opt.MapFrom(src => src.StorageLocation != null ? src.StorageLocation.Name : null))
                .ForMember(dest => dest.QuantityAvailable, opt => opt.MapFrom(src => src.QuantityOnHand - src.QuantityReserved))
                .ForMember(dest => dest.TotalValue, opt => opt.MapFrom(src => src.QuantityOnHand * src.UnitCost));
            CreateMap<StockBalanceDto, InventoryBalanceEntity>()
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
                .ForMember(dest => dest.StorageLocation, opt => opt.Ignore());

            // StockDocument mappings
            CreateMap<StockDocumentEntity, StockDocumentDto>()
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.Name : null))
                .ForMember(dest => dest.FiscalYearName, opt => opt.MapFrom(src => src.FiscalYear != null ? src.FiscalYear.Year.ToString() : null))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));
            CreateMap<StockDocumentDto, StockDocumentEntity>()
                .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
                .ForMember(dest => dest.FiscalYear, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.Ignore());

            // StockDocumentItem mappings
            CreateMap<StockDocumentItemEntity, StockDocumentItemDto>()
                .ForMember(dest => dest.CatalogItemCode, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Code : null))
                .ForMember(dest => dest.CatalogItemTitle, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Title : null))
                .ForMember(dest => dest.StorageLocationName, opt => opt.MapFrom(src => src.ToLocation != null ? src.ToLocation.Name : (src.FromLocation != null ? src.FromLocation.Name : null)))
                .ForMember(dest => dest.LineTotal, opt => opt.MapFrom(src => src.Quantity * src.UnitCost));
            CreateMap<StockDocumentItemDto, StockDocumentItemEntity>()
                .ForMember(dest => dest.StockDocument, opt => opt.Ignore())
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.FromLocation, opt => opt.Ignore())
                .ForMember(dest => dest.ToLocation, opt => opt.Ignore())
                .ForMember(dest => dest.InventoryBalance, opt => opt.Ignore())
                .ForMember(dest => dest.FromWarehouse, opt => opt.Ignore())
                .ForMember(dest => dest.ToWarehouse, opt => opt.Ignore());

            // StockAdjustment mappings (removed - use StockDocument with DocumentTypeId = Adjustment)

            // Member mappings
            CreateMap<MemberEntity, MemberDto>()
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src => src.People != null ? src.People.Name : null))
                .ForMember(dest => dest.PersonLastName, opt => opt.MapFrom(src => src.People != null ? src.People.LastName : null))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.People != null ? src.People.Email : null))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.People != null ? src.People.Phone : null))
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.AssignedWarehouse != null ? src.AssignedWarehouse.Name : null));
            CreateMap<MemberDto, MemberEntity>()
                .ForMember(dest => dest.People, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedWarehouse, opt => opt.Ignore())
                .ForMember(dest => dest.Transactions, opt => opt.Ignore())
                .ForMember(dest => dest.Reservations, opt => opt.Ignore())
                .ForMember(dest => dest.Fines, opt => opt.Ignore())
                .ForMember(dest => dest.BorrowingPolicies, opt => opt.Ignore());

            // PhysicalInventory mappings
            CreateMap<PhysicalInventoryEntity, PhysicalInventoryDto>()
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.Name : null))
                .ForMember(dest => dest.StorageLocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : null))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));
            CreateMap<PhysicalInventoryDto, PhysicalInventoryEntity>()
                .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
                .ForMember(dest => dest.Location, opt => opt.Ignore())
                .ForMember(dest => dest.FiscalYear, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.Ignore());

            // PhysicalInventoryItem mappings
            CreateMap<PhysicalInventoryItemEntity, PhysicalInventoryItemDto>()
                .ForMember(dest => dest.CatalogItemCode, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Code : null))
                .ForMember(dest => dest.CatalogItemTitle, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Title : null))
                .ForMember(dest => dest.StorageLocationName, opt => opt.MapFrom(src => src.StorageLocation != null ? src.StorageLocation.Name : null));
            CreateMap<PhysicalInventoryItemDto, PhysicalInventoryItemEntity>()
                .ForMember(dest => dest.PhysicalInventory, opt => opt.Ignore())
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.StorageLocation, opt => opt.Ignore());

            // Reservation mappings
            CreateMap<ReservationEntity, ReservationDto>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member != null && src.Member.People != null ? src.Member.People.Name + " " + src.Member.People.LastName : null))
                .ForMember(dest => dest.CatalogItemCode, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Code : null))
                .ForMember(dest => dest.CatalogItemTitle, opt => opt.MapFrom(src => src.Catalog != null ? src.Catalog.Title : null))
                .ForMember(dest => dest.AssetNumber, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetNumber : null));
            CreateMap<ReservationDto, ReservationEntity>()
                .ForMember(dest => dest.Member, opt => opt.Ignore())
                .ForMember(dest => dest.Catalog, opt => opt.Ignore())
                .ForMember(dest => dest.Asset, opt => opt.Ignore());

            // FiscalYear mappings
            CreateMap<FiscalYearEntity, FiscalYearDto>();
            CreateMap<FiscalYearDto, FiscalYearEntity>();

            // BorrowingPolicy mappings
            CreateMap<BorrowingPolicyEntity, BorrowingPolicyDto>()
                .ForMember(dest => dest.CatalogItemTitle, opt => opt.MapFrom(src => src.CatalogItem != null ? src.CatalogItem.Title : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
            CreateMap<BorrowingPolicyDto, BorrowingPolicyEntity>()
                .ForMember(dest => dest.CatalogItem, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore());

            // Fine mappings
            CreateMap<FineEntity, FineDto>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member != null && src.Member.People != null ? src.Member.People.Name + " " + src.Member.People.LastName : null))
                .ForMember(dest => dest.AssetNumber, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetNumber : null))
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Amount - src.AmountPaid));
            CreateMap<FineDto, FineEntity>()
                .ForMember(dest => dest.Member, opt => opt.Ignore())
                .ForMember(dest => dest.Asset, opt => opt.Ignore())
                .ForMember(dest => dest.Transaction, opt => opt.Ignore())
                .ForMember(dest => dest.WaivedBy, opt => opt.Ignore());

            // AssetTransaction mappings
            CreateMap<AssetTransactionEntity, AssetTransactionDto>()
                .ForMember(dest => dest.AssetNumber, opt => opt.MapFrom(src => src.Asset != null ? src.Asset.AssetNumber : null))
                .ForMember(dest => dest.CatalogItemTitle, opt => opt.MapFrom(src => src.Asset != null && src.Asset.Catalog != null ? src.Asset.Catalog.Title : null))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member != null && src.Member.People != null ? src.Member.People.Name + " " + src.Member.People.LastName : null));
            CreateMap<AssetTransactionDto, AssetTransactionEntity>()
                .ForMember(dest => dest.Asset, opt => opt.Ignore())
                .ForMember(dest => dest.Member, opt => opt.Ignore())
                .ForMember(dest => dest.IssuedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ReceivedBy, opt => opt.Ignore())
                .ForMember(dest => dest.Renewals, opt => opt.Ignore())
                .ForMember(dest => dest.Fines, opt => opt.Ignore());

            // SystemEnum mappings
            CreateMap<SystemEnumEntity, SystemEnumDto>();
            CreateMap<SystemEnumDto, SystemEnumEntity>()
                .ForMember(dest => dest.Parent, opt => opt.Ignore())
                .ForMember(dest => dest.Children, opt => opt.Ignore());
        }
    }
}