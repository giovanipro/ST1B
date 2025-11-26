using System.ComponentModel;
using System.Runtime.CompilerServices;
using FontAwesome.Sharp;
using System.Windows.Media;

namespace ST1B.UI.Core.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        private string _caption;
        private IconChar _icon;
        private SolidColorBrush _color;

        public string Caption
        {
            get => _caption;
            set { _caption = value; OnPropertyChanged(); }
        }

        public IconChar Icon
        {
            get => _icon;
            set { _icon = value; OnPropertyChanged(); }
        }

        public SolidColorBrush Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}