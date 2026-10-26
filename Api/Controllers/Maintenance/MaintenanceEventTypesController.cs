using Core.Entities.Maintenance;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/maintenance-event-types")]
public class MaintenanceEventTypesController : ControllerBase
{
    private readonly IRepository<MaintenanceEventTypeEntity, int> _repo;

    public MaintenanceEventTypesController(IRepository<MaintenanceEventTypeEntity, int> repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _repo.Query().Where(x => x.IsActive).ToListAsync();
        return Ok(items);
    }
}