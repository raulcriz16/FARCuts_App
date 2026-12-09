
using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class Pagos : ContentPage
    {
        public Pagos(PagosModelo modelo)
        {
            InitializeComponent();

            BindingContext = modelo;
        }
    }
}
