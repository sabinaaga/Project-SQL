using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Interfeices
{
    public interface IUserService
    {
        Task CreateAsync(User data);
        Task<List<User>> GetAllAsync();
        public Task<User> Login(string username, string password);

    }
}
