using CommunityToolkit.Mvvm.Messaging.Messages;


namespace AppPrestamos2.Utilidades
{
   public class EmpleadoMensajeria : ValueChangedMessage<EmpleadoMensaje>
    {
        public EmpleadoMensajeria(EmpleadoMensaje value): base(value) { }

    }
}
