using Api.Controllers;
using Application.DTOs;
using Application.Interfaces.OperationReport;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.OperationReport
{
    [Route("api/equipment-statuses")]
    public class EquipmentStatusController : BaseController<EquipmentStatusEntity, EquipmentStatusDto, int>
    {
        private readonly IEquipmentStatusService _equipmentStatusService;

        public EquipmentStatusController(
            IEquipmentStatusService service,
            ILogger<EquipmentStatusController> logger)
            : base(service, logger)
        {
            _equipmentStatusService = service;
        }

        [HttpGet("by-report/{reportId}")]
        public async Task<ActionResult<IEnumerable<EquipmentStatusDto>>> GetByReport(int reportId)
        {
            var result = await _equipmentStatusService.GetByReportAsync(reportId);
            return Ok(result);
        }

        [HttpGet("by-asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<EquipmentStatusDto>>> GetByAsset(int assetId)
        {
            var result = await _equipmentStatusService.GetByAssetAsync(assetId);
            return Ok(result);
        }

        [HttpGet("global/{reportId}")]
        public async Task<ActionResult<IEnumerable<EquipmentStatusDto>>> GetGlobalStatuses(int reportId)
        {
            var result = await _equipmentStatusService.GetGlobalStatusesAsync(reportId);
            return Ok(result);
        }
    }
}
