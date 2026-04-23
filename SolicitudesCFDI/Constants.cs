using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolicitudesCFDI
{
    public class Constants
    {

        public const string DATE_FORMAT = "yyyy-MM-ddTHH:mm:ss.fffZ";

        public static List<Empresa> Empresas = new List<Empresa>
        {
            new Empresa
            {
                IdEmpresa = 5,
                Thumbprint = "31f3431dd474d1ffb79e28a21d9e4ba773b699d2",
                RFCReceptor = "MUI1108318L3",
                RFCSolicitante = "MUI1108318L3",
                RFCEmisor = new string[]{ "" }
            },

            new Empresa
            {
                IdEmpresa = 1,
                Thumbprint = "dacbb53f1836b5c46e342168cb164bfc3df8c720",
                RFCReceptor = "MCO7712145I5",
                RFCSolicitante = "MCO7712145I5",
                RFCEmisor = new string[]{ "" }
            }
        };
    }
 }

