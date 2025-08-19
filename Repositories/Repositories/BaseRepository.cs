using Domain.Common;
using EnsureThat;
using Microsoft.EntityFrameworkCore;
using Repositories.Exceptions;
using Repositories.Repositories.Data;
using Repositories.Repositories.Interfeices;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository()
        {
            context = new AppDbContext();
            _dbSet = context.Set<T>();
        }
        public async Task CreateAsync(T data)
        {
            await _dbSet.AddAsync(data);
            await context.SaveChangesAsync();
        }
        public async Task DelateAsync(T data)
        {
            _dbSet.Remove(data);
            await context.SaveChangesAsync();
        }

        public async Task EditAsync(T data)
        {
            _dbSet.Update(data);
            await context.SaveChangesAsync();


        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<List<T>> GetAllWhitConditionAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }




        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id) ?? throw new NotFoundException("Data not found"); 
        }

      
    }
}
