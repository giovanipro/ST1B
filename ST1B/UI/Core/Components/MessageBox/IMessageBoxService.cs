using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST1B.UI.Core.Components.MessageBox
{
    public interface IMessageBoxService
    {
        MessageBoxResultEx Show(
            string message,
            string title = "Informação",
            MessageBoxType type = MessageBoxType.Info,
            MessageBoxButtons buttons = MessageBoxButtons.Ok);

        void Info(string message);
        void Warning(string message);
        void Error(string message, bool shake = false);
        MessageBoxResultEx Confirm(string message);
        MessageBoxResultEx ConfirmDelete(string message);
        MessageBoxResultEx AskYesNo(string message);
        MessageBoxResultEx AskYesNoCancel(string message);
    }
}