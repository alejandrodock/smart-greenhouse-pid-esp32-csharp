using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MODELO;


namespace CONTROLADOR
{

    public class CLogin
    {
        public static List<Rol> ObtenerRoles()
        {
            List<Rol> roles = new List<Rol>();

            ConexionBD.AbrirConexion();
            SqlCommand comando = new SqlCommand("ObtenerRoles", ConexionBD.ObtenerConexion());
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Rol rol = new Rol
                {
                    IdRol = (int)reader["id_rol"],
                    NombreRol = reader["nombre_rol"].ToString(),
                    Descripcion = reader["descripcion"].ToString()
                };

                roles.Add(rol);
            }

            reader.Close();
            ConexionBD.CerrarConexion();

            return roles;
        }


        public bool ValidarCredenciales(MLogin1 login, out string nombreRol)
        {
            bool credencialesValidas = false;
            nombreRol = string.Empty;

            ConexionBD.AbrirConexion();
            SqlCommand comando = new SqlCommand("ValidarCredenciales1", ConexionBD.ObtenerConexion());
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@usuario", login.Usuario);
            comando.Parameters.AddWithValue("@contraseña", login.Contraseña);

            SqlParameter outputParam = new SqlParameter("@credencialesValidas", System.Data.SqlDbType.Bit)
            {
                Direction = System.Data.ParameterDirection.Output
            };
            comando.Parameters.Add(outputParam);

            SqlParameter outputNombreRol = new SqlParameter("@nombre_rol", System.Data.SqlDbType.VarChar, 100)
            {
                Direction = System.Data.ParameterDirection.Output
            };
            comando.Parameters.Add(outputNombreRol);

            comando.ExecuteNonQuery();
            credencialesValidas = (bool)outputParam.Value;
            nombreRol = outputNombreRol.Value.ToString();

            ConexionBD.CerrarConexion();

            return credencialesValidas;
        }

    }
}

