using System;
using System.Windows;

namespace ST1B.UI
{
    public static class ViewLocator
    {
        public static FrameworkElement ResolveView(object viewModel)
        {
            var vmType = viewModel.GetType();
            var vmName = vmType.FullName;

            string viewName = vmName
                .Replace(".ViewModels.", ".Views.")
                .Replace("ViewModel", "View");

            var viewType = vmType.Assembly.GetType(viewName);

            if (viewType == null)
                throw new Exception($"View não encontrada para: {vmName}");

            return (FrameworkElement)Activator.CreateInstance(viewType);
        }
    }
}
