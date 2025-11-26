using System;
using System.Threading.Tasks;
using System.Windows.Input;

public class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    // NOVO CAMPO: Para armazenar a função com parâmetro
    private readonly Func<object, Task> _executeWithParameter;
    private readonly Func<object, bool> _canExecuteWithParameter;
    private readonly Func<bool> _canExecute;

    public event EventHandler CanExecuteChanged;

    // CONSTRUTOR 1: Sem parâmetro (já existente)
    public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
        _canExecuteWithParameter = null;
    }

    // NOVO CONSTRUTOR 2: Com parâmetro (Aceita Func<object, Task>)
    public AsyncRelayCommand(Func<object, Task> executeWithParameter, Func<bool> canExecute = null)
    {
        _executeWithParameter = executeWithParameter ?? throw new ArgumentNullException(nameof(executeWithParameter));
        _canExecute = canExecute;
        _canExecuteWithParameter = null;
    }

    public AsyncRelayCommand(Func<Task> execute, Func<object, bool> canExecute)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecuteWithParameter = canExecute;
        _canExecute = null;
    }

    public AsyncRelayCommand(Func<object, Task> executeWithParameter, Func<object, bool> canExecute)
    {
        _executeWithParameter = executeWithParameter ?? throw new ArgumentNullException(nameof(executeWithParameter));
        _canExecuteWithParameter = canExecute;
        _canExecute = null;
    }

    public bool CanExecute(object parameter)
    {
        // Se a versão com parâmetro foi passada, use-a.
        if (_canExecuteWithParameter != null)
        {
            return _canExecuteWithParameter(parameter);
        }

        // Caso contrário, use a versão sem parâmetro (padrão)
        return _canExecute == null || _canExecute();
    }

    public async void Execute(object parameter)
    {
        // ... (o corpo do Execute continua o mesmo)
        if (_execute != null)
        {
            await _execute();
        }
        else if (_executeWithParameter != null)
        {
            await _executeWithParameter(parameter);
        }
    }

    public void RaiseCanExecuteChanged() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class AsyncRelayCommand<T> : ICommand
{
    private readonly Func<T, Task> _execute;

    public event EventHandler CanExecuteChanged;

    public AsyncRelayCommand(Func<T, Task> execute)
    {
        _execute = execute;
    }

    public bool CanExecute(object parameter) => true;

    public async void Execute(object parameter)
    {
        if (parameter is T value)
            await _execute(value);
    }
}
