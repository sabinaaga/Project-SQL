using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories.Interfeices
{
    public interface IStudentRepository:IBaseRepository<Student>
    {
        Task<List<Student>> GetAllWithIncludeAsync();

    }
}
