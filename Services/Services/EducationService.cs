using Domain.Models;
using Repositories.Repositories.Interfeices;
using Repositories.Repositories;
using Services.Services.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using SendGrid.Helpers.Errors.Model;

namespace Services.Services
{
    public class EducationService:IEducationService
    {
        private readonly IEducationRepository educationRepository;
        public EducationService()
        {
            educationRepository = new EducationRepository();
        }
        public async Task CreateAsync(Education data)
        {
            await educationRepository.CreateAsync(data);
        }
        public async Task DelateAsync(int id)
        {
            Education education = await educationRepository.GetByIdAsync(id) ?? throw new NotFoundException("Data not found");

            await educationRepository.DelateAsync(education);
        }

        public async Task EditAsync(Education data)
        {
            await educationRepository.EditAsync(data);
        }

        public async Task<List<Education>> GetAllAsync()
        {
            return await educationRepository.GetAllAsync();
        }

        public async Task<List<Education>> GetAllWhitConditionAsync(Expression<Func<Education, bool>> predicate)
        {
            var datas= await educationRepository.GetAllWithIncludeCondition(predicate);
            if(datas.Count==0)
            {
                throw new NotFoundException("Data not found");
            }
            return datas;
               

        }

        public async Task<Education> GetByIdAsync(int id)
        {
            return await educationRepository.GetByIdAsync(id);
        }
    }
}
