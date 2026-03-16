using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Helpers.Exceptions.Base
{
    public class NotFoundException : BaseException
    {
        public NotFoundException(int statusCode, string errorMessage) : base(statusCode, errorMessage)
        {
        }
    }
}
