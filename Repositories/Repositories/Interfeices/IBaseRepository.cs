using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories.Interfeices
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        Task CreateAsync(T data);
        Task<List<T>> GetAllAsync();
        Task DelateAsync(T data);
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllWhitConditionAsync(Expression<Func<T, bool>> predicate);
        Task EditAsync(T data);
    }
}
