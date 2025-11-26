using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ST1B.UI.Core.Behaviors
{
    public class SyncScrollBehavior : Behavior<ScrollViewer>
    {
        public ScrollViewer HeaderScroll
        {
            get => (ScrollViewer)GetValue(HeaderScrollProperty);
            set => SetValue(HeaderScrollProperty, value);
        }

        public static readonly DependencyProperty HeaderScrollProperty =
            DependencyProperty.Register("HeaderScroll", typeof(ScrollViewer),
                typeof(SyncScrollBehavior), new PropertyMetadata(null));

        protected override void OnAttached()
        {
            AssociatedObject.ScrollChanged += (s, e) =>
            {
                if (HeaderScroll != null)
                    HeaderScroll.ScrollToHorizontalOffset(e.HorizontalOffset);
            };
        }
    }
}
