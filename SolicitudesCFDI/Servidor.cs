using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataAccess;
using System.Collections.Generic;
using SolicitudesCFDI.Entity;
namespace SolicitudesCFDI
{
    public class Servidor
    {
       

        public Entity_Servidor Values(int intParametro)
        {
            return DACServidor.Values(intParametro);
        }

        public Entity_Servidor Credenciales()
        {
            return DACServidor.Credenciales();
        }
    }
}
