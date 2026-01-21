using AppPrestamos2.Views;

namespace AppPrestamos2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(EmpleadoPage), typeof(EmpleadoPage));
        }
    }
}
