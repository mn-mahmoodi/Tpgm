using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ردیف درخواست کالا
    /// </summary>
    public class MaterialRequisitionItemEntity : BaseEntity
    {
        public int MaterialRequisitionId { get; set; }
        public int CatalogId { get; set; }

        public decimal QuantityRequested { get; set; }
        public decimal QuantityApproved { get; set; }
        public decimal QuantityIssued { get; set; }

        public string? UnitOfMeasure { get; set; }
        public string? Remarks { get; set; }

        public virtual MaterialRequisitionEntity Requisition { get; set; } = null!;
        public virtual CatalogEntity Catalog { get; set; } = null!;
    }
}
