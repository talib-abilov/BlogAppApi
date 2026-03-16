using BlogApp.Business.Helpers.Exceptions.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Helpers.Exceptions.User
{
    public class UserException : BaseException
    {
        public UserException(int statusCode, string errorMessage) : base(statusCode, errorMessage)
        {
        }
    }
}
