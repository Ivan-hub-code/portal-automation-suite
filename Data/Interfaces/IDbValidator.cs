using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{

    public interface IDbValidator<T> : IDisposable
            where T : class
    {
        IDBActions DbActions { get; }

        IEnumerable<string> ValidateRecord(T auditorInsertDto);

        Task<IEnumerable<string>> ValidateRecordAsync(T auditorInsertDto);
    }
}
