using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InVen.Service.Exceptions
{
    public class NotFoundException : Exception
    {
        private int statusCode;
        public NotFoundException(string message) : base(message) 
        {
            statusCode = 403;
        }
    }
}
