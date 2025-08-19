using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Interfeices
{
    public interface IStudentService
    {
        Task CreateAsync(Student data);

        Task<List<Student>> GetAllAsync();
        Task DelateAsync(int id);
        Task<Student> GetByIdAsync(int id);
        Task<List<Student>> GetAllWhitConditionAsync(Expression<Func<Student, bool>> predicate);
        Task EditAsync(Student data);
        Task<List<Student>> GetAllWithGroupsAndEducations();


    }
}
