using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace ST1B.UI.Core.Behaviors
{
    public class SelectRowOnFocusBehavior : Behavior<DataGrid>
    {
        protected override void OnAttached()
        {
            AssociatedObject.GotFocus += OnGotFocus;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.GotFocus -= OnGotFocus;
        }

        public void OnGotFocus(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is FrameworkElement fe)
            {
                var row = DataGridRow.GetRowContainingElement(fe);
                if (row != null)
                    row.IsSelected = true;
            }
        }
    }
}
