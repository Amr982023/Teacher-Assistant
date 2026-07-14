using System.Linq;
using Api.Security;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class UsersController : ApiControllerBase
    {
        private readonly IUserService _users;

        public UsersController(IUserService users) => _users = users;

        [HttpGet]
        [RequirePermission(Permissions.ViewUsers)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _users.GetAllAsync();
            if (!result.IsSuccess) return BadRequest(new { message = result.ErrorMessage });

            var dtos = result.Value!.Select(u => new UserListItemDto(
                u.Id, u.FullName, u.UserName, u.Email, u.PersonalPhone,
                u.IsActive, u.RoleId, u.Role?.Name));

            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewUsers)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _users.GetWithPersonAsync(id));

        [HttpPost]
        [RequirePermission(Permissions.ManageUsers)]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            var created = await _users.CreateAsync(
                request.FirstName, request.LastName, request.Phone, request.Gender,
                request.UserName, request.Email, "0", request.Password, request.MidName);

            if (!created.IsSuccess)
                return BadRequest(new { message = created.ErrorMessage });

            var assign = await _users.AssignRoleAsync(created.Value!.Id, request.RoleId);
            if (!assign.IsSuccess)
                return BadRequest(new { message = assign.ErrorMessage });

            return CreatedAtAction(nameof(GetById), new { id = created.Value.Id }, created.Value);
        }

        [HttpPut("{id:int}")]
        [RequirePermission(Permissions.ManageUsers)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
            => FromResult(await _users.UpdateProfileAsync(
                id, request.FirstName, request.LastName, request.Phone, request.Gender, request.Email, request.MidName));

        [HttpPut("{id:int}/role/{roleId:int}")]
        [RequirePermission(Permissions.ManageUsers)]
        public async Task<IActionResult> AssignRole(int id, int roleId)
            => FromResult(await _users.AssignRoleAsync(id, roleId));

        [HttpPut("{id:int}/active/{isActive:bool}")]
        [RequirePermission(Permissions.ManageUsers)]
        public async Task<IActionResult> SetActive(int id, bool isActive)
            => FromResult(await _users.SetActiveAsync(id, isActive));

        [HttpPut("{id:int}/password")]
        [RequirePermission(Permissions.ManageUsers)]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request)
            => FromResult(await _users.ResetPasswordAsync(id, request.NewPassword));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageUsers)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _users.DeleteAsync(id));
    }

    public record ResetPasswordRequest(string NewPassword);
}
