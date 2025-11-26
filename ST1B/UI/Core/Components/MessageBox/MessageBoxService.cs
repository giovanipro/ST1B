using System.Windows;

namespace ST1B.UI.Core.Components.MessageBox
{
    public class MessageBoxService : IMessageBoxService
    {
        public MessageBoxResultEx Show(string message, string title,
            MessageBoxType type, MessageBoxButtons buttons)
        {
            var box = new MessageBox(message, title, type, buttons);
            box.Owner = System.Windows.Application.Current.MainWindow;
            box.ShowDialog();
            return box.Result;
        }

        public void Info(string message) =>
            Show(message, "Informação", MessageBoxType.Info, MessageBoxButtons.Ok);

        public void Warning(string message) =>
            Show(message, "Aviso", MessageBoxType.Warning, MessageBoxButtons.Ok);

        public void Error(string message, bool shake = false)
        {
            var box = new MessageBox(message, "Erro", MessageBoxType.Error, MessageBoxButtons.Ok);
            if (shake)
                box.Loaded += (s, e) => box.PlayShake();
            box.Owner = System.Windows.Application.Current.MainWindow;
            box.ShowDialog();
        }

        public MessageBoxResultEx Confirm(string message) =>
            Show(message, "Confirmação", MessageBoxType.Warning, MessageBoxButtons.OkCancel);

        public MessageBoxResultEx ConfirmDelete(string message) =>
            Show(message, "Excluir", MessageBoxType.DeleteWarning, MessageBoxButtons.YesNo);

        public MessageBoxResultEx AskYesNo(string message) =>
            Show(message, "Pergunta", MessageBoxType.Info, MessageBoxButtons.YesNo);

        public MessageBoxResultEx AskYesNoCancel(string message) =>
            Show(message, "Pergunta", MessageBoxType.Info, MessageBoxButtons.YesNoCancel);
    }
}