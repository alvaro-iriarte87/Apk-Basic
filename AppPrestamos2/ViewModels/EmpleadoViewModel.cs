using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.ApplicationModel;
using AppPrestamos2.DataAccess;
using AppPrestamos2.DTOs;
using AppPrestamos2.Utilidades;
using AppPrestamos2.Modelos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppPrestamos2.ViewModels
{
    public partial class EmpleadoViewModel : ObservableObject, IQueryAttributable
    {
        private readonly EmpleadoDbcontext _dbContext;

        [ObservableProperty]
        private EmpleadoDto empleadoDto = new EmpleadoDto();

        [ObservableProperty]
        private string tituloPagina = string.Empty;

        private int IdEmpleado;

        [ObservableProperty]
        private bool loadingEsVisible;

        public EmpleadoViewModel(EmpleadoDbcontext context)
        {
            _dbContext = context;
            EmpleadoDto.FechaContrato = DateTime.Now;
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            IdEmpleado = int.Parse(query["id"].ToString()!);

            if (IdEmpleado == 0)
            {
                TituloPagina = "Nuevo Empleado";
                return;
            }

            TituloPagina = "Editar Empleado";
            LoadingEsVisible = true;

            var encontrado = await _dbContext.Empleados
                .FirstAsync(e => e.idEmpleado == IdEmpleado);

            EmpleadoDto.idEmpleado = encontrado.idEmpleado;
            EmpleadoDto.NombreCompleto = encontrado.NombreCompleto;
            EmpleadoDto.Correo = encontrado.Correo;
            EmpleadoDto.Sueldo = encontrado.Sueldo;
            EmpleadoDto.FechaContrato = encontrado.FechaContrato;

            LoadingEsVisible = false;
        }

        [RelayCommand]
        private async Task Guardar()
        {
            LoadingEsVisible = true;
            EmpleadoMensaje mensaje;

            if (IdEmpleado == 0)
            {
                var tbEmpleado = new Empleado
                {
                    NombreCompleto = EmpleadoDto.NombreCompleto,
                    Correo = EmpleadoDto.Correo,
                    Sueldo = EmpleadoDto.Sueldo,
                    FechaContrato = EmpleadoDto.FechaContrato
                };

                _dbContext.Empleados.Add(tbEmpleado);
                await _dbContext.SaveChangesAsync();

                EmpleadoDto.idEmpleado = tbEmpleado.idEmpleado;

                mensaje = new EmpleadoMensaje
                {
                    EsCrear = true,
                    EmpleadoDto = EmpleadoDto
                };
            }
            else
            {
                var encontrado = await _dbContext.Empleados.FindAsync(IdEmpleado);

                encontrado.NombreCompleto = EmpleadoDto.NombreCompleto;
                encontrado.Correo = EmpleadoDto.Correo;
                encontrado.Sueldo = EmpleadoDto.Sueldo;
                encontrado.FechaContrato = EmpleadoDto.FechaContrato;

                await _dbContext.SaveChangesAsync();

                mensaje = new EmpleadoMensaje
                {
                    EsCrear = false,
                    EmpleadoDto = EmpleadoDto
                };
            }

            LoadingEsVisible = false;
            WeakReferenceMessenger.Default.Send(new EmpleadoMensajeria(mensaje));
            await Shell.Current.Navigation.PopAsync();
        }
    }
}
