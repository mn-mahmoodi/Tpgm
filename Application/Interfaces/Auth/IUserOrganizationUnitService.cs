using Application.DTOs.Auth;
using Application.DTOs.Common;
using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Auth
{
    public interface IUserOrganizationUnitService : IService<Core.Entities.UserOrganizationUnitEntity, UserOrganizationUnitDto, UserOrganizationUnitDto, int>
    {
        Task<List<UserOrganizationUnitDto>> GetByUserIdAsync(int userId);
        Task<List<UserOrganizationUnitDto>> GetByCurrentUserIdAsync();
        Task<List<UserOrganizationUnitDto>> GetByUnitIdAsync(int unitId);

        Task SetPrimaryAsync(int id, int userId);
    }
}
