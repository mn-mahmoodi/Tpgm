using Application.DTOs.Warehouse;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Enums;

namespace Application.Mappings
{
    public class WarehouseProfile : Profile
    {
        public WarehouseProfile(IEnumLabelProvider labels)
        {
            // ===== Warehouse =====
            CreateMap<WarehouseEntity, WarehouseDto>()
                .ForMember(d => d.AvailableCapacity, o => o.MapFrom(s => s.TotalCapacity - s.UsedCapacity))
                .ForMember(d => d.WarehouseTypeName, o => o.MapFrom(s => labels.GetTitle(s.WarehouseType)))
                .ForMember(d => d.VisibilityName, o => o.MapFrom(s => labels.GetTitle(s.Visibility)));

            CreateMap<WarehouseDto, WarehouseEntity>()
                .ForMember(d => d.Locations, o => o.Ignore())
                .ForMember(d => d.InventoryBalances, o => o.Ignore())
                .ForMember(d => d.Staff, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.ParentWarehouse, o => o.Ignore())
                .ForMember(d => d.ChildWarehouses, o => o.Ignore());

            // ===== StorageLocation =====
            CreateMap<LocationEntity, StorageLocationDto>()
                .ForMember(d => d.LocationType, o => o.MapFrom(s => s.Type))
                .ForMember(d => d.LocationTypeName, o => o.MapFrom(s => labels.GetTitle(s.Type)))
                .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
                .ForMember(d => d.Capacity, o => o.MapFrom(s => s.Capacity ?? 0))
                .ForMember(d => d.UsedCapacity, o => o.MapFrom(s => s.UsedCapacity ?? 0))
                .ForMember(d => d.AvailableCapacity, o => o.MapFrom(s => (s.Capacity ?? 0) - (s.UsedCapacity ?? 0)));

            CreateMap<StorageLocationDto, LocationEntity>()
                .ForMember(d => d.Type, o => o.MapFrom(s => s.LocationType))
                .ForMember(d => d.Capacity, o => o.MapFrom(s => (decimal?)s.Capacity))
                .ForMember(d => d.UsedCapacity, o => o.MapFrom(s => (decimal?)s.UsedCapacity))
                .ForMember(d => d.Warehouse, o => o.Ignore())
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.ChildLocations, o => o.Ignore())
                .ForMember(d => d.Assets, o => o.Ignore())
                .ForMember(d => d.InventoryBalances, o => o.Ignore())
                .ForMember(d => d.CostCenters, o => o.Ignore());

            // ===== StockBalance (InventoryBalance) =====
            CreateMap<InventoryBalanceEntity, StockBalanceDto>()
                .ForMember(d => d.CatalogItemId, o => o.MapFrom(s => s.CatalogId))
                .ForMember(d => d.StorageLocationId, o => o.MapFrom(s => s.LocationId))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
                .ForMember(d => d.StorageLocationName, o => o.MapFrom(s => s.StorageLocation != null ? s.StorageLocation.Name : null))
                .ForMember(d => d.QuantityAvailable, o => o.MapFrom(s => s.QuantityOnHand - s.QuantityReserved))
                .ForMember(d => d.TotalValue, o => o.MapFrom(s => s.QuantityOnHand * s.UnitCost));

            CreateMap<StockBalanceDto, InventoryBalanceEntity>()
                .ForMember(d => d.CatalogId, o => o.MapFrom(s => s.CatalogItemId))
                .ForMember(d => d.LocationId, o => o.MapFrom(s => s.StorageLocationId))
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Warehouse, o => o.Ignore())
                .ForMember(d => d.StorageLocation, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore());

