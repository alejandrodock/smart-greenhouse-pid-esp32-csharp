using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CONTROLADOR
{
    public class ConexionBD
    {
        private static SqlConnection conexion = null;

        private static void InicializarConexion()
        {
            if (conexion == null)
            {
                conexion = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=Invernadero3;Integrated Security=True");
            }
        }

        public static void AbrirConexion()
        {
            InicializarConexion();

            if (conexion.State == ConnectionState.Closed)
            {
                conexion.Open();
            }
        }
       

        public static void CerrarConexion()
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        public static SqlConnection ObtenerConexion()
        {
            InicializarConexion();
            return conexion;
        }

        public static DataTable ObtenerEmpleados()
        {
            DataTable dtEmpleados = new DataTable();

            using (SqlConnection conexionTemporal = ObtenerConexion())
            {
                AbrirConexion();

               //SqlCommand comando = new SqlCommand("SELECT * FROM Empleados", conexionTemporal);

                SqlCommand comando = new SqlCommand("mostrar_empleados", ConexionBD.ObtenerConexion());
                comando.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                adaptador.Fill(dtEmpleados);
            }

            return dtEmpleados;
        }
        public static DataTable ObtenerEmpleados2()
        {
            DataTable dtEmpleados = new DataTable();
            string connexionString = ("Data Source=.\\SQLEXPRESS;Initial Catalog=Invernadero3;Integrated Security=True");

            using (SqlConnection connection2 = new SqlConnection(connexionString))
            {
                connection2.Open();

                //SqlCommand comando = new SqlCommand("SELECT * FROM Empleados", conexionTemporal);

                SqlCommand comando = new SqlCommand("mostrar_empleados", connection2);
                comando.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                adaptador.Fill(dtEmpleados);
            }

            return dtEmpleados;
        }
    }
}

