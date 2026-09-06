using Api.Controllers;
using Application.DTOs.HSE;
using Application.DTOs.Warehouse;
using Application.Interfaces.HSE;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers.HSE;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HSERecordsController : BaseController<HSERecordEntity, HSERecordDto, HSERecordDto, int>
{
    //private readonly IHSERecordService _hseRecordService;
    private readonly IService<HSERecordEntity, HSERecordDto, HSERecordDto, int> _hseRecordService;
    public HSERecordsController(
        IService<HSERecordEntity, HSERecordDto, HSERecordDto, int> hseRecordService,
        ILogger<HSERecordsController> logger)
        : base(hseRecordService, logger)
    {
        _hseRecordService = hseRecordService;
    }

}


