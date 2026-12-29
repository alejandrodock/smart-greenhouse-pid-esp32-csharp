
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace CONTROLADOR
{
    public class Conexion
    {
        // Example SQL Auth: Data Source=.;Initial Catalog=GreenhouseDB;User ID=YOUR_USER;Password=YOUR_PASSWORD;
        string cadena = "Data Source=.\\SQLEXPRESS;Initial Catalog=Invernadero3;Integrated Security=True";

        public SqlConnection conexionDB = new SqlConnection();
        public Conexion()
        {
            conexionDB.ConnectionString = cadena;
        }
        public string abrirDB()
        {
            string valor = "";
            try
            {
                conexionDB.Open();
            }
            catch (Exception e)
            {
                valor = e.Message;
            }
            return valor;
        }
        public void cerrarDB()
        {
            conexionDB.Close();
        }
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}


