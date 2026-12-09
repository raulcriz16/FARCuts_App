
using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class Inicio : ContentPage
    {
        public Inicio(InicioModelo modelo)
        {
            InitializeComponent();

            BindingContext = modelo;
        }
    }
}
