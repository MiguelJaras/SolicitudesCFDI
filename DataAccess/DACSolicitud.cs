using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess
{
    public class DACSolicitud : Base
    {
        #region Save
        public static void Save(Entity_Solicitud entSolicitud)
        {
            try
            {
                SqlParameter[] arrPar = new SqlParameter[10];
                arrPar[0] = new SqlParameter("@intEmpresa", SqlDbType.Int);
                arrPar[0].Value = entSolicitud.IntEmpresa;
                arrPar[1] = new SqlParameter("@strSolicitud", SqlDbType.VarChar);
                arrPar[1].Value = entSolicitud.StrSolicitud;
                arrPar[2] = new SqlParameter("@datFechaAlta", SqlDbType.DateTime);
                arrPar[2].Value = entSolicitud.DatFechaAlta;
                arrPar[3] = new SqlParameter("@strUsuarioAlta", SqlDbType.VarChar);
                arrPar[3].Value = entSolicitud.StrUsuarioAlta;
                arrPar[4] = new SqlParameter("@strMaquinaAlta", SqlDbType.VarChar);
                arrPar[4].Value = entSolicitud.StrMaquinaAlta;
                arrPar[5] = new SqlParameter("@intDescarga", SqlDbType.Int);
                arrPar[5].Value = entSolicitud.IntDescarga;
                arrPar[6] = new SqlParameter("@datFechaDescarga", SqlDbType.DateTime);
                arrPar[6].Value = entSolicitud.DatFechaDescarga;
                arrPar[7] = new SqlParameter("@datFechaInicial", SqlDbType.DateTime);
                arrPar[7].Value = entSolicitud.DatFechaIncial;
                arrPar[8] = new SqlParameter("@datFechaFinal", SqlDbType.DateTime);
                arrPar[8].Value = entSolicitud.DatFechaFinal;
                arrPar[9] = new SqlParameter("@strIdPaquete", SqlDbType.VarChar);
                arrPar[9].Value = entSolicitud.StrIdPaquete;

                string strQuery = "usp_tbCFDI_Solicitud_Save";
                SqlHelper.ExecuteNonQuery(ConnectionString, CommandType.StoredProcedure, strQuery, arrPar);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion Save 
        #region SaveError
        public static void SaveError(Entity_Solicitud entSolicitud)
        {
            try
            {
                SqlParameter[] arrPar = new SqlParameter[11];
                arrPar[0] = new SqlParameter("@intEmpresa", SqlDbType.Int);
                arrPar[0].Value = entSolicitud.IntEmpresa;
                arrPar[1] = new SqlParameter("@strSolicitud", SqlDbType.VarChar);
                arrPar[1].Value = entSolicitud.StrSolicitud;
                arrPar[2] = new SqlParameter("@datFechaAlta", SqlDbType.DateTime);
                arrPar[2].Value = entSolicitud.DatFechaAlta;
                arrPar[3] = new SqlParameter("@strUsuarioAlta", SqlDbType.VarChar);
                arrPar[3].Value = entSolicitud.StrUsuarioAlta;
                arrPar[4] = new SqlParameter("@strMaquinaAlta", SqlDbType.VarChar);
                arrPar[4].Value = entSolicitud.StrMaquinaAlta;
                arrPar[5] = new SqlParameter("@intDescarga", SqlDbType.Int);
                arrPar[5].Value = entSolicitud.IntDescarga;
                arrPar[6] = new SqlParameter("@datFechaDescarga", SqlDbType.DateTime);
                arrPar[6].Value = entSolicitud.DatFechaDescarga;
                arrPar[7] = new SqlParameter("@datFechaInicial", SqlDbType.DateTime);
                arrPar[7].Value = entSolicitud.DatFechaIncial;
                arrPar[8] = new SqlParameter("@datFechaFinal", SqlDbType.DateTime);
                arrPar[8].Value = entSolicitud.DatFechaFinal;
                arrPar[9] = new SqlParameter("@strIdPaquete", SqlDbType.VarChar);
                arrPar[9].Value = entSolicitud.StrIdPaquete;
                arrPar[10] = new SqlParameter("@strError", SqlDbType.VarChar);
                arrPar[10].Value = entSolicitud.StrError;

                string strQuery = "usp_tbCFDI_Solicitud_SaveError";
                SqlHelper.ExecuteNonQuery(ConnectionString, CommandType.StoredProcedure, strQuery, arrPar);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion Save 
    }
}

