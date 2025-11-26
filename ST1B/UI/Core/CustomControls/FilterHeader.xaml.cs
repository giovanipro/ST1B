using ST1B.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ST1B.UI.Core.CustomControls
{
    /// <summary>
    /// Lógica interna para FilterHeader.xaml
    /// </summary>
    public partial class FilterHeader : UserControl
    {
        public ScrollViewer HeaderScroll => HeaderScrollViewer;
        public FilterHeader()
        {
            InitializeComponent();
            ExposedHeaderScroll = HeaderScrollViewer;
        }

        // 1. Propriedade de Dependência para controlar a visibilidade do Filtro de Estoque
        public static readonly DependencyProperty IsStockFilterVisibleProperty =
            DependencyProperty.Register(
                "IsStockFilterVisible",
                typeof(bool),
                typeof(FilterHeader),
                new PropertyMetadata(true, OnIsStockFilterVisibleChanged)); // Adicionado o callback

        public bool IsStockFilterVisible
        {
            get { return (bool)GetValue(IsStockFilterVisibleProperty); }
            set { SetValue(IsStockFilterVisibleProperty, value); }
        }

        public static readonly DependencyProperty StockColumnWidthProperty =
    DependencyProperty.Register("StockColumnWidth", typeof(GridLength), typeof(FilterHeader), new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public GridLength StockColumnWidth
        {
            get { return (GridLength)GetValue(StockColumnWidthProperty); }
            set { SetValue(StockColumnWidthProperty, value); }
        }

        private static void OnIsStockFilterVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FilterHeader control)
            {
                bool isVisible = (bool)e.NewValue;

                // Se for visível, largura é '*'
                if (isVisible)
                {
                    control.StockColumnWidth = new GridLength(1, GridUnitType.Star);
                }
                // Se NÃO for visível, largura é '0' (0 pixels)
                else
                {
                    control.StockColumnWidth = new GridLength(0);
                }
            }
        }

        public ScrollViewer ExposedHeaderScroll
        {
            get => (ScrollViewer)GetValue(ExposedHeaderScrollProperty);
            private set => SetValue(ExposedHeaderScrollPropertyKey, value);
        }

        private static readonly DependencyPropertyKey ExposedHeaderScrollPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ExposedHeaderScroll),
                typeof(ScrollViewer), typeof(FilterHeader),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ExposedHeaderScrollProperty =
            ExposedHeaderScrollPropertyKey.DependencyProperty;

        // =======================
        // FILTERS
        // =======================
        public string SelectedStockFilter
        {
            get => (string)GetValue(SelectedStockFilterProperty);
            set => SetValue(SelectedStockFilterProperty, value);
        }
        public static readonly DependencyProperty SelectedStockFilterProperty =
            DependencyProperty.Register(nameof(SelectedStockFilter), typeof(string), typeof(FilterHeader));

        public string SelectedStatusFilter
        {
            get => (string)GetValue(SelectedStatusFilterProperty);
            set => SetValue(SelectedStatusFilterProperty, value);
        }
        public static readonly DependencyProperty SelectedStatusFilterProperty =
            DependencyProperty.Register(nameof(SelectedStatusFilter), typeof(string), typeof(FilterHeader));

        public string SelectedSortFilter
        {
            get => (string)GetValue(SelectedSortFilterProperty);
            set => SetValue(SelectedSortFilterProperty, value);
        }
        public static readonly DependencyProperty SelectedSortFilterProperty =
            DependencyProperty.Register(nameof(SelectedSortFilter), typeof(string), typeof(FilterHeader));

        // =======================
        // SEARCH
        // =======================
        public string SearchText
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }
        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.Register(nameof(SearchText), typeof(string), typeof(FilterHeader));

        // =======================
        // COMMANDS
        // =======================
        public ICommand SearchCommand
        {
            get => (ICommand)GetValue(SearchCommandProperty);
            set => SetValue(SearchCommandProperty, value);
        }
        public static readonly DependencyProperty SearchCommandProperty =
            DependencyProperty.Register(nameof(SearchCommand), typeof(ICommand), typeof(FilterHeader));

        public ICommand SortCommand
        {
            get => (ICommand)GetValue(SortCommandProperty);
            set => SetValue(SortCommandProperty, value);
        }
        public static readonly DependencyProperty SortCommandProperty =
            DependencyProperty.Register(nameof(SortCommand), typeof(ICommand), typeof(FilterHeader));

        public ICommand AddCommand
        {
            get => (ICommand)GetValue(AddCommandProperty);
            set => SetValue(AddCommandProperty, value);
        }
        public static readonly DependencyProperty AddCommandProperty =
            DependencyProperty.Register(nameof(AddCommand), typeof(ICommand), typeof(FilterHeader));
    }
}