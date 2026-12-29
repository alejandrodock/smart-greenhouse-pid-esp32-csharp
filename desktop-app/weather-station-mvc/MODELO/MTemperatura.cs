using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Threading.Tasks;

namespace MODELO
{
    public class MTemperatura
    {
        private IFirebaseClient _client;
        private const int MaxReintentos = 3; // Número máximo de reintentos ante un error
        private const int TiempoEspera = 500; // Tiempo de espera en milisegundos entre reintentos

        public MTemperatura()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = Environment.GetEnvironmentVariable("FIREBASE_AUTH_SECRET") ?? "YOUR_FIREBASE_AUTH_SECRET",
                BasePath = Environment.GetEnvironmentVariable("FIREBASE_BASE_PATH") ?? "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
            };
            _client = new FireSharp.FirebaseClient(config);
        }

        public async Task<(float Temperatura, float Humedad)> ObtenerDatos()
        {
            int intentos = 0;
            while (intentos < MaxReintentos)
            {
                try
                {
                    var temperaturaTask = _client.GetAsync("sMeteorologicos/AHT20/Temp");
                    var humedadTask = _client.GetAsync("sMeteorologicos/AHT20/Hum");
                    //var potenciaTask = _client.GetAsync("sensor_dht11/pactuador");

                    await Task.WhenAll(temperaturaTask, humedadTask);

                    var temperaturaResponse = temperaturaTask.Result;
                    var humedadResponse = humedadTask.Result;
                    //var potenciaResponse = potenciaTask.Result;

                    var temperatura = temperaturaResponse.ResultAs<float>();
                    var humedad = humedadResponse.ResultAs<float>();
                   // var potencia = potenciaResponse.ResultAs<int>();

                    return (temperatura, humedad);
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
        /*
        public async Task EnviarSetpoint(float valor)
        {
            var register = new { Valor = valor };
            await _client.SetAsync("NewSetpoint", register);
        }
        
        public async Task<float> ObtenerSetpoint()
        {
            try
            {
                FirebaseResponse response = await _client.GetAsync("NewSetpoint/Valor");
                return response.ResultAs<float>();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el setpoint", ex);
            }
        }
        */
    }
}

