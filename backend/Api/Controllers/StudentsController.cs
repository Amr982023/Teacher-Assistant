using Api.Security;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class StudentsController : ApiControllerBase
    {
        private readonly IStudentService _students;

        public StudentsController(IStudentService students) => _students = students;

        [HttpGet]
        [RequirePermission(Permissions.ViewStudents)]
        public async Task<IActionResult> GetAll([FromQuery] int? gradeId)
            => FromResult(gradeId.HasValue
                ? await _students.GetByGradeAsync(gradeId.Value)
                : await _students.GetAllAsync());

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewStudents)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _students.GetWithGradeAsync(id));

        [HttpGet("by-code/{code}")]
        [RequirePermission(Permissions.ViewStudents)]
        public async Task<IActionResult> GetByCode(string code) => FromResult(await _students.GetByCodeAsync(code));

        [HttpGet("{id:int}/registrations")]
        [RequirePermission(Permissions.ViewStudents)]
        public async Task<IActionResult> GetRegistrations(int id) => FromResult(await _students.GetWithRegistrationsAsync(id));

        public record CreateStudentRequest(string FirstName, string LastName, string? MidName, string Phone,
            string Gender, string Code, string GuardianPhone, int GradeId, string? Email);

        [HttpPost]
        [RequirePermission(Permissions.ManageStudents)]
        public async Task<IActionResult> Create([FromBody] CreateStudentRequest r)
        {
            var result = await _students.CreateAsync(r.FirstName, r.LastName, r.Phone, r.Gender,
                r.Code, r.GuardianPhone, r.GradeId, r.MidName, r.Email);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPut("{id:int}")]
        [RequirePermission(Permissions.ManageStudents)]
        public async Task<IActionResult> Update(int id, [FromBody] CreateStudentRequest r)
            => FromResult(await _students.UpdateAsync(id, r.FirstName, r.LastName, r.Phone, r.Gender,
                r.Code, r.GuardianPhone, r.GradeId, r.MidName, r.Email));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageStudents)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _students.DeleteAsync(id));
    }
}
