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
        private readonly Queue<Func<Task>> _comandos = new Queue<Func<Task>>();

        public frm_Luminosidad()
        {
            InitializeComponent();
            _modelo = new MLuminosidad();
            IniciarActualizacionSensores();

            // Establecer el estado inicial del Toggle Switch a "Apagado"
            bunifuToggleSwitchCompuerta.Checked = false;
            bunifuToggleSwitchValvula.Checked = false;

            // Enviar el estado inicial a Firebase
            EnviarEstadoInicial();
        }

        private async void EnviarEstadoInicial()
        {
            bool estadoInicialCompuerta = bunifuToggleSwitchCompuerta.Checked;
            bool estadoInicialValvula = bunifuToggleSwitchValvula.Checked;

            await _modelo.EnviarEstadoCompuerta(estadoInicialCompuerta);
            await _modelo.EnviarEstadoValvula(estadoInicialValvula);
        }

        private async void IniciarActualizacionSensores()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var datos = await _modelo.ObtenerDatos();
                    ActualizarSensores(datos.Luminosidad, datos.HumedadSuelo);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener la luminosidad o humedad del suelo: {ex.Message}");
                }

                await Task.Delay(100, cancellationToken); // Ajustado a 100 ms
            }
        }

        private void ActualizarSensores(float luminosidad, float humedadSuelo)
        {
            bunifuCircleProgressLuz.ValueByTransition = (int)luminosidad;
            labelLuminosidad.Text = $"{luminosidad:0.00}";
            chart2.Series[0].Points.AddXY(DateTime.Now.ToLongTimeString(), luminosidad);
            chart2.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[0].AxisX.Interval = 1; // Ajustado a 1 segundo
            chart2.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            if (chart2.Series[0].Points.Count > 100)
            {
                chart2.Series[0].Points.RemoveAt(0);
            }

            // Si decides mostrar la humedad del suelo
            /*
            bunifuCircleProgressHumedadSuelo.ValueByTransition = (int)humedadSuelo;
            labelHumedadSuelo.Text = $"{humedadSuelo:0.00}";
            chart2.Series[1].Points.AddXY(DateTime.Now.ToLongTimeString(), humedadSuelo);
            chart2.ChartAreas[1].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[1].AxisX.Interval = 1; // Ajustado a 1 segundo
            chart2.ChartAreas[1].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            if (chart2.Series[1].Points.Count > 100)
            {
                chart2.Series[1].Points.RemoveAt(0);
            }
            */
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _cancellationTokenSource.Cancel();
        }

        private async void bunifuToggleSwitchCompuerta_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchCompuerta.Checked;

                var comandoEnviarEstado = new EnviarEstadoCompuertaCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoCompuerta(esEncendido);

                await EjecutarComandosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de la compuerta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoCompuerta(bool esEncendido)
        {
            string textoEstado = esEncendido ? "MODULO DE CARGA ON" : "MODULO DE CARGA OFF";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstCompuerta.Text = textoEstado;
            bunifuLabelEstCompuerta.ForeColor = colorEstado;
        }

        private async void bunifuToggleSwitchValvula_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchValvula.Checked;

                var comandoEnviarEstado = new EnviarEstadoValvulaCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoValvula(esEncendido);

                await EjecutarComandosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de la válvula: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoValvula(bool esEncendido)
        {
            string textoEstado = esEncendido ? "SEGUIDOR ENCENDIDO" : "SEGUIDOR APAGADO";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstRiego.Text = textoEstado;
            bunifuLabelEstRiego.ForeColor = colorEstado;
        }

        private async Task EjecutarComandosAsync()
        {
            while (_comandos.Count > 0)
            {
                var comando = _comandos.Dequeue();
                await comando();
            }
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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void labelLuminosidad_Click(object sender, EventArgs e)
        {

        }
    }
}

