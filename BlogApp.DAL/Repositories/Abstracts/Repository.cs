using BlogApp.Core.Models;
using BlogApp.DAL.Context;
using BlogApp.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.DAL.Repositories.Abstracts
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly BlogAppDbContext _context;

        public Repository(BlogAppDbContext context)
        {
            _context = context;
        }

        public DbSet<TEntity> Table => _context.Set<TEntity>();

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await Table.AddAsync(entity);
            return entity;
        }

        public void Delete(TEntity entity)
        {
            Table.Remove(entity);
        }

        public IQueryable<TEntity> FindAll(Expression<Func<TEntity, bool>> expression)
        {
            return Table.Where(x => x.IsDeleted).Where(expression);
        }

        public IQueryable<TEntity> GetAll()
        {
            return Table.Where(x=>!x.IsDeleted);
        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
            return await Table.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<bool> IsExistsAsync(Expression<Func<TEntity, bool>> expression)
        {
           return await Table.AnyAsync(expression);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void SoftDelete(TEntity entity)
        {
            entity.IsDeleted=true;
            Table.Update(entity);
        }

        public void Update(TEntity entity)
        {     
            Table.Update(entity);
            entity.UpdatedAt = DateTime.Now;
        }
    }
}
