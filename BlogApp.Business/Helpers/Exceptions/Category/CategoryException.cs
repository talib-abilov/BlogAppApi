using BlogApp.Business.Helpers.Exceptions.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Helpers.Exceptions.Category
{
    public class CategoryException : BaseException
    {
        public CategoryException(int statusCode, string errorMessage) : base(statusCode, errorMessage)
        {
        }
    }
}
