using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.UI.Core.Interfaces
{
    public interface ICloseable
    {
        event Action RequestClose;
    }
}
