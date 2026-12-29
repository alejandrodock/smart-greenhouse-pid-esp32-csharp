using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Threading.Tasks;

namespace MODELO
{
    public class MLuminosidad
    {
        private IFirebaseClient _client;

        public MLuminosidad()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = Environment.GetEnvironmentVariable("FIREBASE_AUTH_SECRET") ?? "YOUR_FIREBASE_AUTH_SECRET",
                BasePath = Environment.GetEnvironmentVariable("FIREBASE_BASE_PATH") ?? "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
            };

            _client = new FireSharp.FirebaseClient(config);
        }

        public async Task<(float Luminosidad, float HumedadSuelo)> ObtenerDatos()
        {
            int intentos = 0;
            const int MaxReintentos = 3; // Número máximo de reintentos ante un error
            const int TiempoEspera = 500; // Tiempo de espera en milisegundos entre reintentos

            while (intentos < MaxReintentos)
            {
                try
                {
                    var luminosidadTask = _client.GetAsync("sMeteorologicos/Luminosidad");
                    var humedadSueloTask = _client.GetAsync("sMeteorologicos/NivelUV");

                    await Task.WhenAll(luminosidadTask, humedadSueloTask);

                    var luminosidadResponse = luminosidadTask.Result;
                    var humedadSueloResponse = humedadSueloTask.Result;

                    var luminosidad = luminosidadResponse.ResultAs<float>();
                    var humedadSuelo = humedadSueloResponse.ResultAs<float>();

                    return (luminosidad, humedadSuelo);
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

        public async Task EnviarEstadoCompuerta(bool esEncendido)
        {
            string rama = "Actuadores/ModCarga";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }

        public async Task EnviarEstadoValvula(bool esEncendido)
        {
            string rama = "Actuadores/seguidor";
            int valorEstado = esEncendido ? 1 : 0;
            await _client.SetAsync(rama, valorEstado);
        }
    }
}

