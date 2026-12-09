
using System.Collections.ObjectModel;
using FARCuts_App.Models;
using FARCuts_App.Services;

namespace FARCuts_App.ViewModels
{
    public class AgendarModelo : ModeloBase
    {
        private readonly DatosBarber datos;

        private Servicio? servicioSeleccionado;
        private Barbero? barberoSeleccionado;
        private DateTime fechaSeleccionada = DateTime.Today.AddDays(1);
        private string? horarioSeleccionado;

        public ObservableCollection<Servicio> Servicios { get; set; }

        public ObservableCollection<Barbero> Barberos { get; set; }

        public ObservableCollection<string> Horarios { get; set; }

        public DateTime FechaMinima => DateTime.Today;

        public Servicio? ServicioSeleccionado
        {
            get => servicioSeleccionado;
            set
            {
                if (CambiarPropiedad(
                    ref servicioSeleccionado, value))
                {
                    OnPropertyChanged(nameof(PrecioTexto));
                }
            }
        }

        public Barbero? BarberoSeleccionado
        {
            get => barberoSeleccionado;
            set => CambiarPropiedad(
                ref barberoSeleccionado, value);
        }

        public DateTime FechaSeleccionada
        {
            get => fechaSeleccionada;
            set => CambiarPropiedad(
                ref fechaSeleccionada, value);
        }

        public string? HorarioSeleccionado
        {
            get => horarioSeleccionado;
            set => CambiarPropiedad(
                ref horarioSeleccionado, value);
        }

        public string PrecioTexto =>
            ServicioSeleccionado == null
            ? "$0.00"
            : ServicioSeleccionado.Precio.ToString("C2");

        public Comando AgendarComando { get; }

        public AgendarModelo(DatosBarber datos)
        {
            this.datos = datos;

            Servicios = datos.Servicios;
            Barberos = datos.Barberos;

            Horarios = new ObservableCollection<string>
            {
                "09:00 AM",
                "10:00 AM",
                "11:00 AM",
                "12:00 PM",
                "01:00 PM",
                "02:00 PM",
                "03:00 PM",
                "04:00 PM",
                "05:00 PM",
                "06:00 PM"
            };

            AgendarComando = new Comando(
                AgendarCita);
        }

        private async void AgendarCita()
        {
            if (ServicioSeleccionado == null)
            {
                await Shell.Current.DisplayAlert(
                    "Aviso",
                    "Selecciona un servicio.",
                    "Aceptar");
                return;
            }

            if (BarberoSeleccionado == null)
            {
                await Shell.Current.DisplayAlert(
                    "Aviso",
                    "Selecciona un barbero.",
                    "Aceptar");
                return;
            }

            if (FechaSeleccionada.Date < DateTime.Today)
            {
                await Shell.Current.DisplayAlert(
                    "Aviso",
                    "Selecciona una fecha válida.",
                    "Aceptar");
                return;
            }

            if (string.IsNullOrWhiteSpace(HorarioSeleccionado))
            {
                await Shell.Current.DisplayAlert(
                    "Aviso",
                    "Selecciona un horario.",
                    "Aceptar");
                return;
            }

            if (FechaSeleccionada.Date == DateTime.Today &&
                DateTime.TryParse(HorarioSeleccionado, out DateTime hora) &&
                hora.TimeOfDay <= DateTime.Now.TimeOfDay)
            {
                await Shell.Current.DisplayAlert(
                    "Horario no disponible",
                    "Selecciona un horario posterior a la hora actual.",
                    "Aceptar");
                return;
            }

            bool ocupado = datos.Citas.Any(c =>
                c.Estado == "Confirmada" &&
                c.Barbero == BarberoSeleccionado.Nombre &&
                c.Fecha.Date == FechaSeleccionada.Date &&
                c.Horario == HorarioSeleccionado);

            if (ocupado)
            {
                await Shell.Current.DisplayAlert(
                    "Horario ocupado",
                    "Este barbero ya tiene una cita en ese horario.",
                    "Aceptar");
                return;
            }

            int nuevoId = datos.Citas.Count == 0
                ? 1
                : datos.Citas.Max(c => c.Id) + 1;

            Cita nuevaCita = new Cita
            {
                Id = nuevoId,
                Servicio = ServicioSeleccionado.Nombre,
                Barbero = BarberoSeleccionado.Nombre,
                Fecha = FechaSeleccionada.Date,
                Horario = HorarioSeleccionado,
                Precio = ServicioSeleccionado.Precio,
                Estado = "Confirmada"
            };

            datos.Citas.Add(nuevaCita);

            datos.Pagos.Add(new Pago
            {
                Id = datos.Pagos.Count + 1,
                CitaId = nuevoId,
                Servicio = nuevaCita.Servicio,
                Total = nuevaCita.Precio,
                Metodo = "Por definir",
                Estado = "Pendiente"
            });

            await Shell.Current.DisplayAlert(
                "¡Cita confirmada!",
                $"Servicio: {nuevaCita.Servicio}\n" +
                $"Barbero: {nuevaCita.Barbero}\n" +
                $"Fecha: {nuevaCita.FechaTexto}\n" +
                $"Horario: {nuevaCita.Horario}\n" +
                $"Total: {nuevaCita.PrecioTexto}",
                "Aceptar");

            ServicioSeleccionado = null;
            BarberoSeleccionado = null;
            HorarioSeleccionado = null;
            FechaSeleccionada = DateTime.Today.AddDays(1);
        }
    }
}
