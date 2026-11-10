using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common
{
    /// <summary>فهرست enumها برای Dropdownهای فرانت (جایگزین getAssetStatuses / getConditions و ...)</summary>
    [ApiController]
    [Route("api/enums")]
    [Authorize]
    public class EnumsController : ControllerBase
    {
        private readonly IEnumLabelProvider _labels;
        public EnumsController(IEnumLabelProvider labels) => _labels = labels;

        [HttpGet]
        public IActionResult GetAll() => Ok(_labels.GetAll());

        [HttpGet("{family}")]
        public IActionResult Get(string family)
        {
            var f = _labels.GetFamily(family);
            return f == null ? NotFound() : Ok(f);
        }
    }
}
