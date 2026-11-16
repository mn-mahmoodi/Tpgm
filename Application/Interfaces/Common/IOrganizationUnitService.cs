using Application.DTOs.Auth;
using Application.DTOs.Common;
using Core.Interfaces;

namespace Application.Interfaces.Common
{
    public interface IOrganizationUnitService : IService<Core.Entities.OrganizationUnitEntity, OrganizationUnitDto, OrganizationUnitDto, int>
    {
        Task<List<OrganizationUnitDto>> GetTreeAsync();
        Task<List<OrganizationUnitDto>> GetChildrenAsync(int parentId);
    }


}