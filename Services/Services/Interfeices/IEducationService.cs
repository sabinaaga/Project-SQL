using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Interfeices
{
    public interface IEducationService
    {
        Task CreateAsync(Education data);
        Task<List<Education>> GetAllAsync();
        Task DelateAsync(int id);
        Task<Education> GetByIdAsync(int id);
        Task<List<Education>> GetAllWhitConditionAsync(Expression<Func<Education, bool>> predicate);
        Task EditAsync(Education data);

    }
}
