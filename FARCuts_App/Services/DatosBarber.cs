
using System.Collections.ObjectModel;
using FARCuts_App.Models;

namespace FARCuts_App.Services
{
    public class DatosBarber
    {
        public ObservableCollection<Servicio> Servicios { get; set; }

        public ObservableCollection<Barbero> Barberos { get; set; }

        public ObservableCollection<Cita> Citas { get; set; }

        public ObservableCollection<Pago> Pagos { get; set; }

        public DatosBarber()
        {
            Servicios = new ObservableCollection<Servicio>
            {
                new Servicio
                {
                    Id = 1,
                    Nombre = "Corte clásico",
                    Descripcion = "Corte tradicional de cabello",
                    Precio = 100,
                    Duracion = 30
                },

                new Servicio
                {
                    Id = 2,
                    Nombre = "Corte de barba",
                    Descripcion = "Perfilado y arreglo de barba",
                    Precio = 60,
                    Duracion = 20
                },

                new Servicio
                {
                    Id = 3,
                    Nombre = "Fade",
                    Descripcion = "Corte degradado",
                    Precio = 150,
                    Duracion = 45
                }
            };

            Barberos = new ObservableCollection<Barbero>
            {
                new Barbero
                {
                    Id = 1,
                    Nombre = "Fernando",
                    Especialidad = "Corte clásico"
                },

                new Barbero
                {
                    Id = 2,
                    Nombre = "Raúl",
                    Especialidad = "Fade"
                },

                new Barbero
                {
                    Id = 3,
                    Nombre = "Ángel",
                    Especialidad = "Barba y cortes"
                }
            };

            Citas = new ObservableCollection<Cita>();

            Pagos = new ObservableCollection<Pago>();
        }
    }
}
