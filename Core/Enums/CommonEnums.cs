using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enums
{

    public enum ReferenceType
    {
        Catalog,    
        HSE,        
        Warehouse,  
        Site,       
        Other       
    }

    public enum AttachmentType
    {
        Image,              // Photo or image file
        Voice,              // Voice note recording
        Signature,          // Digital signature image
        Video,              // Video recording
        TechnicalDocument,  // PDF, Word, or other technical documents
        Drawing,            // CAD or technical drawings
        Certificate,        // Certificates or compliance documents
        Other               // Other file types
    }

    public enum CatalogType
    {
        Warehouse,          // Warehouse goods and materials
        Library,            // Library books and documents
        Device,             // Device identifications
        Asset,              // Assets and equipment
        Other               // Other catalog types
    }

    public enum AuthenticationType
    {
        Database = 1500,   // احراز هویت داخلی (دیتابیس)
        LDAP = 1501        // احراز هویت از طریق Active Directory
    }

}
