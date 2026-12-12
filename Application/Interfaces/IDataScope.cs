namespace Application.Interfaces.Common;

/// <summary>دامنه‌ی داده‌ی قابل‌مشاهده‌ی کاربر جاری (Scoped). مقدار پیش‌فرض = بدون محدودیت (Seed و Jobها).</summary>
public interface IDataScope
{
    bool BypassFilters { get; }
    /// <summary>واحدهای عضو + زیرمجموعه‌های آن‌ها</summary>
    int[] VisibleUnitIds { get; }
    /// <summary>فقط واحدهایی که کاربر مستقیماً عضو آن‌هاست</summary>
    int[] DirectUnitIds { get; }
    void Set(bool bypass, IEnumerable<int> visibleUnitIds, IEnumerable<int> directUnitIds);
}
