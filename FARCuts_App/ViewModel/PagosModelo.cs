
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using FARCuts_App.Models;
using FARCuts_App.Services;

namespace FARCuts_App.ViewModels
{
    public class PagosModelo : ModeloBase
    {
        private readonly DatosBarber datos;

        public ObservableCollection<Pago> Pagos { get; set; }

        public string TotalPendiente
        {
            get
            {
                decimal total = Pagos
                    .Where(p => p.Estado == "Pendiente")
                    .Sum(p => p.Total);

                return total.ToString("C2");
            }
        }

        public Comando PagarComando { get; }

        public PagosModelo(DatosBarber datos)
        {
            this.datos = datos;

            Pagos = datos.Pagos;

            // Detectar cuando se agreguen o eliminen pagos.
            Pagos.CollectionChanged += Pagos_CollectionChanged;

            PagarComando = new Comando(
                async parametro =>
                {
                    if (parametro is not Pago pago)
                        return;

                    if (pago.Estado != "Pendiente")
                        return;

                    bool respuesta =
                        await Shell.Current.DisplayAlert(
                            "Confirmar pago",
                            $"¿Deseas confirmar el pago de {pago.Total:C2} por {pago.Servicio}?",
                            "Confirmar",
                            "Cancelar");

                    if (!respuesta)
                        return;

                    pago.Metodo = "Pago simulado";
                    pago.Estado = "Pagado";

                    OnPropertyChanged(nameof(TotalPendiente));

                    await Shell.Current.DisplayAlert(
                        "Pago realizado",
                        "El pago se ha registrado correctamente.\n\n" +
                        $"Servicio: {pago.Servicio}\n" +
                        $"Total: {pago.Total:C2}\n" +
                        $"Estado: {pago.Estado}",
                        "Aceptar");
                });
        }

        private void Pagos_CollectionChanged(
            object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(TotalPendiente));
        }
    }
}
