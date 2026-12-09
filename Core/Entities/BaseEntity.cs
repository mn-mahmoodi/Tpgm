using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    // ============================================================
    //  BaseEntity & Interfaces
    // ============================================================

    public abstract class BaseEntity<TKey> : IAuditable, ISoftDelete
    {
        [Key]
        public TKey Id { get; set; } = default!;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public int CreatedById { get; set; } = 0;
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedById { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual UserEntity? CreatedBy { get; set; }
        public virtual UserEntity? ModifiedBy { get; set; }
    }

    public abstract class BaseEntity : BaseEntity<int> { }

    public interface IAuditable
    {
        DateTime CreateDate { get; set; }
        int CreatedById { get; set; }
        DateTime? ModifyDate { get; set; }
        int? ModifiedById { get; set; }
    }

    public interface ISoftDelete
    {
        bool IsDeleted { get; set; }
    }

    public interface IOwnedByUnit
    {
        int OwnerOrgUnitId { get; set; }
        OrganizationUnitEntity OwnerOrgUnit { get; set; }
    }

    public interface IShareable : IOwnedByUnit
    {
        VisibilityLevel Visibility { get; set; }
        DateTime? VisibilityChangedDate { get; set; }
        int? VisibilityChangedById { get; set; }
        UserEntity? VisibilityChangedBy { get; set; }
    }

    public enum VisibilityLevel : short
    {
        [EnumMeta("سازمانی")]
        Organization = 1821,   
        [EnumMeta("اختصاصی واحد")]
        Unit = 1822,           
        [EnumMeta("محدود")]
        Restricted = 1823      
    }
}
