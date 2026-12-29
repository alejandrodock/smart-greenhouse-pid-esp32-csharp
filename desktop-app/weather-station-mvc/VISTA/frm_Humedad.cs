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
        private readonly Queue<Func<Task>> _comandos = new Queue<Func<Task>>();

        public frm_Humedad()
        {
            InitializeComponent();
            _modelo = new MHumedad();
            IniciarActualizacionHumedad();

            // Establecer el estado inicial del Toggle Switch a "Apagado"
            bunifuToggleSwitchVent1.Checked = false;
            bunifuToggleSwitchVent2.Checked = false;

            // Enviar el estado inicial a Firebase
            EnviarEstadoVentilacionInicial();
        }

        private async void EnviarEstadoVentilacionInicial()
        {
            bool estadoInicial1 = bunifuToggleSwitchVent1.Checked;
            bool estadoInicial2 = bunifuToggleSwitchVent2.Checked;

            await _modelo.EnviarEstadoVentilacion(estadoInicial1);
            await _modelo.EnviarEstadoVentilacionSalida(estadoInicial2);
        }

        private async void IniciarActualizacionHumedad()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var datos = await _modelo.ObtenerDatos();
                    ActualizarSensores(datos.Presion, datos.CalidadAire);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener la humedad o calidad del aire: {ex.Message}");
                }

                await Task.Delay(100, cancellationToken); // Ajustado a 100 ms
            }
        }

        private void ActualizarSensores(float presion, float calidadAire)
        {
            bunifuCircleProgressH.ValueByTransition = (int)presion;
            labelH.Text = $"{presion:0.00}";
            chart2.Series[0].Points.AddXY(DateTime.Now.ToLongTimeString(), presion);
            chart2.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[0].AxisX.Interval = 1; // Ajustado a 1 segundo
            chart2.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            if (chart2.Series[0].Points.Count > 100)
            {
                chart2.Series[0].Points.RemoveAt(0);
            }

            // Actualizar calidad del aire
            bunifuCircleProgressAire.ValueByTransition = (int)calidadAire;
            labelAire.Text = $"{calidadAire:0.00}";
            chart2.Series[1].Points.AddXY(DateTime.Now.ToLongTimeString(), calidadAire);
            chart2.ChartAreas[1].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[1].AxisX.Interval = 1; // Ajustado a 1 segundo
            chart2.ChartAreas[1].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            if (chart2.Series[1].Points.Count > 100)
            {
                chart2.Series[1].Points.RemoveAt(0);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _cancellationTokenSource.Cancel();
        }

        private async void bunifuToggleSwitchVent1_CheckedChangedAsync(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchVent1.Checked;

                var comandoEnviarEstado = new EnviarEstadoVentilacionCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoVentilacion(esEncendido);

                await EjecutarComandosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de ventilación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoVentilacion(bool esEncendido)
        {
            string textoEstado = esEncendido ? "ACTUADOR ENCENDIDO" : "ACTUAODR APAGADO";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstVent1.Text = textoEstado;
            bunifuLabelEstVent1.ForeColor = colorEstado;
        }

        private async void bunifuToggleSwitchVent2_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuToggleSwitch.CheckedChangedEventArgs e)
        {
            try
            {
                bool esEncendido = bunifuToggleSwitchVent2.Checked;

                var comandoEnviarEstado = new EnviarEstadoVentilacionSalidaCommand(esEncendido, _modelo);
                _comandos.Enqueue(comandoEnviarEstado.EjecutarAsync);

                ActualizarEstadoVentilacionSalida(esEncendido);

                await EjecutarComandosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar el estado de ventilación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoVentilacionSalida(bool esEncendido)
        {
            string textoEstado = esEncendido ? "ACTUADOR ENCENDIDO" : "ACTUADOR APAGADO";
            Color colorEstado = esEncendido ? Color.Green : Color.Red;

            bunifuLabelEstVent2.Text = textoEstado;
            bunifuLabelEstVent2.ForeColor = colorEstado;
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

        private void frm_Humedad_Load(object sender, EventArgs e)
        {

        }

        private void labelAire_Click(object sender, EventArgs e)
        {

        }
    }
}

