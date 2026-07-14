using Api.Security;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class RolesController : ApiControllerBase
    {
        private readonly IRoleService _roles;

        public RolesController(IRoleService roles) => _roles = roles;

        [HttpGet("permissions")]
        [RequirePermission(Permissions.ViewRoles)]
        public IActionResult PermissionCatalog() => Ok(_roles.GetPermissionCatalog());

        [HttpGet]
        [RequirePermission(Permissions.ViewRoles)]
        public async Task<IActionResult> GetAll() => FromResult(await _roles.GetAllAsync());

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewRoles)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _roles.GetByIdAsync(id));

        [HttpPost]
        [RequirePermission(Permissions.ManageRoles)]
        public async Task<IActionResult> Create([FromBody] CreateRoleRequest request)
        {
            var result = await _roles.CreateAsync(request);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPut("{id:int}")]
        [RequirePermission(Permissions.ManageRoles)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleRequest request)
            => FromResult(await _roles.UpdateAsync(id, request));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageRoles)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _roles.DeleteAsync(id));
    }
}
