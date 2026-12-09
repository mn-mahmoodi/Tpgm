using Core.Enums;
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
        [EnumMeta("عمومی")]
        Global = 0,
        [EnumMeta("واحد سازمانی")]
        OrgUnit = 1,
        [EnumMeta("نوع کاتالوگ")]
        EntryType = 2,
        [EnumMeta("گروه دارایی")]
        AssetCategory = 3,
        [EnumMeta("دارایی")]
        Asset = 4,
        [EnumMeta("انبار")]
        Warehouse = 5,
        [EnumMeta("انواع گزارش")]
        ReportType = 6,
        [EnumMeta("کاتالوگ")]
        Catalog = 7
    }

}
