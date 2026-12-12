using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/locations")]
[Authorize]
[ApiResultFilter]
public class LocationsController : BaseController<LocationEntity, LocationDto, LocationDto, int>
{
    public LocationsController(
        IService<LocationEntity, LocationDto, LocationDto, int> locationService,
        ILogger<LocationsController> logger)
        : base(locationService, logger)
    {
    }
}
