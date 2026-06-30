using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ردیف درخواست خرید
    /// </summary>
    public class PurchaseRequisitionItemEntity : BaseEntity
    {
        public int PurchaseRequisitionId { get; set; }
        public int CatalogId { get; set; }

        public decimal Quantity { get; set; }
        public decimal EstimatedUnitCost { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? Remarks { get; set; }

        public virtual PurchaseRequisitionEntity Requisition { get; set; } = null!;
        public virtual CatalogEntity Catalog { get; set; } = null!;
    }
}
