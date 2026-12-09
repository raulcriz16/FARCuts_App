
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FARCuts_App.Models
{
    public class Pago : INotifyPropertyChanged
    {
        public int Id { get; set; }

        public int CitaId { get; set; }

        public string Servicio { get; set; } = "";

        public decimal Total { get; set; }

        private string metodo = "Por definir";

        public string Metodo
        {
            get => metodo;
            set
            {
                metodo = value;
                OnPropertyChanged();
            }
        }

        private string estado = "Pendiente";

        public string Estado
        {
            get => estado;
            set
            {
                estado = value;
                OnPropertyChanged();
            }
        }

        public string TotalTexto =>
            Total.ToString("C2");

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? nombre = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nombre));
        }
    }
}
