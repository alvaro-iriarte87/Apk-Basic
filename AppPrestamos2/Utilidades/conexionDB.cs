
namespace AppPrestamos2.Utilidades
{
    public static class ConexionDB
    {
        public static string DevolverRuta(string NombreBaseDatos)
        {
            string rutaBaseDatos = string.Empty;
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                rutaBaseDatos = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                rutaBaseDatos = Path.Combine(rutaBaseDatos, NombreBaseDatos);
            }else if(DeviceInfo.Platform == DevicePlatform.iOS)
            {
                rutaBaseDatos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                rutaBaseDatos = Path.Combine(rutaBaseDatos,"..","Library", NombreBaseDatos);
            }

            return rutaBaseDatos;
            }
        }
    }

