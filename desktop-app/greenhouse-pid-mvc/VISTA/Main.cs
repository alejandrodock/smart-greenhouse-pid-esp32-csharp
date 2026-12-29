using FireSharp.Config;
using FireSharp.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VISTA
{
    public partial class Main : Form
    {
        private IFirebaseClient _client;
        private System.Windows.Forms.Timer timer;
        public Main()
        {
            InitializeComponent();
            
            // Configura el Timer para actualizar la fecha cada segundo
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();


        }
        private void abrir_en_panel(object form_hijo, Panel panel)
        {
            panel.Controls.Clear();

            if (form_hijo is Form)
            {
                Form form = (Form)form_hijo;
                form.TopMost = false;
                form.TopLevel = false;
                form.Dock = DockStyle.Fill;
                //form.BackColor = System.Drawing.Color.DarkCyan;
                panel.Controls.Add(form);
                form.Show();
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            // Actualiza el texto del BunifuLabel con el día de la semana
            bunifuLabelDia.Text = DateTime.Now.ToString("dddd", new CultureInfo("es-ES")).ToUpper();
            // Actualiza el texto del BunifuLabel con la fecha actual
            bunifuLabelFecha.Text = DateTime.Now.ToString("dd'/'MMMM'/'yyyy", new CultureInfo("es-ES")).ToUpper();
            // Actualiza el texto del BunifuLabel con la hora actual
            bunifuLabelHora.Text = DateTime.Now.ToString("T");
        }


        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void bunifuTileButtonTemp_Click(object sender, EventArgs e)
        {
            abrir_en_panel(new frm_Temperatura(), bunifuPanel1);
        }

        private void bunifuTileButtonHumedad_Click(object sender, EventArgs e)
        {
            abrir_en_panel(new frm_Humedad(), bunifuPanel1);
        }

        private void bunifuPanel1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuLabel1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuTileButtonLuminosidad_Click(object sender, EventArgs e)
        {
            abrir_en_panel(new frm_Luminosidad(), bunifuPanel1);
        }

        private void bunifuTileButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica si hay conexión a Internet
                if (System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
                {
                    // Intenta conectarse a Firebase
                    IFirebaseConfig config = new FirebaseConfig
                    {
                        AuthSecret = Environment.GetEnvironmentVariable("FIREBASE_AUTH_SECRET") ?? "YOUR_FIREBASE_AUTH_SECRET",
                        BasePath = Environment.GetEnvironmentVariable("FIREBASE_BASE_PATH") ?? "https://YOUR_PROJECT_ID-default-rtdb.firebaseio.com/"
                    };

                    _client = new FireSharp.FirebaseClient(config);

                    // Si la conexión se establece correctamente, puedes realizar otras operaciones con Firebase aquí

                    MessageBox.Show("Se realizó una Conexión Exitosa.", "Conexión exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Muestra un mensaje de alerta si no hay conexión a Internet
                    MessageBox.Show("No hay conexión a Internet disponible.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Maneja cualquier excepción que pueda ocurrir
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bunifuTileButton1_Click_1(object sender, EventArgs e)
        {
            abrir_en_panel(new frm_DIseñoInventario(), bunifuPanel1);
        }

        private void bunifuTileButton1_Click_2(object sender, EventArgs e)
        {
            string rutaArchivoAyuda = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HelpproySIL500.chm");
            try
            {
                Help.ShowHelp(this, rutaArchivoAyuda);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar la ayuda: " + ex.Message);
            }

        }

        private void bunifuTileButton2_Click(object sender, EventArgs e)
        {
            abrir_en_panel(new frm_Login(), bunifuPanel1);
        }
    }
}

