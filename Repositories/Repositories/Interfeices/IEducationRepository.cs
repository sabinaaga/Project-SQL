using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories.Interfeices
{
    public interface IEducationRepository:IBaseRepository<Education>
    {
        Task<List<Education>> GetAllWithIncludeCondition(Expression<Func<Education, bool>> predicate);
        Task<List<Education>> GetAllWithIncludeAsync();

    }
}
