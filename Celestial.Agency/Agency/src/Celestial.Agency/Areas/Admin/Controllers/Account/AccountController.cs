using Celestial.Agency.Api.Areas.Admin.Models.Dto;
using Celestial.Agency.Api.Identity.Model;
using Celestial.Agency.Core.DAL.Model.Global;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Celestial.Agency.Api.Areas.Admin.Controllers.Account;

public class AccountController : BaseController
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<User> _userManager;

    public AccountController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    /// <summary>فهرست کاربران برای صفحه‌ی «مسافران» در پنل مدیریت.</summary>
    [HttpGet]
    public async Task<IActionResult> GetUserList([FromQuery] string? search, [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

        var query = _userManager.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.UserName!.Contains(search)
                                     || u.Name.Contains(search)
                                     || u.LastName.Contains(search)
                                     || u.PhoneNumber!.Contains(search));

        var totalRecords = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(u => u.UserName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AdminUserItemDto
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                Name = u.Name,
                LastName = u.LastName,
                PhoneNumber = u.PhoneNumber ?? string.Empty,
                Email = u.Email ?? string.Empty,
                PhoneNumberConfirmed = u.PhoneNumberConfirmed
            })
            .ToListAsync(cancellationToken);

        var roleNames = await _roleManager.Roles.Select(r => r.Name!).ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            var user = await _userManager.FindByIdAsync(item.Id);
            if (user != null)
                item.Roles = (await _userManager.GetRolesAsync(user)).ToList();
        }

        var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        return Ok(new AdminUserListDto
        {
            Items = items,
            AvailableRoles = roleNames,
            Pagination = new PaginationMeta
            {
                TotalRecords = totalRecords,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                NextPage = pageNumber < totalPages ? pageNumber + 1 : null,
                PrevPage = pageNumber > 1 ? pageNumber - 1 : null
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> AddRoleToUser([FromBody] AddRoleToUserDto request)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) return NotFound($"User with ID {request.UserId} not found.");

        if (!await _roleManager.RoleExistsAsync(request.RoleName)) return BadRequest("Role not found");

        var result = await _userManager.AddToRoleAsync(user, request.RoleName);
        if (result.Succeeded) return Ok($"Role {request.RoleName} added to user {user.UserName}.");

        return BadRequest(result.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> MakeRole([FromBody] MakeRoleDto request)
    {
        var response = await _roleManager.CreateAsync(new IdentityRole(request.RoleName));
        if (response.Succeeded) return Ok();
        return BadRequest(response.Errors);
    }
}