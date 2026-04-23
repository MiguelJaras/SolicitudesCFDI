using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolicitudesCFDI
{
    public class Empresa
    {
        public int IdEmpresa { get; set; }
        public string Thumbprint { get; set; }
        public string RFCReceptor { get; set; }
        public string RFCSolicitante { get; set; }
        public string[] RFCEmisor { get; set; }
    }
}
