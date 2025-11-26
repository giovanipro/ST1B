using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ST1B.UI.Core.Interfaces
{
    public interface IKeyboardHandler
    {
        bool HandleKey(KeyEventArgs e);
    }
}
