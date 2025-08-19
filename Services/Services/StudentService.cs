using Domain.Models;
using Repositories.Repositories;
using Repositories.Repositories.Interfeices;
using SendGrid.Helpers.Errors.Model;
using Services.Services.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class StudentService:IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService()
        {
            _studentRepository=new StudentRepository();
        }

        public async Task CreateAsync(Student data)
        {
             await _studentRepository.CreateAsync(data);
        }

        public async Task DelateAsync(int id)
        {
            Student student = await _studentRepository.GetByIdAsync(id) ?? throw new NotFoundException("Data not found");

            await _studentRepository.DelateAsync(student);

        }

        public async Task EditAsync(Student data)
        {
            await _studentRepository.EditAsync(data);
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _studentRepository.GetAllAsync();

        }

        public async Task<List<Student>> GetAllWhitConditionAsync(Expression<Func<Student, bool>> predicate)
        {
            var result = await _studentRepository.GetAllWhitConditionAsync(predicate);
            if (result.Count == 0)
            {
                throw new NotFoundException("Data not found");
            }
            return result;
        }

        public async Task<List<Student>> GetAllWithGroupsAndEducations()
        {
            return await _studentRepository.GetAllWithIncludeAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _studentRepository.GetByIdAsync(id);
        }
    }
}
