using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Exceptions
{
    public class UnableToSaveDataException: Exception
    {
        public UnableToSaveDataException(string message) : base(message)
        {

        }

        public UnableToSaveDataException(): base("No data to be saved or DB Error")
        {

        }
    }
}
