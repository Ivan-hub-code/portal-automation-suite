using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{

    internal interface ITransactionOperation : IDisposable
    {
        /// <summary>
        /// Contiene el tiempo máximo que la transacción estará esperando antes de hacer rollback
        /// </summary>
        TimeSpan TimeOutValue { get; }

        /// <summary>
        /// Indica a nuestra transacción que todas las operaciones fueron realizadas exítosamente y que se deben reflejar en BD
        /// </summary>
        void Commit();
    }
}
