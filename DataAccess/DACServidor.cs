using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using SolicitudesCFDI.Entity;

namespace SolicitudesCFDI
{
    public class DACServidor 
    {

       

        public static Entity_Servidor Credenciales()
        {
            Entity_Servidor obj = new Entity_Servidor();
            obj.StrSQLIP = "192.168.80.5";
            obj.StrSQLUser = "sa";
            obj.StrSQLPass = "M1rf3l";
            //obj.StrSQLIP = "192.168.100.10";
            //obj.StrSQLUser = "vetec";
            //obj.StrSQLPass = "vetec";
            return obj;
        }

        public static Entity_Servidor CreateObject(IDataReader drd)
        {
            Entity_Servidor obj;
            obj = new Entity_Servidor();

            obj.StrValor = (string)drd["StrValor"];
            obj.StrValor2 = (string)drd["StrValor2"];
            

            return obj;
        }

        public static Entity_Servidor Values(int intParametro)
        {
            DataSet ds = DataAccess.Base.ExecuteQuery("SELECT STRVALOR, STRVALOR2 FROM VetecMarfil.dbo.fn_tbParametros_Values(" + intParametro.ToString() + ")");
            Entity_Servidor obj;
            obj = new Entity_Servidor();


            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        obj.StrValor = ds.Tables[0].Rows[0]["StrValor"].ToString();
                        obj.StrValor2 = ds.Tables[0].Rows[0]["StrValor2"].ToString();
                        return obj;
                    }
                    else
                        return null;
                }
                else
                    return null;
            }
            else
                return null;

        }
    }
}
