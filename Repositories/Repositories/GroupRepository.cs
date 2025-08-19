using Repositories.Repositories.Interfeices;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Group = Domain.Models.Group;
using Microsoft.EntityFrameworkCore;
using Repositories.Repositories.Data;
using System.Linq.Expressions;
using SendGrid.Helpers.Errors.Model;

namespace Repositories.Repositories
{
    public class GroupRepository : BaseRepository<Group>, IGroupRepository
    {
        private readonly AppDbContext _context;

        public GroupRepository()
        {
            _context = new AppDbContext(); 
        }
        public async Task<List<Group>> GetAllWithIncludeAsync()
        {
            return await _context.Groups.Include(m=>m.Education).ToListAsync();
        }

        public async Task<List<Group>> GetAllWithIncludeCondition(Expression<Func<Group, bool>> predicate)
        {
            return await _context.Groups.Include(m => m.Education).Where(predicate).ToListAsync() ?? throw new NotFoundException("Data not found");
        }



    }
}
