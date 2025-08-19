using Domain.Models;
using EnsureThat;
using Microsoft.EntityFrameworkCore;
using Repositories.Repositories;
using Repositories.Repositories.Data;
using Repositories.Repositories.Interfeices;
using SendGrid.Helpers.Errors.Model;
using Services.Services.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly AppDbContext context;

       
        public UserService()
        {
            userRepository = new UserReppsitory();
            context = new AppDbContext();
        }

        public async Task CreateAsync(User data)
        {
            await userRepository.CreateAsync(data);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await userRepository.GetAllAsync();
        }

        public async Task<User>  Login(string username, string password)
        {
            return await context.Users.FirstOrDefaultAsync(m => m.UserName == username && m.Password == password)
                  ?? throw new NotFoundException("Data not found");
        }
    }
}
