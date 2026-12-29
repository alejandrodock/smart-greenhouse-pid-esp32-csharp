using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MODELO;

namespace CONTROLADOR
{
    public class CEmpleados
    {
        public bool InsertarEmpleado(MEmpleado empleado)
        {
            bool empleadoInsertado = false;
            

                ConexionBD.AbrirConexion();
                SqlCommand comando = new SqlCommand("insertar_empleado", ConexionBD.ObtenerConexion());
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@Nombres", empleado.Nombres);
                comando.Parameters.AddWithValue("@ap_paterno", empleado.ApellidoPaterno);
                comando.Parameters.AddWithValue("@ap_materno", empleado.ApellidoMaterno);
                comando.Parameters.AddWithValue("@fecha_nacimiento", empleado.FechaNacimiento);
                comando.Parameters.AddWithValue("@Direccion", empleado.Direccion);
                comando.Parameters.AddWithValue("@telefono", empleado.Telefono);
                comando.Parameters.AddWithValue("@email", empleado.Email);
                comando.Parameters.AddWithValue("@fecha_contratacion", empleado.FechaContratacion);
                comando.Parameters.AddWithValue("@estado_civil", empleado.EstadoCivil);
                comando.Parameters.AddWithValue("@num_hijos", empleado.NumHijos);
                comando.Parameters.AddWithValue("@foto", empleado.Foto);
                comando.Parameters.AddWithValue("@Usuario", empleado.Usuario);
                comando.Parameters.AddWithValue("@contraseña", empleado.Contraseña);
                comando.Parameters.AddWithValue("@observaciones", empleado.Observaciones);
                comando.Parameters.AddWithValue("@Id_rol", empleado.IdRol);

                int resultado = comando.ExecuteNonQuery();
            comando.ExecuteNonQuery();
            empleadoInsertado = (resultado > 0);

                ConexionBD.CerrarConexion();

            
                return empleadoInsertado;
            
        }
        public bool Conexxion2(MEmpleado empleado)
        {
            bool empleadoInsertado = true;
            int resultado = 0;
            string connexionString = ("Data Source=.\\SQLEXPRESS;Initial Catalog=Invernadero3;Integrated Security=True");
            try
            {
                using (SqlConnection connection2 = new SqlConnection(connexionString))
                {
                    
                    connection2.Open();
                    SqlCommand comando = new SqlCommand("insertar_empleado", connection2);
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@Nombres", empleado.Nombres);
                    comando.Parameters.AddWithValue("@ap_paterno", empleado.ApellidoPaterno);
                    comando.Parameters.AddWithValue("@ap_materno", empleado.ApellidoMaterno);
                    comando.Parameters.AddWithValue("@fecha_nacimiento", empleado.FechaNacimiento);
                    comando.Parameters.AddWithValue("@Direccion", empleado.Direccion);
                    comando.Parameters.AddWithValue("@telefono", empleado.Telefono);
                    comando.Parameters.AddWithValue("@email", empleado.Email);
                    comando.Parameters.AddWithValue("@fecha_contratacion", empleado.FechaContratacion);
                    comando.Parameters.AddWithValue("@estado_civil", empleado.EstadoCivil);
                    comando.Parameters.AddWithValue("@num_hijos", empleado.NumHijos);
                    comando.Parameters.AddWithValue("@foto", empleado.Foto);
                    comando.Parameters.AddWithValue("@Usuario", empleado.Usuario);
                    comando.Parameters.AddWithValue("@contraseña", empleado.Contraseña);
                    comando.Parameters.AddWithValue("@observaciones", empleado.Observaciones);
                    comando.Parameters.AddWithValue("@Id_rol", empleado.IdRol);

                    resultado = comando.ExecuteNonQuery();

                   
                    comando.ExecuteNonQuery();

                    empleadoInsertado = true;

                    connection2.Close();

              
                }
                return empleadoInsertado;
            }
            catch
            {
                empleadoInsertado = true;
                return empleadoInsertado;
            }
            
        }
        public List<MRol> ObtenerRoles()
        {
            List<MRol> roles = new List<MRol>();

            ConexionBD.AbrirConexion();
            SqlCommand comando = new SqlCommand("SELECT Id_rol, Nombre_rol FROM Roles", ConexionBD.ObtenerConexion());

            SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                MRol rol = new MRol();
                rol.IdRol = Convert.ToInt32(reader["Id_rol"]);
                rol.NombreRol = reader["Nombre_rol"].ToString();

                roles.Add(rol);
            }

            ConexionBD.CerrarConexion();

            return roles;
        }

    

    }
}

