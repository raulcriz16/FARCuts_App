
using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class MisCitas : ContentPage
    {
        public MisCitas(CitasModelo modelo)
        {
            InitializeComponent();

            BindingContext = modelo;
        }
    }
}
