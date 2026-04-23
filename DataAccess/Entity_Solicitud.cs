using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [System.Serializable]
    public class Entity_Solicitud
    {
        #region variables privadas

        private int _intEmpresa;
        private string _strSolicitud;
        private DateTime _datFechaAlta;
        private string _strUsuarioAlta;
        private string _strMaquinaAlta;
        private int _intDescarga;
        private DateTime _datFechaDescarga;
        private DateTime _datFechaIncial;
        private DateTime _datFechaFinal;
        private string _strIdPaquete;
        private string _strError;
        #endregion

        #region propiedades públicas

        public int IntEmpresa { get => _intEmpresa; set => _intEmpresa = value; }
        public string StrSolicitud { get => _strSolicitud; set => _strSolicitud = value; }
        public DateTime DatFechaAlta { get => _datFechaAlta; set => _datFechaAlta = value; }
        public string StrUsuarioAlta { get => _strUsuarioAlta; set => _strUsuarioAlta = value; }
        public string StrMaquinaAlta { get => _strMaquinaAlta; set => _strMaquinaAlta = value; }
        public int IntDescarga { get => _intDescarga; set => _intDescarga = value; }
        public DateTime DatFechaDescarga { get => _datFechaDescarga; set => _datFechaDescarga = value; }
        public DateTime DatFechaIncial { get => _datFechaIncial; set => _datFechaIncial = value; }
        public DateTime DatFechaFinal { get => _datFechaFinal; set => _datFechaFinal = value; }
        public string StrIdPaquete { get => _strIdPaquete; set => _strIdPaquete = value; }
        public string StrError { get => _strError; set => _strError = value; }

        #endregion

        public Entity_Solicitud()
        {
            _intEmpresa = 0;
            _strSolicitud = "";
            _datFechaAlta = DateTime.Now;
            _strUsuarioAlta = "";
            _strMaquinaAlta = "";
            _intDescarga = 0;
            _datFechaDescarga = DateTime.Now;
            _datFechaIncial = DateTime.Now;
            _datFechaFinal = DateTime.Now ;
            _strIdPaquete = "";
            _strError = "";
        }
    }
}
