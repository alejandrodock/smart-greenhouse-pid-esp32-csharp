using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELO
{
    class MEmpleados
    {
    }

    public class MEmpleado
    {
        public int IdEmpleado { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime FechaContratacion { get; set; }
        public string EstadoCivil { get; set; }
        public int NumHijos { get; set; }
        public byte[] Foto { get; set; }
        public string Usuario { get; set; }
        public string Contraseña { get; set; }
        public string Observaciones { get; set; }
        public int IdRol { get; set; }
    }

    public class MRol
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
    }


}

