using Api.Configurations;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ApiResultFilter]
    public abstract class BaseController<TEntity, TDto, TKey> : ControllerBase
        where TEntity : BaseEntity<TKey>
        where TDto : class
    {
        protected readonly IService<TEntity, TDto, TKey> _service;
        protected readonly ILogger<BaseController<TEntity, TDto, TKey>> _logger;

        protected BaseController(
            IService<TEntity, TDto, TKey> service,
            ILogger<BaseController<TEntity, TDto, TKey>> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public virtual async Task<ActionResult<PagedResult<TDto>>> GetAll([FromQuery] QueryParameters? parameters = null)
        {
            // Always return PagedResult for consistent response structure
            // If pagination parameters are provided, use them; otherwise return all items in a PagedResult structure
            bool usePagination = parameters != null && (
                parameters.PageSize != 20 || 
                parameters.Page != 1 || 
                !string.IsNullOrEmpty(parameters.Search) || 
                !string.IsNullOrEmpty(parameters.Filter) ||
                !string.IsNullOrEmpty(parameters.Sort) ||
                !string.IsNullOrEmpty(parameters.Include)
            );

            if (usePagination)
            {
                // Ensure valid default values
                if (parameters!.Page <= 0) parameters.Page = 1;
                if (parameters.PageSize <= 0) parameters.PageSize = 20;
                
                var result = await _service.QueryAsync(parameters);
                return Ok(result);
            }
            
            // Return all items wrapped in PagedResult for consistent structure
            var allItems = await _service.GetAllAsync();
            var allItemsList = allItems.ToList();
            var totalCount = allItemsList.Count;
            var pagedResult = new PagedResult<TDto>
            {
                Data = allItemsList,
                Page = 1,
                PageSize = totalCount > 0 ? totalCount : 1, // Avoid division by zero in TotalPages
                TotalCount = totalCount
            };
            
            return Ok(pagedResult);
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TDto>> GetById(TKey id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
            //return result == null ? NotFound() : Ok(result);

        }

        [HttpPost]
        public virtual async Task<ActionResult<TDto>> Create([FromBody] TDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = GetKeyValue(result) }, result);
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update(TKey id, [FromBody] TDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(TKey id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpDelete("{id}/soft")]
        public virtual async Task<IActionResult> SoftDelete(TKey id)
        {
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }

        [HttpGet("query")]
        public virtual async Task<ActionResult<PagedResult<TDto>>> Query([FromQuery] QueryParameters parameters)
        {
            var result = await _service.QueryAsync(parameters);
            return Ok(result);
        }

        protected virtual TKey GetKeyValue(TDto dto)
        {
            var property = typeof(TDto).GetProperty("Id");
            if (property != null)
            {
                return (TKey)property.GetValue(dto)!;
            }
            throw new InvalidOperationException($"DTO {typeof(TDto).Name} does not have an Id property");
        }
    }
}