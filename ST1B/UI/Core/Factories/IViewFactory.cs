using System;

namespace ST1B.UI.Core.Factories
{
    public interface IViewFactory
    {
        object GetViewForViewModel(Type viewModelType);
    }
}