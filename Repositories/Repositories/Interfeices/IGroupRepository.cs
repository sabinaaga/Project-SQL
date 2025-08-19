using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories.Interfeices
{
    public interface IGroupRepository: IBaseRepository<Group>
    {
        Task<List<Group>> GetAllWithIncludeAsync();

        Task<List<Group>> GetAllWithIncludeCondition(Expression<Func<Group, bool>> predicate);

    }
}
