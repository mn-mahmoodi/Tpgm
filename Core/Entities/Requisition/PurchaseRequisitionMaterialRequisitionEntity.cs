using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// جدول رابط چندبه‌چند بین درخواست کالا و درخواست خرید
    /// </summary>
    public class PurchaseRequisitionMaterialRequisitionEntity : BaseEntity
    {
        public int PurchaseRequisitionId { get; set; }
        public int MaterialRequisitionId { get; set; }

        public decimal QuantityAllocated { get; set; }
        public string? Remarks { get; set; }

        public virtual PurchaseRequisitionEntity PurchaseRequisition { get; set; } = null!;
        public virtual MaterialRequisitionEntity MaterialRequisition { get; set; } = null!;
    }
}
