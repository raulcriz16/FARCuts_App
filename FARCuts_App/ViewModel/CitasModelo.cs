
using System.Collections.ObjectModel;
using System.Linq;
using FARCuts_App.Models;
using FARCuts_App.Services;

namespace FARCuts_App.ViewModels
{
    public class CitasModelo : ModeloBase
    {
        private readonly DatosBarber datos;

        public ObservableCollection<Cita> Citas { get; set; }

        public Comando CancelarComando { get; }

        public CitasModelo(DatosBarber datos)
        {
            this.datos = datos;

            Citas = datos.Citas;

            CancelarComando = new Comando(
                async parametro =>
                {
                    if (parametro is not Cita cita)
                        return;

                    if (cita.Estado != "Confirmada")
                        return;

                    bool respuesta =
                        await Shell.Current.DisplayAlert(
                            "Cancelar cita",
                            "¿Estás seguro de cancelar esta reservación?",
                            "Sí",
                            "No");

                    if (!respuesta)
                        return;

                    // Buscar los pagos pendientes de esta cita.
                    var pagosPendientes = datos.Pagos
                        .Where(p =>
                            p.CitaId == cita.Id &&
                            p.Estado == "Pendiente")
                        .ToList();

                    // Eliminar los pagos pendientes relacionados.
                    foreach (var pago in pagosPendientes)
                    {
                        datos.Pagos.Remove(pago);
                    }

                    // Eliminar la cita de la colección.
                    datos.Citas.Remove(cita);

                    await Shell.Current.DisplayAlert(
                        "Reservación cancelada",
                        "Tu cita se eliminó correctamente.",
                        "Aceptar");
                });
        }
    }
}
