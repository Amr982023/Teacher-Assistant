using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Interfaces.Generic;
using Domain.Models;

namespace Domain.Interfaces.Repos
{
    public interface IDrawerSessionRepository : IGeneric<DrawerSession>
    {
        /// <summary>The single session that is currently open, if any.</summary>
        Task<DrawerSession?> GetOpenAsync();

        Task<DrawerSession?> GetWithUsersAsync(int id);

        /// <summary>Most recent first, with opener/closer names loaded.</summary>
        Task<(IReadOnlyList<DrawerSession> Items, int Total)> GetPagedAsync(int page, int pageSize);
    }
}
