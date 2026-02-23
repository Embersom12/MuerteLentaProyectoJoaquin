using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class EmpleadoBO
    {
        public int codemp { get; set; }
        public string nomemp { get; set; }
        public string apepemp { get; set; }
        public string apememp { get; set; }
        public string numdoc { get; set; }
        public DateTime fecemp { get; set; }
        public string diremp { get; set; }
        public string telemp { get; set; }
        public string celemp { get; set; }
        public string coremp { get; set; }
        public string usuemp { get; set; }
        public string claemp { get; set; }
        public decimal sueemp { get; set; }
        public int numhor { get; set; }
        public bool estemp { get; set; }
        public int coddis { get; set; }
        public int codrol { get; set; }
        public int codsex { get; set; }
        public int codtipd { get; set; }
        public DistritoBO distrito { get; set; }
        public SexoBO sexo { get; set; }
        public TipoDocumentoBO tipoDocumento { get; set; }
        public RolBO rol { get; set; }

    }
}
