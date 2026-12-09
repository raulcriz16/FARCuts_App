
using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class Registro : ContentPage
    {
        public Registro(RegistroModelo modelo)
        {
            InitializeComponent();

            BindingContext = modelo;
        }
    }
}
