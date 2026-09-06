using Application.DTOs.Common;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IFiscalYearService : IService<FiscalYearEntity, FiscalYearDto, FiscalYearDto, int>
    {
        Task<FiscalYearDto?> GetActiveAsync();
        Task<FiscalYearDto?> GetByYearAsync(int year);
        Task<IEnumerable<FiscalYearDto>> GetOpenYearsAsync();
        Task<FiscalYearDto> ActivateAsync(int id);
        Task<FiscalYearDto> CloseAsync(int id, string closedBy);
        Task<bool> IsDateInOpenYearAsync(DateTime date);
    }
}

