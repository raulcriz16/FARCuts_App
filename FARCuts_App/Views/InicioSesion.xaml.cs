using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class InicioSesion : ContentPage
    {
        public InicioSesion(InicioSesionModelo modelo)
        {
            InitializeComponent();
            BindingContext = modelo;
        }
    }
}