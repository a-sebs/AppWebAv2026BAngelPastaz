using System;
using System.ServiceModel;

namespace WebAppPoliMusicV4
{
    /// <summary>
    /// Traduce los errores al invocar un servicio web SOAP a un mensaje legible para la pantalla.
    /// </summary>
    public static class ServiceMessage
    {
        public static string From(Exception ex)
        {
            if (ex is EndpointNotFoundException)
            {
                return "No se pudo contactar al servicio web. Verifique que el proyecto WebServicePoliMusicV4 esté en ejecución (http://localhost:50480/).";
            }
            if (ex is FaultException)
            {
                return "El servicio web devolvió un error: " + ex.Message.Split('\n')[0].Trim();
            }
            return "Error al invocar el servicio web: " + ex.Message;
        }
    }
}

