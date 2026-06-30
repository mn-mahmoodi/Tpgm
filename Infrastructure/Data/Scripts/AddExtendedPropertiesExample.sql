-- =====================================================
-- Extended Properties (Field Descriptions) - EXAMPLE
-- This shows the format for adding descriptions
-- Use the C# generator to create the full script
-- =====================================================

USE Tpgm; -- Replace with actual database name
GO

-- ====== CatalogItems Table ======

-- Table description
EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Catalog of all items in the system (materials, books, equipment, tools, etc.)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems';

-- Column descriptions
EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Unique item code (SKU/ISBN/Part Number)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'Code';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Item name or title', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'Title';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Detailed description of the item', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'Description';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Primary category this item belongs to', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'CategoryId';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Type of catalog entry (Material=0, Book=1, Tool=2, Equipment=3, etc.)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'EntryType';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'How this item circulates (Consumable=0, Returnable=1, ReferenceOnly=2)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'CirculationMode';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Minimum stock level for reorder alerts', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'MinStockLevel';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Maximum stock level to maintain', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'MaxStockLevel';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Stock level at which to trigger reorder', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'ReorderPoint';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Whether this item is currently active in the system', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'CatalogItems',
    @level2type = N'COLUMN', @level2name = 'IsActive';

-- ====== StockBalances Table ======

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Current stock levels for each item by warehouse and location', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Reference to catalog item', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'CatalogItemId';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Warehouse where stock is located', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'WarehouseId';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Specific storage location within warehouse', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'StorageLocationId';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Physical quantity currently in stock', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'QuantityOnHand';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Quantity reserved for orders/reservations', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'QuantityReserved';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Quantity in transit to this location', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'QuantityInTransit';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Average unit cost for this batch', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockBalances',
    @level2type = N'COLUMN', @level2name = 'UnitCost';

-- ====== Assets Table (Physical Assets) ======

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Individual trackable assets (books, equipment, tools)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'Assets';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Unique asset number for this specific item', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'Assets',
    @level2type = N'COLUMN', @level2name = 'AssetNumber';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Manufacturer serial number', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'Assets',
    @level2type = N'COLUMN', @level2name = 'SerialNumber';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Current status (Available, CheckedOut, Lost, etc.)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'Assets',
    @level2type = N'COLUMN', @level2name = 'Status';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Physical condition (New, Good, Fair, Poor, Damaged)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'Assets',
    @level2type = N'COLUMN', @level2name = 'Condition';

-- ====== StockAdjustments Table ======

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Stock adjustments for corrections, damage, loss, etc.', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockAdjustments';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Type of adjustment (Increase=0, Decrease=1)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockAdjustments',
    @level2type = N'COLUMN', @level2name = 'AdjustmentType';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Reason for adjustment (PhysicalCount, Damage, Theft, etc.)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockAdjustments',
    @level2type = N'COLUMN', @level2name = 'AdjustmentReason';

EXEC sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Current status (Pending, Approved, Rejected, Posted)', 
    @level0type = N'SCHEMA', @level0name = 'dbo',
    @level1type = N'TABLE', @level1name = 'StockAdjustments',
    @level2type = N'COLUMN', @level2name = 'Status';

PRINT '✅ Extended properties added successfully!';
PRINT 'These descriptions will now appear in SQL Server Management Studio.';
GO

-- =====================================================
-- TO VIEW EXTENDED PROPERTIES
-- =====================================================

-- View all table descriptions
SELECT 
    OBJECT_NAME(major_id) AS TableName,
    value AS Description
FROM sys.extended_properties
WHERE class = 1 -- Tables
    AND minor_id = 0
    AND name = 'MS_Description'
ORDER BY TableName;

-- View all column descriptions for a specific table
SELECT 
    c.name AS ColumnName,
    ep.value AS Description,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
LEFT JOIN sys.extended_properties ep 
    ON ep.major_id = c.object_id 
    AND ep.minor_id = c.column_id 
    AND ep.name = 'MS_Description'
WHERE c.object_id = OBJECT_ID('CatalogItems')
ORDER BY c.column_id;

-- View all descriptions (tables and columns)
SELECT 
    SCHEMA_NAME(o.schema_id) AS SchemaName,
    OBJECT_NAME(ep.major_id) AS TableName,
    c.name AS ColumnName,
    ep.value AS Description
FROM sys.extended_properties ep
LEFT JOIN sys.objects o ON ep.major_id = o.object_id
LEFT JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id
WHERE ep.name = 'MS_Description'
    AND o.type = 'U' -- User tables only
ORDER BY TableName, c.column_id;

