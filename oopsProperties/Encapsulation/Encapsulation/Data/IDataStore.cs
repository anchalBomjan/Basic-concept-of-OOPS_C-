using Encapsulation.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Data
{
    public interface IDataStore
    {
        void Save(BankData data);
        BankData Load();
    }
}
