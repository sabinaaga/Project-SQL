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
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository groupRepository;
        private readonly IEducationRepository educationRepository;

       public GroupService()
        {
            groupRepository=new GroupRepository();
            educationRepository=new EducationRepository();
        }
        public async Task CreateAsync(Group data)
        {
            await groupRepository.CreateAsync(data);
        }

        public async Task DelateAsync(int id)
        {
            Group group = await groupRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Data not found");

            await groupRepository.DelateAsync(group);
        }

        public async  Task EditAsync(Group data)
        {
            await groupRepository.EditAsync(data);

        }

        public async Task<List<Group>> GetAllAsync()
        {
            return await groupRepository.GetAllWithIncludeAsync();
        }

        public async Task<List<Group>> GetAllWhitConditionAsync(Expression<Func<Group, bool>> predicate)
        {
            var result = await groupRepository.GetAllWithIncludeCondition(predicate);
            if (result.Count == 0)
            {
                throw new NotFoundException("Data not found");
            }
            return result;



        }
        public async Task<Group> GetByIdAsync(int id)
        {
            return await groupRepository.GetByIdAsync(id);
            
        }
    }
}
