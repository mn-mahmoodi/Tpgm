using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// کلاس پایه برای تمام موجودیت‌ها با کلید از نوع TKey
    /// </summary>
    public abstract class BaseEntity<TKey> : IAuditable, ISoftDelete
    {
        [Key]
        public TKey Id { get; set; } = default!;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public int CreatedBy { get; set; } = 0;

        public DateTime? ModifyDate { get; set; }

        public int? ModifiedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
    }

    /// <summary>
    /// کلاس پایه برای موجودیت‌ها با کلید از نوع int
    /// </summary>
    public abstract class BaseEntity : BaseEntity<int> { }

    /// <summary>
    /// اینترفیس موجودیت‌های قابل حسابرسی
    /// </summary>
    public interface IAuditable
    {
        DateTime CreateDate { get; set; }
        int CreatedBy { get; set; }
        DateTime? ModifyDate { get; set; }
        int? ModifiedBy { get; set; }
    }

    /// <summary>
    /// اینترفیس موجودیت‌های دارای حذف نرم
    /// </summary>
    public interface ISoftDelete
    {
        bool IsDeleted { get; set; }
    }


}
