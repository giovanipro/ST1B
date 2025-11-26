using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.UI.Core.Interfaces
{
    public interface IDetailView
    {
        // 💡 CORREÇÃO: Adicionar a definição do evento RequestClose
        event Action RequestClose;

        void LoadDetails(object parameter);
    }
}
