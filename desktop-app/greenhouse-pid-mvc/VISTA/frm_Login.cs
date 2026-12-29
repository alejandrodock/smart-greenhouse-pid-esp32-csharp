using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

using CONTROLADOR;
using MODELO;

namespace VISTA
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            ConexionBD.AbrirConexion();
            CargarRoles();

        }

        private void CargarRoles()
        {
            List<Rol> roles = CLogin.ObtenerRoles();
            cboRol.DataSource = roles;
            cboRol.DisplayMember = "NombreRol";
            cboRol.ValueMember = "IdRol";
        }

        private void btxtUsuario_TextChanged(object sender, EventArgs e)
        {
            Regex regex = new Regex(@"^\D+$"); // Expresión regular para permitir solo letras
            if (!regex.IsMatch(btxtUsuario.Text))
            {
                MessageBox.Show("El usuario no debe contener números.");
                btxtUsuario.Text = "";
            }

        }

        private void btxtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void bBtnIngreso_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(btxtUsuario.Text) || string.IsNullOrWhiteSpace(btxtPassword.Text))
            {
                MessageBox.Show("Por favor, complete los campos de usuario y contraseña.");
                return;
            }

            MLogin1 login = new MLogin1
            {
                Usuario = btxtUsuario.Text,
                Contraseña = btxtPassword.Text
            };

            CLogin controlador = new CLogin();
            bool credencialesValidas;
            string nombreRol;

            credencialesValidas = controlador.ValidarCredenciales(login, out nombreRol);

            if (credencialesValidas)
            {
                // Credenciales válidas, abrir el formulario correspondiente según el rol
                switch (nombreRol)
                {
                    case "Ingeniero":
                        // Abrir el formulario para ingenieros
                        MessageBox.Show("Bienvenido Ingeniero!!");
                        this.Hide(); // Ocultar el formulario actual
                        Main formularioIngenieros = new Main();
                        formularioIngenieros.ShowDialog(); // Mostrar el formulario para ingenieros
                        this.Show(); // Mostrar el formulario actual nuevamente
                        break;

                    case "Técnico de Mantenimiento":
                        // Abrir el formulario para técnicos de mantenimiento
                        MessageBox.Show("Bienvenido Técnico de Mantenimiento.");
                        this.Hide(); // Ocultar el formulario actual
                        //FormularioTecnicos formularioTecnicos = new FormularioTecnicos();
                        //formularioTecnicos.ShowDialog(); // Mostrar el formulario para técnicos
                        //this.Show(); // Mostrar el formulario actual nuevamente
                        break;

                    case "Supervisor":
                        // Abrir el formulario para supervisores
                        MessageBox.Show("Bienvenido Supervisor!!");
                        this.Hide(); // Ocultar el formulario actual
                        frm_Empleados formularioSup = new frm_Empleados();
                        formularioSup.ShowDialog(); // Mostrar el formulario para ingenieros
                        this.Show(); // Mostrar el formulario actual nuevamente
                        break;

                    default:
                        MessageBox.Show("Rol no válido.");
                        break;
                }
            }
            else
            {
                // Credenciales inválidas, mostrar mensaje de error
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Está seguro que desea salir de la aplicación?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

