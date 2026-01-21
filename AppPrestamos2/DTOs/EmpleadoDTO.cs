using CommunityToolkit.Mvvm.ComponentModel;

namespace AppPrestamos2.DTOs
{
   public partial class EmpleadoDto : ObservableObject
    {

        public int idEmpleado { get; set; }

        [ObservableProperty]
        private string nombreCompleto;

        [ObservableProperty]
        private string correo;

        [ObservableProperty]
        private decimal sueldo;

        [ObservableProperty]
        private DateTime fechaContrato;

    }
}
