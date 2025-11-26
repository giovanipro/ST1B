using System.Windows;

namespace ST1B.UI.Core.Interfaces
{
    public interface IFocusableView
    {
        /// <summary>
        /// Primeiro elemento tabulável na view
        /// </summary>
        UIElement FirstFocusableElement { get; }

        /// <summary>
        /// Último elemento tabulável na view
        /// </summary>
        UIElement LastFocusableElement { get; }
    }
}