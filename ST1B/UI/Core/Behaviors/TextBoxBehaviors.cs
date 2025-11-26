using System.Windows;
using System.Windows.Controls;

namespace ST1B.UI.Core.Behaviors
{
    public static class TextBoxBehaviors
    {
        // Cria o Attached Property
        public static readonly DependencyProperty SetSelectionStartProperty =
            DependencyProperty.RegisterAttached(
                "SetSelectionStart",
                typeof(bool),
                typeof(TextBoxBehaviors),
                new PropertyMetadata(false, OnSetSelectionStartChanged));

        // Definir o valor do Attached Property
        public static void SetSetSelectionStart(UIElement element, bool value)
        {
            element.SetValue(SetSelectionStartProperty, value);
        }

        // Obter o valor do Attached Property
        public static bool GetSetSelectionStart(UIElement element)
        {
            return (bool)element.GetValue(SetSelectionStartProperty);
        }

        // Quando o valor do Attached Property muda, coloca o cursor no final do texto
        private static void OnSetSelectionStartChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox && (bool)e.NewValue)
            {
                // Quando o TextBox é carregado, posiciona o cursor no final do texto
                textBox.Loaded += (sender, args) =>
                {
                    textBox.SelectionStart = textBox.Text.Length;
                };
            }
        }
    }
}