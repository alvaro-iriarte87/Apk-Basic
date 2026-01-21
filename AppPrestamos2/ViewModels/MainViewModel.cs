using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.ApplicationModel;
using AppPrestamos2.DataAccess;
using AppPrestamos2.DTOs;
using AppPrestamos2.Utilidades;
using System.Collections.ObjectModel;
using AppPrestamos2.Views;
using System.Linq;
using System.Threading.Tasks;
namespace AppPrestamos2.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        private readonly EmpleadoDbcontext _dbContext;

        [ObservableProperty]
        private ObservableCollection<EmpleadoDto> listaEmpleado = new ObservableCollection<EmpleadoDto>();
        private int id;

        public MainViewModel(EmpleadoDbcontext context)
        {
            _dbContext = context;

            MainThread.BeginInvokeOnMainThread(new Action(async () => await Obtener()));

            WeakReferenceMessenger.Default.Register<EmpleadoMensajeria>(this, (r, m) =>
            {
                EmpleadoMensajeRecibido(m.Value);
            });
        }

        public async Task Obtener()
        {
            var lista = await _dbContext.Empleados.ToListAsync();
            if (lista.Any())
            {
                foreach (var item in lista)
                {
                    listaEmpleado.Add(new EmpleadoDto
                    {
                        idEmpleado = item.idEmpleado,
                        NombreCompleto = item.NombreCompleto,
                        Correo = item.Correo,
                        Sueldo = item.Sueldo,
                        FechaContrato = item.FechaContrato,
                    });
                }
            }
        }

        private void EmpleadoMensajeRecibido(EmpleadoMensaje empleadoMensaje)
        {
            var empleadoDto = empleadoMensaje.EmpleadoDto;

            if (empleadoMensaje.EsCrear)
            {
                ListaEmpleado.Add(empleadoDto);
            }
            else
            {
                var encontrado = ListaEmpleado.
                    First(e => e.idEmpleado == empleadoDto.idEmpleado);

                encontrado.NombreCompleto = empleadoDto.NombreCompleto;
                encontrado.Correo = empleadoDto.Correo;
                encontrado.Sueldo = empleadoDto.Sueldo;
                encontrado.FechaContrato = empleadoDto.FechaContrato;
            }
        }

        [RelayCommand]
        private async Task Crear()
        {
            await Shell.Current.GoToAsync($"{nameof(EmpleadoPage)}?id=0");
        }

        [RelayCommand]
        private async Task Editar(EmpleadoDto empleadoDto)
        {
            await Shell.Current.GoToAsync($"{nameof(EmpleadoPage)}?id={empleadoDto.idEmpleado}");
        }

        [RelayCommand]
        private async Task Eliminar(EmpleadoDto empleadoDto)
        {
            bool answer = await Shell.Current.DisplayAlert("mensaje", "desea eliminar Empleado?", "Si", "No");

            if (answer)
            {
                var encontrado = await _dbContext.Empleados.FindAsync(empleadoDto.idEmpleado);

                _dbContext.Empleados.Remove(encontrado);
                await _dbContext.SaveChangesAsync();
                ListaEmpleado.Remove(empleadoDto);
            }
        }
 

    }
}
