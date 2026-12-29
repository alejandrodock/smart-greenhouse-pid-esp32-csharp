using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELO
{
    public class MHumedad
    {
        private IFirebaseClient _client;
     

        public MHumedad()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = Environment.GetEnvironmentVariable("FIREBASE_AUTH_SECRET") ?? "YOUR_FIREBASE_AUTH_SECRET",
                BasePath = Environment.GetEnvironmentVariable("FIREBASE_BASE_PATH") ?? "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
            };

            _client = new FireSharp.FirebaseClient(config);
        }



        public async Task<float> ObtenerHumedad()
        {
            try
            {
                FirebaseResponse response = await _client.GetAsync("sensor_dht11/humedad");
                return response.ResultAs<float>();
            }
            catch (Exception ex)
            {
                // Mostrar un mensaje de error
                throw new Exception($"RED INESTABLE");
            }
        }

        public async Task<float> ObtenerCalidadAire()
        {
            try
            {
                FirebaseResponse response = await _client.GetAsync("sensor_dht11/temperatura");
                return response.ResultAs<float>();
            }
            catch (Exception ex)
            {
                // Mostrar un mensaje de error
                throw new Exception($"RED INESTABLE");
            }
        }

        public async Task EnviarEstadoVentilacion(bool esEncendido)
        {
            // Aquí puedes agregar lógica adicional si es necesario

            // Guardar el estado en una rama de Firebase
            string rama = "vententrada";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }

        public async Task EnviarEstadoVentilacionSalida(bool esEncendido)
        {
            // Aquí puedes agregar lógica adicional si es necesario

            // Guardar el estado en una rama de Firebase
            string rama = "ventsalida";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }




    }
}

public class ActualizarEstadoVentilacionCommand
{
    private readonly bool _esEncendido;
    private readonly Action<bool> _actualizarEstado;

    public ActualizarEstadoVentilacionCommand(bool esEncendido, Action<bool> actualizarEstado)
    {
        _esEncendido = esEncendido;
        _actualizarEstado = actualizarEstado;
    }

    public void Ejecutar()
    {
        _actualizarEstado(_esEncendido);
    }
}




public class ActualizarEstadoVentilacionSalidaCommand
{
    private readonly bool _esEncendido;
    private readonly Action<bool> _actualizarEstado;

    public ActualizarEstadoVentilacionSalidaCommand(bool esEncendido, Action<bool> actualizarEstado)
    {
        _esEncendido = esEncendido;
        _actualizarEstado = actualizarEstado;
    }

    public void Ejecutar()
    {
        _actualizarEstado(_esEncendido);
    }
}


