using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SolicitudesCFDI
{
    public class Entity_Servidor
    {
        private int _intPuerto;
        private string _strHost;
        private string _strValor;
        private string _strValor2;
        private string _strSQLUser;
        private string _strSQLPass;
        private string _strSQLIP;


        #region StrPuerto
        public int intPuerto
        {
            get
            {
                return _intPuerto;
            }
            set
            {
                _intPuerto = value;
            }
        }

        public string strHost
        {
            get
            {
                return _strHost;
            }
            set
            {
                _strHost = value;
            }
        }

        public string StrValor2
        {
            get
            {
                return _strValor2;
            }
            set
            {
                _strValor2 = value;
            }
        }

        public string StrValor
        {
            get
            {
                return _strValor;
            }
            set
            {
                _strValor = value;
            }
        }
        #endregion

        public string StrSQLUser
        {
            get
            {
                return _strSQLUser;
            }
            set
            {
                _strSQLUser = value;
            }
        }

        public string StrSQLPass
        {
            get
            {
                return _strSQLPass;
            }
            set
            {
                _strSQLPass = value;
            }
        }

        public string StrSQLIP
        {
            get
            {
                return _strSQLIP;
            }
            set
            {
                _strSQLIP = value;
            }
        }
    }
}
