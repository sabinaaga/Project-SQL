using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Repositories.Repositories.Data;
using Repositories.Repositories.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories
{
    public class StudentRepository:BaseRepository<Student>,IStudentRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Student> _dbSet;


        public StudentRepository()
        {
            _context=new AppDbContext();

        }
        //public async Task<List<Student>> GetAllWithIncludeAsync()
        //{
        //    return await _context.Students.Include(m => m.StudentGroups).
        //        ThenInclude(ms => ms.Group).ThenInclude(s => s.StudentGroups)
        //        .ThenInclude(sf=>sf.Student).                ToListAsync();
        //}

        public async Task<List<Student>> GetAllWithIncludeAsync()
        {
            return await _context.Students.Include(m => m.StudentGroups).
               ThenInclude(sf => sf.Student).ThenInclude(s => s.StudentGroups)
                .ThenInclude(sf => sf.Group).ThenInclude(n=>n.Education).ToListAsync();
        }



    }
}
