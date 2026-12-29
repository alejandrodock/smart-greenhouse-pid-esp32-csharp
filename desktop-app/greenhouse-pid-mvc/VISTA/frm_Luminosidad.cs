using MODELO;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VISTA
{
    public partial class frm_Luminosidad : Form
    {
        private MLuminosidad _modelo;
        private CancellationTokenSource _cancellationTokenSource;
        public frm_Luminosidad()
        {
            InitializeComponent();
            _modelo = new MLuminosidad();
            IniciarActualizacionSensores();

            // Establecer el estado inicial del Toggle Switch a "Apagado"
            bunifuToggleSwitchCompuerta.Checked = false;

            // Enviar el estado inicial a Firebase
            bool estadoInicial = bunifuToggleSwitchCompuerta.Checked;
            var comandoEnviarEstado = new EnviarEstadoCompuertaCommand(estadoInicial, _modelo);
            _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);
            EjecutarComandos();

            bunifuToggleSwitchValvula.Checked = false;
            bool estadoInicial2 = bunifuToggleSwitchValvula.Checked;
            var comandoEnviarEstado2 = new EnviarEstadoValvulaCommand(estadoInicial2, _modelo);
            _comandos.Enqueue(comandoEnviarEstado2.EjecutarAsync);
            EjecutarComandos();

        }

        private void EjecutarComandos()
        {
            while (_comandos.Count > 0)
            {
                var comando = _comandos.Dequeue();
                comando();
            }
        }

        private async void IniciarActualizacionSensores()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;

            while (true)
            {
                try
                {
                    float luminosidad = await _modelo.ObtenerLuminosidad();
                    float humedad_suelo = await _modelo.ObtenerHumedadSuelo();


                    ActualizarSensores(luminosidad);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener la LUMINOSIDAD Y HUMEDAD DE SUELO: {ex.Message}");
                }

                await Task.Delay(10, cancellationToken); // Esperar 1 segundo antes de volver a obtener la temperatura
            }
        }

        private void ActualizarSensores(float luminosidad)
        {
            //ActualizarLuminosidad
            bunifuCircleProgressLuz.ValueByTransition = (int)luminosidad;
            labelLuminosidad.Text = $"{luminosidad:0.00}";
            chart2.Series[0].Points.AddXY(DateTime.Now.ToLongTimeString(), luminosidad);
            chart2.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[0].AxisX.Interval = 0.5;
            chart2.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;


            //ActualizarHumedad de suelo
            /*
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


        public class EnviarEstadoCompuertaCommand
        {
            private readonly bool _esEncendido;
            private readonly MLuminosidad _modelo;

            public EnviarEstadoCompuertaCommand(bool esEncendido, MLuminosidad modelo)
            {
                _esEncendido = esEncendido;
                _modelo = modelo;
            }

            public async Task EjecutarAsync()
            {
                await _modelo.EnviarEstadoCompuerta(_esEncendido);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuToggleSwitchCompuerta_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchCompuerta.Checked;

                var comandoEnviarEstado = new EnviarEstadoCompuertaCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoCompuerta(esEncendido);

                EjecutarComandos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de ventilación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoCompuerta(bool esEncendido)
        {
            string textoEstado = esEncendido ? "COMPUERTA ABIERTA" : "COMPUERTA CERRADA";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstCompuerta.Text = textoEstado;
            bunifuLabelEstCompuerta.ForeColor = colorEstado;
        }

        private void bunifuToggleSwitchValvula_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchValvula.Checked;

                var comandoEnviarEstado = new EnviarEstadoValvulaCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoValvula(esEncendido);

                EjecutarComandos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de Valvula de Riego: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoValvula(bool esEncendido)
        {
            string textoEstado = esEncendido ? "VENTILADOR ENCENDIDO" : "VENTILADOR APAGADO";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstRiego.Text = textoEstado;
            bunifuLabelEstRiego.ForeColor = colorEstado;
        }

        public class EnviarEstadoValvulaCommand
        {
            private readonly bool _esEncendido;
            private readonly MLuminosidad _modelo;

            public EnviarEstadoValvulaCommand(bool esEncendido, MLuminosidad modelo)
            {
                _esEncendido = esEncendido;
                _modelo = modelo;
            }

            public async Task EjecutarAsync()
            {
                await _modelo.EnviarEstadoValvula(_esEncendido);
            }
        }

        private void frm_Luminosidad_Load(object sender, EventArgs e)
        {

        }

        private void bunifuTileButton1_Click(object sender, EventArgs e)
        {
            string rutaArchivoAyuda = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AYUDA_LUMINOSIDAD.chm");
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

