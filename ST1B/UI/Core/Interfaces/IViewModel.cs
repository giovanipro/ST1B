using System.ComponentModel;

namespace ST1B.UI.Core.ViewModels
{
    /// <summary>
    /// Contrato de interface para todos os ViewModels na aplicação.
    /// É comum que esta interface herde de INotifyPropertyChanged para permitir
    /// que a UI se inscreva em eventos de mudança de propriedade.
    /// </summary>
    public interface IViewModel : INotifyPropertyChanged
    {
        // Propriedades ou métodos comuns a todos os ViewModels podem ser adicionados aqui.
        // Exemplo: bool IsBusy { get; }
    }
}