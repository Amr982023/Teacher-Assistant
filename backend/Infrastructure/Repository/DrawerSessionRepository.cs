using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Interfaces.Repos;
using Domain.Models;
using Infrastructure.Repository.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class DrawerSessionRepository : GenericRepository<DrawerSession>, IDrawerSessionRepository
    {
        public DrawerSessionRepository(CenterDbContext context) : base(context) { }

        public Task<DrawerSession?> GetOpenAsync()
            => _dbSet.Include(s => s.OpenedBy)
                     .Where(s => s.Status == DrawerSessionStatus.Open)
                     .OrderByDescending(s => s.Id)
                     .FirstOrDefaultAsync();

        public Task<DrawerSession?> GetWithUsersAsync(int id)
            => _dbSet.Include(s => s.OpenedBy)
                     .Include(s => s.ClosedBy)
                     .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<(IReadOnlyList<DrawerSession> Items, int Total)> GetPagedAsync(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _dbSet.Include(s => s.OpenedBy).Include(s => s.ClosedBy).AsQueryable();
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(s => s.Id)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            return (items, total);
        }
    }
}
