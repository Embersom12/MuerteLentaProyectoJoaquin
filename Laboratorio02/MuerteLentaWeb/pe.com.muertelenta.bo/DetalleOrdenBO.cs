using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class DetalleOrdenBO
    {
        public int coddetord { get; set; }
        public int codord { get; set; }
        public int codplat { get; set; }
        public int cantidad { get; set; }
        public decimal precio { get; set; }
        public OrdenBO orden { get; set; }
        public PlatoBO plato { get; set; }
    }
}
