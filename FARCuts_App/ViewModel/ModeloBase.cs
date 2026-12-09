
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace FARCuts_App.ViewModels
{
    public class ModeloBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? nombre = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nombre));
        }

        protected bool CambiarPropiedad<T>(
            ref T campo,
            T valor,
            [CallerMemberName] string? nombre = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor))
                return false;

            campo = valor;
            OnPropertyChanged(nombre);

            return true;
        }
    }

    public class Comando : ICommand
    {
        private readonly Action<object?> ejecutar;
        private readonly Func<object?, bool>? puedeEjecutar;

        public Comando(
            Action ejecutar)
        {
            this.ejecutar = _ => ejecutar();
        }

        public Comando(
            Action<object?> ejecutar,
            Func<object?, bool>? puedeEjecutar = null)
        {
            this.ejecutar = ejecutar;
            this.puedeEjecutar = puedeEjecutar;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return puedeEjecutar?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            ejecutar(parameter);
        }

        public void Actualizar()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
