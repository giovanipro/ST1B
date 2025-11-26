using Microsoft.Extensions.DependencyInjection;
using ST1B.UI.Core.Factories;
using ST1B.UI.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.UI.Core.Interfaces
{
    public interface INavigationService
    {
        void ShowMainView(Type viewModelType);
        void ShowDetailView(Type viewModelType, object parameter);
    }
}
