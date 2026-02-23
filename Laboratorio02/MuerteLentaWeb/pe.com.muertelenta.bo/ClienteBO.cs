using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class ClienteBO
    {
        public int codcli { get; set; }
        public string nomcli { get; set; }
        public string apepcli { get; set; }
        public string apemcli { get; set; }
        public string numdoc { get; set; }
        public DateTime feccli { get; set; }
        public string dircli { get; set; }
        public string telcli { get; set; }
        public string celcli { get; set; }
        public string corcli { get; set; }
        public bool estcli { get; set; }
        public int coddis { get; set; }
        public int codsex { get; set; }
        public int codtipd { get; set; }
        public DistritoBO distrito { get; set; }
        public SexoBO sexo { get; set; }
        public TipoDocumentoBO tipoDocumento { get; set; }
    }
}
