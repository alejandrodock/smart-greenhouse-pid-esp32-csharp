using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODELO
{
    class MLogin
    {

    }

    public class Rol
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public string Descripcion { get; set; }
    }

    public class MLogin1
    {
        public string Usuario { get; set; }
        public string Contraseña { get; set; }
        public string NombreRol { get; set; }
    }
}

