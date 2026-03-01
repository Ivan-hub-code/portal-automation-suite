using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public interface IObjectValidator<T> where T : class
    {
        IEnumerable<string> ValidateObject(T auditorInsertDto);
    }
}
