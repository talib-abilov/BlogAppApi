using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Helpers.Exceptions.Base
{
    public class NegativeOrZeroIdException : BaseException
    {
        public NegativeOrZeroIdException(int statusCode, string errorMessage) : base(statusCode, errorMessage)
        {
        }
    }
}
