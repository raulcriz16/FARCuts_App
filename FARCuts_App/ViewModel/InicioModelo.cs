
using System.Collections.ObjectModel;
using FARCuts_App.Models;
using FARCuts_App.Services;

namespace FARCuts_App.ViewModels
{
    public class InicioModelo : ModeloBase
    {
        private readonly DatosBarber datos;

        public ObservableCollection<Servicio> Servicios { get; set; }

        public string Promo { get; set; }

        public InicioModelo(DatosBarber datos)
        {
            this.datos = datos;

            Servicios = datos.Servicios;

            Promo = "¡Bienvenido a FAR Cuts!";
        }
    }
}
