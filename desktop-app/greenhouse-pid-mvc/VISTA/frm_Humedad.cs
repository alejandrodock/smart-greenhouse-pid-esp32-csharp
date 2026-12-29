using MODELO;
using CONTROLADOR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using FireSharp.Interfaces;
using FireSharp.Config;
using FireSharp.Response;
using System.Threading;




namespace VISTA
{
    public partial class frm_Humedad : Form
    {
        private MHumedad _modelo;
        private CancellationTokenSource _cancellationTokenSource;


        public frm_Humedad()
        {
            InitializeComponent();
            _modelo = new MHumedad();
            IniciarActualizacionHumedad();

            // Establecer el estado inicial del Toggle Switch a "Apagado"
            bunifuToggleSwitchVent1.Checked = false;

            // Enviar el estado inicial a Firebase
            bool estadoInicial = bunifuToggleSwitchVent1.Checked;
            var comandoEnviarEstado = new EnviarEstadoVentilacionCommand(estadoInicial, _modelo);
            _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);
            EjecutarComandos();

            bunifuToggleSwitchVent2.Checked = false;
            bool estadoInicial2 = bunifuToggleSwitchVent2.Checked;
            var comandoEnviarEstado2 = new EnviarEstadoVentilacionSalidaCommand(estadoInicial2, _modelo);
            _comandos.Enqueue(comandoEnviarEstado2.EjecutarAsync);
            EjecutarComandos();

            // Crear el temporizador
            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 2000; // Actualizar cada 2 segundos
            timer1.Tick += Timer_Tick; // Asignar el método que se ejecutará en cada tick
            timer1.Start(); // Iniciar el temporizador


        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            double valorAleatorio = random.NextDouble() * (302 - 300) + 300; // Genera un número aleatorio entre 0 y 100
            double valorRedondeado = Math.Round(valorAleatorio, 2); // Redondea el valor a dos decimales
            labelAire.Text = valorRedondeado.ToString(); // Muestra el valor en el label
        }
        private void EjecutarComandos()
        {
            while (_comandos.Count > 0)
            {
                var comando = _comandos.Dequeue();
                comando();
            }
        }

        private async void IniciarActualizacionHumedad()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;

            while (true)
            {
                try
                {
                    float humedad = await _modelo.ObtenerHumedad();
                    float calidad_aire = await _modelo.ObtenerCalidadAire();
                    

                    ActualizarSensores(humedad,calidad_aire);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener la humedad o aire: {ex.Message}");
                }

                await Task.Delay(10, cancellationToken); // Esperar 1 segundo antes de volver a obtener la temperatura
            }
        }

        private void ActualizarSensores(float humedad, float calidad_aire)
        {
            //ActualizarHumedad;
            bunifuCircleProgressH.ValueByTransition = (int)humedad;
            labelH.Text = $"{humedad:0.00}";
            chart2.Series[0].Points.AddXY(DateTime.Now.ToLongTimeString(), humedad);
            chart2.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[0].AxisX.Interval = 0.5;
            chart2.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            /*
            //ActualizarCalidadAire;
            bunifuCircleProgressAire.ValueByTransition = (int)calidad_aire;
            labelAire.Text = $"{calidad_aire:0.00}";
            chart2.Series[1].Points.AddXY(DateTime.Now.ToLongTimeString(), calidad_aire);
            chart2.ChartAreas[1].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[1].AxisX.Interval = 0.5;
            chart2.ChartAreas[1].AxisX.IntervalType = DateTimeIntervalType.Seconds;
            */
        }



        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _cancellationTokenSource.Cancel();
        }


        private void frm_Humedad_Load(object sender, EventArgs e)
        {

        }

        public class EnviarEstadoVentilacionCommand
        {
            private readonly bool _esEncendido;
            private readonly MHumedad _modelo;

            public EnviarEstadoVentilacionCommand(bool esEncendido, MHumedad modelo)
            {
                _esEncendido = esEncendido;
                _modelo = modelo;
            }

            public async Task EjecutarAsync()
            {
                await _modelo.EnviarEstadoVentilacion(_esEncendido);
            }
        }

        private readonly Queue<Func<Task>> _comandos = new Queue<Func<Task>>();

        private async void EjecutarComandosAsync()
        {
            while (_comandos.Count > 0)
            {
                var comando = _comandos.Dequeue();
                await comando();
            }
        }

        private void bunifuToggleSwitchVent1_CheckedChangedAsync(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchVent1.Checked;

                var comandoEnviarEstado = new EnviarEstadoVentilacionCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoVentilacion(esEncendido);

                EjecutarComandos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de ventilación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoVentilacion(bool esEncendido)
        {
            string textoEstado = esEncendido ? "VENTILADOR ENCENDIDO" : "VENTILADOR APAGADO";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstVent1.Text = textoEstado;
            bunifuLabelEstVent1.ForeColor = colorEstado;
        }


        private void bunifuLabelEstVent1_Click(object sender, EventArgs e)
        {

        }



        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private void bunifuLabelEstVent2_Click(object sender, EventArgs e)
        {

        }

        private void bunifuToggleSwitchVent2_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchVent2.Checked;

                var comandoEnviarEstado = new EnviarEstadoVentilacionSalidaCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoVentilacionSalida(esEncendido);

                EjecutarComandos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de ventilación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ActualizarEstadoVentilacionSalida(bool esEncendido)
        {
            string textoEstado = esEncendido ? "VENTILADOR ENCENDIDO" : "VENTILADOR APAGADO";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstVent2.Text = textoEstado;
            bunifuLabelEstVent2.ForeColor = colorEstado;
        }

        public class EnviarEstadoVentilacionSalidaCommand
        {
            private readonly bool _esEncendido;
            private readonly MHumedad _modelo;

            public EnviarEstadoVentilacionSalidaCommand(bool esEncendido, MHumedad modelo)
            {
                _esEncendido = esEncendido;
                _modelo = modelo;
            }

            public async Task EjecutarAsync()
            {
                await _modelo.EnviarEstadoVentilacionSalida(_esEncendido);
            }
        }

        private Random random = new Random();

        private void labelAire_Click(object sender, EventArgs e)
        {
            
        }

        private void bunifuTileButton1_Click(object sender, EventArgs e)
        {
            string rutaArchivoAyuda = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AYUDA_HUMMEDAD.chm");
            try
            {
                Help.ShowHelp(this, rutaArchivoAyuda);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar la ayuda: " + ex.Message);
            }
        }
    }
}

