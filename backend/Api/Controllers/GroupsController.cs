using Api.Security;
using Application.ServicesInterfaces;
using Domain.Common.Roles;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class GroupsController : ApiControllerBase
    {
        private readonly IGroupService _groups;
        private readonly IStudentGroupAggregationService _enrollments;

        public GroupsController(IGroupService groups, IStudentGroupAggregationService enrollments)
        {
            _groups = groups;
            _enrollments = enrollments;
        }

        public record CreateGroupRequest(string Name, int SubjectGradeHandlerId, DateTime FirstSessionDate);

        [HttpGet]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetAll([FromQuery] int? gradeId)
            => FromResult(gradeId.HasValue ? await _groups.GetByGradeAsync(gradeId.Value) : await _groups.GetAllAsync());

        [HttpGet("{id:int}")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetById(int id) => FromResult(await _groups.GetWithSubjectGradeDetailsAsync(id));

        [HttpGet("{id:int}/sessions")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetWithSessions(int id) => FromResult(await _groups.GetWithSessionsAsync(id));

        [HttpGet("by-student/{studentId:int}")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetByStudent(int studentId)
            => FromResult(await _groups.GetByStudentWithDetailsAsync(studentId));

        [HttpPost]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Create([FromBody] CreateGroupRequest r)
        {
            var result = await _groups.CreateAsync(r.Name, r.SubjectGradeHandlerId, r.FirstSessionDate);
            return FromResultCreated(result, nameof(GetById), new { id = result.Value?.Id });
        }

        [HttpPut("{id:int}")]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Update(int id, [FromBody] CreateGroupRequest r)
            => FromResult(await _groups.UpdateAsync(id, r.Name, r.SubjectGradeHandlerId, r.FirstSessionDate));

        [HttpDelete("{id:int}")]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Delete(int id) => FromResult(await _groups.DeleteAsync(id));

        // ---------- Enrollment ----------
        [HttpPost("{id:int}/enroll/{studentId:int}")]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Enroll(int id, int studentId) => FromResult(await _enrollments.EnrollAsync(studentId, id));

        [HttpDelete("{id:int}/enroll/{studentId:int}")]
        [RequirePermission(Permissions.ManageGroups)]
        public async Task<IActionResult> Unenroll(int id, int studentId) => FromResult(await _enrollments.UnenrollAsync(studentId, id));

        [HttpGet("{id:int}/students")]
        [RequirePermission(Permissions.ViewGroups)]
        public async Task<IActionResult> GetStudents(int id) => FromResult(await _enrollments.GetByGroupAsync(id));
    }
}
