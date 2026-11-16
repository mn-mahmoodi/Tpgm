using Api.Configurations;
using Application.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Auth
{
    [Route("api/users")]
    [Authorize]
    [ApiResultFilter]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<UserEntity> _userManager;

        public UsersController(UserManager<UserEntity> userManager)
        {
            _userManager = userManager;
        }

        /// <summary>
        /// فهرست کاربران فعال (برای لیست‌های انتخاب نیروی انسانی)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetAll([FromQuery] string? search)
        {
            var query = _userManager.Users.Where(u => u.IsActive && !u.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(u => u.UserName != null && u.UserName.Contains(search));

            var users = await query
                .OrderBy(u => u.UserName)
                .Select(u => new UserLookupDto
                {
                    Id = u.Id,
                    UserName = u.UserName ?? "",
                    FullName = u.People != null ? u.People.Name + " " + u.People.LastName : (u.UserName ?? "")
                })
                .Take(200)
                .ToListAsync();

            return Ok(users);
        }
    }
}
