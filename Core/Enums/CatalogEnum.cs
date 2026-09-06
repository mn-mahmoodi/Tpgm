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
        RawMaterial=1000,        // Raw materials for production
        Product=1001,            // Finished products
        Book=1002,               // Books
        TechnicalDocument=1003,  // Technical manuals, standards
        ITEquipment = 1004,         // Computers, printers
        SparePart = 1005,          // Spare parts for maintenance
        Tool = 1006,               // Hand tools, power tools
        Consumable = 1007,         // Office supplies, cleaning materials


        Packaging,          // Packaging materials
        Material,           // General materials (legacy)

        // Tools & Equipment (Returnable)
        Equipment,          // Large equipment
        MeasuringInstrument, // Precision instruments
        SafetyEquipment,    // PPE, safety gear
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



}
