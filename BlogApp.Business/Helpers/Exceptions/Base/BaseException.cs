using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Helpers.Exceptions.Base
{
    public class BaseException:Exception
    {
        public int StatusCode { get; set; }
        public string ErrorMessage { get; set; }

        public BaseException(int statusCode,string errorMessage):base(errorMessage)
        {
            ErrorMessage = errorMessage;
            StatusCode = statusCode;
        }
        
    }
}
