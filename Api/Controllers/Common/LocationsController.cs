using Api.Controllers;
using Api.Controllers.HSE;
using Application.DTOs.Common;
using Application.DTOs.HSE;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common
{
    [Route("api/locations")]
    public class LocationsController : BaseController<LocationEntity, LocationDto, LocationDto, int>
    {
        private readonly IService<LocationEntity, LocationDto, LocationDto, int> _locationService;
        public LocationsController(
            IService<LocationEntity, LocationDto, LocationDto, int> locationService,
            ILogger<LocationsController> logger)
            : base(locationService, logger)
        {
            _locationService = locationService;
        }

    }
}

