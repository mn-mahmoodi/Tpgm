namespace Core.Interfaces
{
    /// <summary>
    /// الگوی Unit of Work برای مدیریت تراکنش‌ها و هماهنگی بین Repositoryها
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// شروع یک تراکنش صریح
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// ذخیره تغییرات در دیتابیس (بدون کامیت تراکنش)
        /// </summary>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// تایید نهایی و کامیت تراکنش
        /// </summary>
        Task CommitTransactionAsync();

        /// <summary>
        /// لغو تراکنش (Rollback) در صورت خطا
        /// </summary>
        Task RollbackTransactionAsync();
    }
}