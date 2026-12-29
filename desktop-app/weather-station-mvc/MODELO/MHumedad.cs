using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Threading.Tasks;

namespace MODELO
{
    public class MHumedad
    {
        private IFirebaseClient _client;
        private const int MaxReintentos = 3; // Número máximo de reintentos ante un error
        private const int TiempoEspera = 500; // Tiempo de espera en milisegundos entre reintentos

        public MHumedad()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = Environment.GetEnvironmentVariable("FIREBASE_AUTH_SECRET") ?? "YOUR_FIREBASE_AUTH_SECRET",
                BasePath = Environment.GetEnvironmentVariable("FIREBASE_BASE_PATH") ?? "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
            };
            _client = new FireSharp.FirebaseClient(config);
        }

        public async Task<(float Presion, float CalidadAire)> ObtenerDatos()
        {
            int intentos = 0;
            while (intentos < MaxReintentos)
            {
                try
                {
                    var presionTask = _client.GetAsync("sMeteorologicos/BMP280/Presion");
                    var calidadAireTask = _client.GetAsync("sMeteorologicos/MQ135/CO2");

                    await Task.WhenAll(presionTask, calidadAireTask);

                    var presionResponse = presionTask.Result;
                    var calidadAireResponse = calidadAireTask.Result;

                    var presion = presionResponse.ResultAs<float>();
                    var calidadAire = calidadAireResponse.ResultAs<float>();

                    return (presion, calidadAire);
                }
                catch (Exception ex)
                {
                    intentos++;
                    Console.WriteLine($"Error al obtener los datos: {ex.Message}. Reintentando en {TiempoEspera} ms...");
                    await Task.Delay(TiempoEspera);
                }
            }
            throw new Exception("No se pudieron obtener los datos después de varios reintentos.");
        }

        public async Task EnviarEstadoVentilacion(bool esEncendido)
        {
            string rama = "Actuadores/Actuador1";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }

        public async Task EnviarEstadoVentilacionSalida(bool esEncendido)
        {
            string rama = "Actuadores/Actuador2";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }
    }
}


/*
 
 using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Threading.Tasks;

namespace MODELO
{
    public class MHumedad
    {
        private IFirebaseClient _client;
        private const int MaxReintentos = 3;
        private const int TiempoEspera = 500;

        public MHumedad()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = Environment.GetEnvironmentVariable("FIREBASE_AUTH_SECRET") ?? "YOUR_FIREBASE_AUTH_SECRET",
                BasePath = Environment.GetEnvironmentVariable("FIREBASE_BASE_PATH") ?? "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
            };
            _client = new FireSharp.FirebaseClient(config);
        }

        public async Task<(float Humedad, float CalidadAire)> ObtenerDatos()
        {
            int intentos = 0;
            while (intentos < MaxReintentos)
            {
                try
                {
                    FirebaseResponse response = await _client.GetAsync("sensor_dht11");
                    var datos = response.ResultAs<DatosSensor>();
                    return (datos.Humedad, datos.CalidadAire);
                }
                catch (Exception ex)
                {
                    intentos++;
                    Console.WriteLine($"Error al obtener los datos: {ex.Message}. Reintentando en {TiempoEspera} ms...");
                    await Task.Delay(TiempoEspera);
                }
            }
            throw new Exception("No se pudieron obtener los datos después de varios reintentos.");
        }

        public async Task EnviarEstadoVentilacion(bool esEncendido)
        {
            string rama = "vententrada";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }

        public async Task EnviarEstadoVentilacionSalida(bool esEncendido)
        {
            string rama = "ventsalida";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }

        private class DatosSensor
        {
            public float Humedad { get; set; }
            public float CalidadAire { get; set; }
        }
    }
}

     
     
     */

