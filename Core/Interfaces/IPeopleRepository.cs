using Core.Entities;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    /// <summary>
    /// سرویسی برای دسترسی به اطلاعات People مرتبط با کاربر
    /// </summary>
    public interface IPeopleRepository
    {
        Task<PeopleEntity?> GetPeopleByUserIdAsync(int userId);
        Task<PeopleEntity> CreatePeopleAsync(PeopleEntity people);
        Task DeletePeopleAsync(PeopleEntity people);
    }
}