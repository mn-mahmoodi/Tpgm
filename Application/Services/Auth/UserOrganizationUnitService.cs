using Application.DTOs.Auth;
using Application.DTOs.Common;
using Application.Interfaces.Auth;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Auth
{
    public class UserOrganizationUnitService : BaseService<UserOrganizationUnitEntity, UserOrganizationUnitDto, UserOrganizationUnitDto, int>, IUserOrganizationUnitService
    {
        private readonly ICurrentUserService _currentUser;

        public UserOrganizationUnitService(
            IRepository<UserOrganizationUnitEntity, int> repository,
            ICurrentUserService currentUser,
            IMapper mapper,
            ILogger<UserOrganizationUnitService> logger)
            : base(repository, mapper, logger)
        {
            _currentUser = currentUser;
        }

        public async Task<List<UserOrganizationUnitDto>> GetByUserIdAsync(int userId)
        {
            var units = await _repository.Query()
                .Include(u => u.User).ThenInclude(u => u.People)
                .Include(u => u.OrganizationUnit)
                .Where(u => u.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<UserOrganizationUnitDto>>(units);
        }

        public async Task<List<UserOrganizationUnitDto>> GetByCurrentUserIdAsync()
        {
            var units = await _repository.Query()
                .Include(u => u.User).ThenInclude(u => u.People)
                .Include(u => u.OrganizationUnit)
                .Where(u => u.UserId == _currentUser.UserId)
                .ToListAsync();

            return _mapper.Map<List<UserOrganizationUnitDto>>(units);
        }

        public async Task<List<UserOrganizationUnitDto>> GetByUnitIdAsync(int unitId)
        {
            var users = await _repository.Query()
                .Include(u => u.User).ThenInclude(u => u.People)
                .Include(u => u.OrganizationUnit)
                .Where(u => u.OrganizationUnitId == unitId)
                .ToListAsync();

            return _mapper.Map<List<UserOrganizationUnitDto>>(users);
        }

        public async Task SetPrimaryAsync(int id, int userId)
        {
            // ابتدا همه واحدهای کاربر را غیر اصلی می‌کنیم
            var allUserUnits = await _repository.Query()
                .Where(u => u.UserId == userId && u.IsPrimary)
                .ToListAsync();

            foreach (var unit in allUserUnits)
            {
                unit.IsPrimary = false;
                _repository.Update(unit);
            }

            // سپس واحد انتخاب شده را اصلی می‌کنیم
            var targetUnit = await _repository.GetByIdAsync(id);
            if (targetUnit != null && targetUnit.UserId == userId)
            {
                targetUnit.IsPrimary = true;
                _repository.Update(targetUnit);
            }

            await _repository.SaveChangesAsync();
        }
    }
}