using BlogApp.Core.Models;
using BlogApp.DAL.Context;
using BlogApp.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.DAL.Repositories.Abstracts
{
    public class CategoryRepository : Repository<Category>,ICategoryRepository
    {
        public CategoryRepository(BlogAppDbContext context) : base(context)
        {
        }
    }
}
