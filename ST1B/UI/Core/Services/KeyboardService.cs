using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ST1B.UI.Core.Interfaces;

namespace ST1B.UI.Core.Services
{
    public static class KeyboardService
    {
        // Adicionamos o parâmetro focusableView para poder trabalhar com a navegação
        public static void HandlePreviewKeyDown(object sender, KeyEventArgs e, IFocusableView focusableView)
        {
            var focused = Keyboard.FocusedElement;

            // ================================
            // 1) ComboBox
            // ================================
            if (focused is ComboBox combo)
            {
                if (e.Key == Key.Enter)
                {
                    combo.IsDropDownOpen = !combo.IsDropDownOpen;
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape && combo.IsDropDownOpen)
                {
                    combo.IsDropDownOpen = false;
                    e.Handled = true;
                }
                else if (e.Key == Key.Up)
                {
                    if (combo.SelectedIndex > 0) combo.SelectedIndex--;
                    e.Handled = true;
                }
                else if (e.Key == Key.Down)
                {
                    if (combo.SelectedIndex < combo.Items.Count - 1)
                        combo.SelectedIndex++;
                    e.Handled = true;
                }
                return;
            }

            // ================================
            // 2) TextBox / PasswordBox
            // ================================
            if (focused is TextBox txt)
            {
                if (e.Key == Key.Escape)
                {
                    txt.Text = string.Empty;
                    e.Handled = true;
                }
                else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control)
                {
                    txt.SelectAll();
                    e.Handled = true;
                }
                else if (e.Key == Key.Back && Keyboard.Modifiers == ModifierKeys.Control)
                {
                    DeletePreviousWord(txt);
                    e.Handled = true;
                }

                return;
            }

            if (focused is PasswordBox pwd)
            {
                if (e.Key == Key.Escape)
                {
                    pwd.Clear();
                    e.Handled = true;
                }
                return;
            }

            // ================================
            // 3) CheckBox
            // ================================
            if (focused is CheckBox chk)
            {
                if (e.Key == Key.Enter || e.Key == Key.Space)
                {
                    chk.IsChecked = !chk.IsChecked;
                    e.Handled = true;
                }
                return;
            }

            // ================================
            // 4) DatePicker
            // ================================
            if (focused is DatePicker date)
            {
                if (e.Key == Key.Enter)
                {
                    date.IsDropDownOpen = !date.IsDropDownOpen;
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape && date.IsDropDownOpen)
                {
                    date.IsDropDownOpen = false;
                    e.Handled = true;
                }
                else if (e.Key == Key.Up)
                {
                    date.SelectedDate = (date.SelectedDate ?? DateTime.Now).AddDays(1);
                    e.Handled = true;
                }
                else if (e.Key == Key.Down)
                {
                    date.SelectedDate = (date.SelectedDate ?? DateTime.Now).AddDays(-1);
                    e.Handled = true;
                }
                return;
            }

            if (focused is Button btn)
            {
                if (e.Key == Key.Enter)
                {
                    if (btn.Command != null && btn.Command.CanExecute(btn.CommandParameter))
                        btn.Command.Execute(btn.CommandParameter);

                    e.Handled = true;
                }
                return;
            }

            // ================================
            // 5.b) RadioButton
            // ================================
            if (focused is RadioButton rb)
            {
                if (e.Key == Key.Enter)
                {
                    if (rb.Command != null && rb.Command.CanExecute(rb.CommandParameter))
                        rb.Command.Execute(rb.CommandParameter);

                    e.Handled = true;
                }
                return;
            }

            // ================================
            // 6) DataGrid
            // ================================
            if (focused is DataGrid dg)
            {
                if (e.Key == Key.Enter)
                {
                    if (dg.CurrentItem != null)
                    {
                        dg.BeginEdit();
                    }

                    e.Handled = true;
                }
                else if (e.Key == Key.Escape)
                {
                    dg.CancelEdit();
                    e.Handled = true;
                }
                else if (e.Key == Key.Delete)
                {
                    // Deletar linha inteira
                    if (!dg.IsReadOnly && dg.SelectedItem != null)
                    {
                        dg.Items.Remove(dg.SelectedItem);
                        e.Handled = true;
                    }
                }

                return;
            }
        }

        // ==========================================
        // Métodos auxiliares
        // ==========================================

        private static void DeletePreviousWord(TextBox txt)
        {
            int caret = txt.CaretIndex;
            if (caret == 0) return;

            int lastSpace = txt.Text.LastIndexOf(' ', caret - 1);
            int start = lastSpace == -1 ? 0 : lastSpace + 1;

            txt.Text = txt.Text.Remove(start, caret - start);
            txt.CaretIndex = start;
        }
    }
}