using System.ComponentModel.DataAnnotations;

namespace Celestial.Agency.Api.Areas.Admin.Models.Dto;

public class AddRoleToUserDto
{
    [Required] public string UserId { get; set; }

    [Required] public string RoleName { get; set; }
}

public class MakeRoleDto
{
    [Required] public string RoleName { get; set; }
}

public sealed class AdminUserItemDto
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool PhoneNumberConfirmed { get; set; }
    public List<string> Roles { get; set; } = new();
}

public sealed class AdminUserListDto
{
    public List<AdminUserItemDto> Items { get; set; } = new();
    public List<string> AvailableRoles { get; set; } = new();
    public Core.DAL.Model.Global.PaginationMeta Pagination { get; set; } = new();
}