using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class RoleRepository : GenericRepository<Role>, IRole
    {
        public RoleRepository(CenterDbContext context) : base(context) { }

        public new async Task<System.Collections.Generic.IEnumerable<Role>> GetAllAsync()
            => await _dbSet.Include(r => r.Users).ToListAsync();

        public new async Task<Role?> GetByIdAsync(int id)
            => await _dbSet.Include(r => r.Users).FirstOrDefaultAsync(r => r.Id == id);

        public async Task<Role?> GetByNameAsync(string name)
            => await _dbSet.FirstOrDefaultAsync(r => r.Name == name);

        public async Task<bool> IsNameTakenAsync(string name, int? excludeId = null)
            => await _dbSet.AnyAsync(r => r.Name == name && (excludeId == null || r.Id != excludeId));

        public async Task<Role?> GetAdminRoleAsync()
            => await _dbSet.FirstOrDefaultAsync(r => r.IsSystemRole);
    }
}
