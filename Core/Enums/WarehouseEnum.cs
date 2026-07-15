using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enums
{
    public enum EntryType
    {
        // Warehouse Items (Consumable)
        RawMaterial,        // Raw materials for production
        Product,            // Finished products
        SparePart,          // Spare parts for maintenance
        Consumable,         // Office supplies, cleaning materials
        Packaging,          // Packaging materials
        Material,           // General materials (legacy)
        
        // Tools & Equipment (Returnable)
        Tool,               // Hand tools, power tools
        Equipment,          // Large equipment
        MeasuringInstrument, // Precision instruments
        SafetyEquipment,    // PPE, safety gear
        
        // Library Items (Returnable)
        Book,               // Books
        TechnicalDocument,  // Technical manuals, standards
        Journal,            // Periodicals
        Magazine,           // Magazines
        Newspaper,          // Newspapers
        Report,             // Reports
        Drawing,            // Engineering drawings
        Specification,      // Technical specifications
        
        // Other
        Media,              // DVDs, CDs, tapes
        DigitalAsset,       // Electronic files
        Archive,            // Historical documents
        Furniture,          // Office furniture
        Vehicle,            // Company vehicles
        Uniform,            // Employee uniforms
        SafetyGear,         // PPE (legacy - use SafetyEquipment)
        ITEquipment         // Computers, printers
    }

    public enum CirculationMode
    {
        Consumable,        // Issued, not returned (warehouse)
        Returnable,        // Borrowed, must return (library)
        ReferenceOnly,     // Cannot leave premises
        Restricted,        // Special approval needed
        NonCirculating,    // Never leaves (archives)
        DigitalLicense     // Digital access license
    }

    public enum AssetStatus
    {
        Available,
        CheckedOut,
        Reserved,
        InTransit,
        UnderMaintenance,
        Lost,
        Stolen,
        Damaged,
        Discarded,
        OnDisplay,
        InRepair,
        OnHold,
        Archived
    }

    public enum Condition
    {
        New,
        LikeNew,
        VeryGood,
        Good,
        Fair,
        Poor,
        Damaged,
        Unusable
    }

    public enum TransactionType
    {
        CheckOut,
        CheckIn,
        Renewal,
        Transfer,
        ReservationPickup,
        ReservationCancel
    }

    public enum TransactionStatus
    {
        Active,           // Item still out
        Completed,        // Item returned
        Overdue,
        Lost,
        Damaged,
        Cancelled
    }

    public enum ReservationStatus
    {
        Pending,
        ReadyForPickup,
        PickedUp,
        Cancelled,
        Expired,
        Fulfilled
    }

    public enum FineType
    {
        Overdue,
        LostItem,
        Damage,
        Processing,
        Administrative,
        Reservation,
        Replacement
    }

    public enum MemberType
    {
        Employee,
        Student,
        Faculty,
        Researcher,
        External,
        Vendor,
        Guest,
        Administrator,
        Librarian,
        WarehouseStaff
    }

    public enum MemberStatus
    {
        Active,
        Inactive,
        Suspended,
        Expired,
        Banned,
        Graduated,
        Terminated
    }

    public enum WarehouseType
    {
        Main,
        Temporary,
        Transit,
        ColdStorage,
        Hazardous,
        HighValue,
        BulkStorage,
        Archive,
        Digital
    }

    public enum LocationType
    {
        Zone,
        Aisle,
        Row,
        Rack,
        Shelf,
        Bin,
        Cabinet,
        Drawer,
        Floor,
        Pallet
    }

    public enum MovementType
    {
        Receipt,           // Goods received
        Issue,             // Goods issued
        Transfer,          // Internal transfer
        Adjustment,        // Stock adjustment
        Return,            // Return from borrower
        WriteOff,          // Inventory write-off
        StockTake,         // Physical count
        ProductionIssue,   // To production
        ProductionReceipt  // From production
    }

    public enum MaintenanceType
    {
        Repair,
        Service,
        Calibration,
        Cleaning,
        Inspection,
        Upgrade,
        Replacement
    }

    public enum MaintenanceStatus
    {
        Scheduled,
        InProgress,
        Completed,
        Cancelled,
        OnHold
    }

    [Flags]
    public enum NotificationPreferences
    {
        None = 0,
        Email = 1,
        SMS = 2,
        Push = 4,
        InApp = 8
    }

    public enum NotificationMethod
    {
        Email,
        SMS,
        Push,
        InApp
    }

    // ===== NEW ENUMS FOR WAREHOUSE PROCESSES =====

    public enum GRNStatus
    {
        Draft,
        UnderInspection,
        PartiallyReceived,
        FullyReceived,
        Approved,
        Rejected,
        Cancelled
    }

    public enum IssueStatus
    {
        Draft,
        Pending,
        PartiallyIssued,
        FullyIssued,
        Approved,
        Rejected,
        Cancelled
    }

    public enum RequisitionStatus
    {
        Draft,
        Submitted,
        UnderReview,
        Approved,
        PartiallyIssued,
        FullyIssued,
        Rejected,
        Cancelled,
        Closed
    }

    public enum RequisitionType
    {
        Regular,
        Urgent,
        Project,
        Maintenance,
        Emergency
    }

    public enum RequisitionPriority
    {
        Low,
        Normal,
        High,
        Critical
    }

    public enum PurchaseRequisitionStatus
    {
        Draft,
        Submitted,
        UnderReview,
        Approved,
        ConvertedToPO,
        Rejected,
        Cancelled,
        Closed
    }

    public enum PurchaseRequisitionType
    {
        Stock,              // Replenish inventory
        NonStock,           // One-time purchase
        Service,            // Service contract
        CapitalExpenditure, // CAPEX
        Consumable
    }

    public enum PurchaseRequisitionPriority
    {
        Low,
        Normal,
        High,
        Urgent
    }

    public enum InventoryCountType
    {
        Annual,         // Full year-end count
        Cycle,          // Regular cycle count
        Spot,           // Random spot check
        Full,           // Complete warehouse count
        Location,       // Specific location count
        Category        // Specific category count
    }

    public enum InventoryCountStatus
    {
        Planned,
        InProgress,
        Completed,
        UnderReview,
        Approved,
        Cancelled
    }

    public enum VarianceResolution
    {
        Accepted,           // Variance accepted, adjust system
        UnderInvestigation,
        Rejected,           // Recount required
        WriteOff,           // Small variance, write off
        Theft,              // Reported as theft
        Damage,             // Damaged goods
        DataError           // System data error
    }

    public enum AdjustmentType
    {
        Increase,
        Decrease
    }

    public enum AdjustmentReason
    {
        PhysicalCount,      // From stock take
        Damage,
        Expiry,
        Theft,
        Loss,
        Found,              // Found inventory
        DataError,          // Correction
        Conversion,         // Unit conversion
        Transfer,           // Location transfer
        Production,         // Production usage
        Obsolete,
        QualityReject,
        CustomerReturn,
        SupplierReturn
    }

    public enum AdjustmentStatus
    {
        Pending,
        Approved,
        Rejected,
        Posted
    }

    public enum ApprovalAction
    {
        Pending,
        Approved,
        Rejected,
        Returned,       // Return for revision
        Delegated,
        Cancelled
    }

    public enum AttributeDataType
    {
        Text,           // Free text
        Number,         // Numeric value (general)
        Integer,        // Whole numbers
        Decimal,        // Decimal numbers
        Boolean,        // Yes/No, True/False
        Date,           // Date value (no time)
        DateTime,       // Date and time
        Time,           // Time only
        List,           // Single selection from predefined list
        MultiSelect,    // Multiple selections from predefined list
        URL,            // Web link
        Email,          // Email address
        Phone,          // Phone number
        Currency,       // Monetary value
        Percentage,     // Percentage value (0-100)
        Color,          // Color code (hex, rgb)
        JSON,           // Complex structured data
        File,           // File reference/path
        Image,          // Image reference/path
        Duration,       // Time duration (hours, days, etc.)
        Rating          // Star rating or numeric rating
    }


    public enum StockDocumentType
    {
        Receipt,          // GRN - Goods Receipt (from supplier, production)
        Issue,            // Material Issue (to department, production, customer)
        Transfer,         // Stock Transfer (between locations/warehouses)
        Adjustment,       // Stock Adjustment (corrections, physical count variances)
        OpeningBalance,   // Fiscal year opening inventory
        Return,           // Return from customer/department
        WriteOff,         // Write-off (damaged, obsolete, theft)
        Production        // Production output/consumption
    }

    public enum DocumentStatus
    {
        Draft,
        Submitted,
        Approved,
        Posted,           // Posted to stock balances
        Cancelled,
        Rejected
    }

    
}
