using ST1B.Core.Interfaces;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ST1B.UI.Core.CustomControls
{
    public partial class PaginationFooter : UserControl
    {
        public PaginationFooter()
        {
            InitializeComponent();
        }

        // ===========================
        // DEPENDENCY PROPERTIES
        // ===========================

        public int TotalRecords
        {
            get => (int)GetValue(TotalRecordsProperty);
            set => SetValue(TotalRecordsProperty, value);
        }
        public static readonly DependencyProperty TotalRecordsProperty =
            DependencyProperty.Register(nameof(TotalRecords), typeof(int), typeof(PaginationFooter));

        public int CurrentPage
        {
            get => (int)GetValue(CurrentPageProperty);
            set => SetValue(CurrentPageProperty, value);
        }
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(PaginationFooter));

        public int TotalPages
        {
            get => (int)GetValue(TotalPagesProperty);
            set => SetValue(TotalPagesProperty, value);
        }
        public static readonly DependencyProperty TotalPagesProperty =
            DependencyProperty.Register(nameof(TotalPages), typeof(int), typeof(PaginationFooter));

        public int RowsPerPage
        {
            get => (int)GetValue(RowsPerPageProperty);
            set => SetValue(RowsPerPageProperty, value);
        }
        public static readonly DependencyProperty RowsPerPageProperty =
            DependencyProperty.Register(nameof(RowsPerPage), typeof(int), typeof(PaginationFooter));

        public string PageInfo
        {
            get => (string)GetValue(PageInfoProperty);
            set => SetValue(PageInfoProperty, value);
        }
        public static readonly DependencyProperty PageInfoProperty =
            DependencyProperty.Register(nameof(PageInfo), typeof(string), typeof(PaginationFooter));

        // ===========================
        // COMMANDS
        // ===========================

        public ICommand NextCommand
        {
            get => (ICommand)GetValue(NextCommandProperty);
            set => SetValue(NextCommandProperty, value);
        }
        public static readonly DependencyProperty NextCommandProperty =
            DependencyProperty.Register(nameof(NextCommand), typeof(ICommand), typeof(PaginationFooter));

        public ICommand PreviousCommand
        {
            get => (ICommand)GetValue(PreviousCommandProperty);
            set => SetValue(PreviousCommandProperty, value);
        }
        public static readonly DependencyProperty PreviousCommandProperty =
            DependencyProperty.Register(nameof(PreviousCommand), typeof(ICommand), typeof(PaginationFooter));

        public ICommand RowCountChangedCommand
        {
            get => (ICommand)GetValue(RowCountChangedCommandProperty);
            set => SetValue(RowCountChangedCommandProperty, value);
        }
        public static readonly DependencyProperty RowCountChangedCommandProperty =
            DependencyProperty.Register(nameof(RowCountChangedCommand), typeof(ICommand), typeof(PaginationFooter));

        // ===========================
        // EVENTS
        // ===========================

        public void RowsPerPage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Executa comando para atualizar paginação
            RowCountChangedCommand?.Execute(null);
        }
    }
}