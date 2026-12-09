
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FARCuts_App.Models
{
    public class Cita : INotifyPropertyChanged
    {
        public int Id { get; set; }

        public string Servicio { get; set; } = "";

        public string Barbero { get; set; } = "";

        public DateTime Fecha { get; set; }

        public string Horario { get; set; } = "";

        public decimal Precio { get; set; }

        private string estado = "Confirmada";

        public string Estado
        {
            get => estado;
            set
            {
                estado = value;
                OnPropertyChanged();
            }
        }

        public string FechaTexto =>
            Fecha.ToString("dd/MM/yyyy");

        public string PrecioTexto =>
            Precio.ToString("C2");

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
