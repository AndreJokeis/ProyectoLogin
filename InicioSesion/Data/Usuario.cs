using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InicioSesion.Data
{
    internal class Usuario
    {
        public int id { get; set; }
        public string   usuario         { get; set; }
        public string   nombre          { get; set; }
        public string   apellido        { get; set; }
        public string   telefono        { get; set; }
        public string   correo          { get; set; }
        public string   contrasena      { get; set; }
        public DateTime fechaNacimiento { get; set; }
    }
}
