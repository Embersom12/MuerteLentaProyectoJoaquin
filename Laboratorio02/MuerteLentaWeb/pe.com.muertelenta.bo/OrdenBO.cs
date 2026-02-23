using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class OrdenBO
    {
        public int codord { get; set; }
        public DateTime fechaord { get; set; }
        public int codcli { get; set; }
        public int codemp { get; set; }
        public decimal total { get; set; }
        public bool estord { get; set; }
        public ClienteBO cliente { get; set; }
        public EmpleadoBO empleado { get; set; }

    }
}
