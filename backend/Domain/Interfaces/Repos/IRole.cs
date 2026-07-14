using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface IRole : IGeneric<Role>
    {
        Task<Role?> GetByNameAsync(string name);
        Task<bool> IsNameTakenAsync(string name, int? excludeId = null);
        Task<Role?> GetAdminRoleAsync();
    }
}
