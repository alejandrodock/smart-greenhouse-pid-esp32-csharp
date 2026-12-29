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
    public partial class frm_Temperatura : Form
    {
        private IFirebaseClient _client;
        private MTemperatura _modelo;
        private CancellationTokenSource _cancellationTokenSource;
        public float setpoint = 0;


        public frm_Temperatura()
        {
            InitializeComponent();
            _modelo = new MTemperatura();
            IniciarActualizacionTemperatura();
            //INICIAR CON SETPOINT IGUAL A CERO


        }

        private async void IniciarActualizacionTemperatura()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;

            while (true)
            {
                try
                {
                    float temperatura = await _modelo.ObtenerTemperatura();
                    
                    int potencia = await _modelo.ObtenerPotencia();
                    ActualizarTemperatura(temperatura,potencia);


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener la temperatura: {ex.Message}");
                }

                await Task.Delay(10, cancellationToken); // Esperar 0.01 segundo antes de volver a obtener la temperatura
            }
        }

        private void ActualizarTemperatura(float temperatura, int potencia)
        {
            bunifuCircleProgressT.ValueByTransition = (int)temperatura;
            labelT.Text = $"{temperatura:0.00}";

            bunifuCircleProgress1.ValueByTransition = (int)potencia;
            label4.Text = $"{potencia:0.0}";
            chart2.Series[0].Points.AddXY(DateTime.Now.ToLongTimeString(), temperatura);
            chart2.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[0].AxisX.Interval = 0.5;
            chart2.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;
            
            chart2.Series[1].Points.AddXY(DateTime.Now.ToLongTimeString(), setpoint);
            chart2.ChartAreas[1].AxisX.LabelStyle.Format = "HH:mm:ss";
            chart2.ChartAreas[1].AxisX.Interval = 0.5;
            chart2.ChartAreas[1].AxisX.IntervalType = DateTimeIntervalType.Seconds;
            
        }


        private void frm_Temperatura_Load(object sender, EventArgs e)
        {

        }

        private void bunifuThinButtonSPLimpiar_Click(object sender, EventArgs e)
        {
            bunifutxtSP.Clear();
        }

        

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _cancellationTokenSource.Cancel();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (float.TryParse(bunifutxtSP.Text, out float valor))
            {
                try
                {
                    await _modelo.EnviarSetpoint(valor);
                    setpoint = valor;
                    MessageBox.Show("Valor guardado correctamente en Firebase.");

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al enviar los datos a Firebase: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un valor numérico válido.");
            }
        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private void bunifuTileButton1_Click(object sender, EventArgs e)
        {
            string rutaArchivoAyuda = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AYUDA_TEMPERATURA.chm");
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

