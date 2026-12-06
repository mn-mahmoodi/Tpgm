using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Entities
{
    public class UserAccessEntity : BaseEntity
    {
        public int UserId { get; set; }

        public int? RoleId { get; set; }
        public int? SystemClaimId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public AccessScopeType ScopeType { get; set; } = AccessScopeType.Global;
        public int? ScopeId { get; set; }
        public bool IncludeChildren { get; set; } = true;

        /// <summary>
        /// محدودکننده نوع کاتالوگ (ماسک بیتی CatalogType)
        /// </summary>
        public int? EntryTypeMask { get; set; }

        public virtual UserEntity User { get; set; } = null!;
        public virtual RoleEntity? Role { get; set; }
        public virtual SystemClaimEntity? SystemClaim { get; set; }
    }

    public enum AccessScopeType : short
    {
        Global = 0,
        OrgUnit = 1,
        EntryType = 2,
        AssetCategory = 3,
        Asset = 4,
        Warehouse = 5,
        ReportType = 6,
        Catalog = 7
    }

}
