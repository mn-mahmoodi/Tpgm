using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// تمدید امانت
    /// </summary>
    public class RenewalEntity : BaseEntity
    {
        public int TransactionId { get; set; }
        public int RenewalNumber { get; set; }
        public DateTime OldDueDate { get; set; }
        public DateTime NewDueDate { get; set; }
        public int RenewedById { get; set; }
        public string? Reason { get; set; }
        public bool IsAutomatic { get; set; }

        public virtual AssetTransactionEntity Transaction { get; set; } = null!;
        public virtual MemberEntity RenewedBy { get; set; } = null!;
    }

}
