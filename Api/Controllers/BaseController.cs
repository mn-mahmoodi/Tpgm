using Api.Configurations;
using Application.DTOs;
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
    public abstract class BaseController<TEntity, TDto, ListDto, TKey> : ControllerBase
        where TEntity : BaseEntity<TKey>
        where TDto : class
        where ListDto : class
    {
        protected readonly IService<TEntity, TDto, ListDto, TKey> _service;
        protected readonly ILogger<BaseController<TEntity, TDto, ListDto, TKey>> _logger;

        protected BaseController(
            IService<TEntity, TDto, ListDto, TKey> service,
            ILogger<BaseController<TEntity, TDto, ListDto, TKey>> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public virtual async Task<ActionResult<ApiListResult<ListDto>>> GetAll([FromQuery] QueryParameters? parameters = null)
        {
            bool usePagination = parameters != null && (
                parameters.PageSize != 20 ||
                parameters.Page != 1 ||
                !string.IsNullOrEmpty(parameters.Search) ||
                !string.IsNullOrEmpty(parameters.Filter) ||
                !string.IsNullOrEmpty(parameters.Sort) ||
                !string.IsNullOrEmpty(parameters.Include)
            );

            try
            {
                PagedResult<ListDto> result;
                if (usePagination)
                {
                    if (parameters!.Page <= 0) parameters.Page = 1;
                    if (parameters.PageSize <= 0) parameters.PageSize = 20;
                    result = await _service.QueryAsync(parameters);
                }
                else
                {
                    var allItems = await _service.GetAllAsync();
                    var itemsList = allItems.ToList();
                    result = new PagedResult<ListDto>
                    {
                        Items = itemsList,
                        Page = 1,
                        PageSize = itemsList.Count > 0 ? itemsList.Count : 1,
                        TotalCount = itemsList.Count
                    };
                }

                var listResult = new ApiListResult<ListDto>(
                    result.Items,
                    result.Page,
                    result.PageSize,
                    result.TotalCount
                );

                return Ok(listResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll");
                return StatusCode(500, ApiListResult<TDto>.Error(
                    ApiResultStatusCode.ServerError,
                    "خطا در دریافت اطلاعات"
                ));
            }
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TDto>> GetById(TKey id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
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
        public virtual async Task<ActionResult<ApiListResult<ListDto>>> Query([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _service.QueryAsync(parameters);
                var listResult = new ApiListResult<ListDto>(
                    result.Items,
                    result.Page,
                    result.PageSize,
                    result.TotalCount
                );
                return Ok(listResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Query");
                return StatusCode(500, new ApiResult<object>(
                    false,
                    ApiResultStatusCode.ServerError,
                    null,
                    "خطا در دریافت اطلاعات"
                ));
            }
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