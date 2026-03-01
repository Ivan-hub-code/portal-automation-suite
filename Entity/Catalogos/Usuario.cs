using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Catalogos
{
    public class Usuario
    {
        public int ID_USUARIO { get; set; }
        public string Correo { get; set; }
        public string Pass { get; set; }
        public string Nombre { get; set; }
        public string AMaterno { get; set; }
        public string APaterno { get; set; }
        public string JWT { get; set; }
        public int IdRol { get; set; }
        public string NombreUsuario { get; set; }
        public string asp_SessionID { get; set; }
        public int id_usuario_dash { get; set; }
    }
}
