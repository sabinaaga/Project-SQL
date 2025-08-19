using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Interfeices
{
    public interface IGroupService
    {
        Task CreateAsync(Group data);
        Task<List<Group>> GetAllAsync();
        Task DelateAsync(int id);
        Task<Group> GetByIdAsync(int id);
        Task<List<Group>> GetAllWhitConditionAsync(Expression<Func<Group, bool>> predicate);
        Task EditAsync(Group data);

    }
}
