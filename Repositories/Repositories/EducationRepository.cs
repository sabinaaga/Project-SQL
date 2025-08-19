using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Repositories.Data;
using Repositories.Repositories.Interfeices;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories
{
    public class EducationRepository:BaseRepository<Education>,IEducationRepository
    {
        private readonly AppDbContext _context;

        public EducationRepository()
        {
            _context=new AppDbContext();
        }

        public async Task<List<Education>> GetAllWithIncludeCondition(Expression<Func<Education, bool>> predicate)
        {
            return await _context.Educations.Include(m => m.Groups).Where(predicate).ToListAsync() ?? throw new NotFoundException("Data not found");
        }

        public async Task<List<Education>> GetAllWithIncludeAsync()
        {
            return await _context.Educations.Include(m => m.Groups).ToListAsync();
        }
    }
}