            // ===== StockDocument =====
            CreateMap<StockDocumentEntity, StockDocumentDto>()
                .ForMember(d => d.DocumentTypeName, o => o.MapFrom(s => labels.GetTitle(s.DocumentType)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
                .ForMember(d => d.FiscalYearName, o => o.MapFrom(s => s.FiscalYear != null ? s.FiscalYear.Year.ToString() : null))
                .ForMember(d => d.ProcessedByName, o => o.Ignore())
                .ForMember(d => d.ApprovedByName, o => o.Ignore())
                .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

            CreateMap<StockDocumentDto, StockDocumentEntity>()
                .ForMember(d => d.Warehouse, o => o.Ignore())
                .ForMember(d => d.FiscalYear, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.WorkOrderTask, o => o.Ignore())
                .ForMember(d => d.CostCenter, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.Items, o => o.Ignore());

            // ===== StockDocumentItem =====
            CreateMap<StockDocumentItemEntity, StockDocumentItemDto>()
                .ForMember(d => d.CatalogItemId, o => o.MapFrom(s => s.CatalogId))
                .ForMember(d => d.StorageLocationId, o => o.MapFrom(s => s.ToLocationId ?? s.FromLocationId))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.StorageLocationName, o => o.MapFrom(s =>
                    s.ToLocation != null ? s.ToLocation.Name :
                    (s.FromLocation != null ? s.FromLocation.Name : null)))
                .ForMember(d => d.LineTotal, o => o.MapFrom(s => s.Quantity * s.UnitCost));

            CreateMap<StockDocumentItemDto, StockDocumentItemEntity>()
                .ForMember(d => d.CatalogId, o => o.MapFrom(s => s.CatalogItemId))
                .ForMember(d => d.StockDocument, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.FromLocation, o => o.Ignore())
                .ForMember(d => d.ToLocation, o => o.Ignore())
                .ForMember(d => d.InventoryBalance, o => o.Ignore())
                .ForMember(d => d.FromWarehouse, o => o.Ignore())
                .ForMember(d => d.ToWarehouse, o => o.Ignore());

            // ===== PhysicalInventory =====
            CreateMap<PhysicalInventoryEntity, PhysicalInventoryDto>()
                .ForMember(d => d.StorageLocationId, o => o.MapFrom(s => s.LocationId))
                .ForMember(d => d.CountTypeName, o => o.MapFrom(s => labels.GetTitle(s.CountType)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
                .ForMember(d => d.StorageLocationName, o => o.MapFrom(s => s.Location != null ? s.Location.Name : null))
                .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

            CreateMap<PhysicalInventoryDto, PhysicalInventoryEntity>()
                .ForMember(d => d.LocationId, o => o.MapFrom(s => s.StorageLocationId))
                .ForMember(d => d.Warehouse, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore())
                .ForMember(d => d.FiscalYear, o => o.Ignore())
                .ForMember(d => d.Items, o => o.Ignore());

            // ===== PhysicalInventoryItem =====
            CreateMap<PhysicalInventoryItemEntity, PhysicalInventoryItemDto>()
                .ForMember(d => d.CountedQuantity, o => o.MapFrom(s => s.PhysicalQuantity))
                .ForMember(d => d.IsAdjusted, o => o.MapFrom(s => s.AdjustmentCreated))
                .ForMember(d => d.VarianceResolutionName, o => o.MapFrom(s =>
                    s.VarianceResolution.HasValue ? labels.GetTitle(s.VarianceResolution.Value) : null))
                .ForMember(d => d.ItemConditionName, o => o.MapFrom(s =>
                    s.ItemCondition.HasValue ? labels.GetTitle(s.ItemCondition.Value) : null))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.StorageLocationName, o => o.MapFrom(s => s.StorageLocation != null ? s.StorageLocation.Name : null));

            CreateMap<PhysicalInventoryItemDto, PhysicalInventoryItemEntity>()
                .ForMember(d => d.PhysicalQuantity, o => o.MapFrom(s => s.CountedQuantity))
                .ForMember(d => d.AdjustmentCreated, o => o.MapFrom(s => s.IsAdjusted))
                .ForMember(d => d.PhysicalInventory, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.InventoryBalance, o => o.Ignore())
                .ForMember(d => d.StorageLocation, o => o.Ignore())
                .ForMember(d => d.StockAdjustmentDocument, o => o.Ignore());
        }
    }
}