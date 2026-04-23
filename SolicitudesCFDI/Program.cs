using DataAccess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Mail;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using static SolicitudesCFDI.Solicitud;
using static System.Net.WebRequestMethods;
namespace SolicitudesCFDI
{
    class Program
    {
        static string password = "005marfil";

        static string urlAutentica = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/Autenticacion/Autenticacion.svc";
        static string urlAutenticaAction = "http://DescargaMasivaTerceros.gob.mx/IAutenticacion/Autentica";

        static string urlSolicitud = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/SolicitaDescargaService.svc";
        static string urlSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/ISolicitaDescargaService/SolicitaDescargaRecibidos";
        //static string urlSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/ISolicitaDescargaService/SolicitaDescargaEmitidos";

        static string urlVerificarSolicitud = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/VerificaSolicitudDescargaService.svc";
        static string urlVerificarSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/IVerificaSolicitudDescargaService/VerificaSolicitudDescarga";

        static string FechaInicial = "2025-01-01";
        static string FechaFinal = "2025-06-30";
        static string rfcEmisor;
        static string autorization;
        static List<string> paquetesLista;
        static List<string> paquetesListaError;
        static List<string> errores = new List<string>();
        static X509Certificate2 certifcate;

        static void Main(string[] args)
        {

            DateTime fecha = DateTime.Today.AddDays(-291);

            FechaInicial = fecha.ToString("yyyy-MM-dd");
            FechaFinal = fecha.ToString("yyyy-MM-dd");


            paquetesLista = new List<string>();
            paquetesListaError = new List<string>();

            foreach (var empresa in Constants.Empresas)
            {
                try
                {
                    Log.WriteLog("=================================");
                    Log.WriteLog("Inicio proceso descarga SAT");
                    Log.WriteLog("Proceso iniciado para fecha: " + FechaInicial);
                    Log.WriteLog("Procesando empresa: " + empresa.RFCReceptor);

                    certifcate = GetCertificate(empresa.Thumbprint);

                    //Obtener Token
                    Log.WriteLog("Se obtiene token");
                    string token = ObtenerToken(certifcate);
                    autorization = String.Format("WRAP access_token=\"{0}\"", HttpUtility.UrlDecode(token));
                    Log.WriteLog("Token: " + token.Substring(0, 50));


                    //Generar Solicitud
                    foreach (var item in empresa.RFCEmisor)
                    {
                        rfcEmisor = item;
                        var resultadoSolicitud = GenerarSolicitud(certifcate, autorization, empresa.RFCReceptor, empresa.RFCSolicitante);

                        if (resultadoSolicitud.EsError)
                        {
                            SaveSolicitudError(resultadoSolicitud.Mensaje, empresa.IdEmpresa, resultadoSolicitud.CodEstatus.ToString());

                            errores.Add(resultadoSolicitud.Mensaje);
                            Log.WriteLog(resultadoSolicitud.Mensaje);
                            continue;
                        }

                        string idSolicitud = resultadoSolicitud.IdSolicitud;
                        //string idSolicitud = "5cf9a5da-3b0a-4f80-b6a2-8b90fcac753b";
                        Console.WriteLine("IdSolicitud: " + idSolicitud);
                        Log.WriteLog("Solicitud: " + " " + idSolicitud + " en fechas:  " + FechaInicial + "     ----    " + FechaFinal + " RFCEMISOR: " + rfcEmisor + "  ---  RFCRECEPTOR: " + empresa.RFCReceptor);
                        //Validar Solicitud
                        var resultado = ValidarSolicitud(certifcate, autorization, idSolicitud, empresa.RFCSolicitante);

                        Log.WriteLog("Estado: " + resultado.Estado);
                        Log.WriteLog("Mensaje: " + resultado.Mensaje);

                        if (!resultado.EsError )
                        {
                            SaveSolicitud(idSolicitud, empresa.IdEmpresa);
                        }
                        else
                        {
                            string errorMsg = $@"
                            Empresa: {empresa.RFCReceptor}
                            RFC Emisor: {rfcEmisor}
                            Fechas: {FechaInicial} - {FechaFinal}
                            Estado: {resultado.Estado}
                            Mensaje: {resultado.Mensaje}
                            ";

                            errores.Add(errorMsg);
                            Log.WriteLog(errorMsg);
                        }
                    }

                }

                catch (Exception ex)
                {
                    string h = ex.Message;
                    Log.WriteLog("Error: " + h);
                    Log.WriteLog("Error: " + ex.ToString());
                }
                Log.WriteLog("Fin proceso descarga SAT");
                Log.WriteLog("=================================");

            }

            if (errores.Any())
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Errores en descarga SAT:\n");

                foreach (var e in errores)
                {
                    sb.AppendLine(e);
                    sb.AppendLine("----------------------------------");
                }

                EnviarCorreo("Errores SAT descarga masiva", sb.ToString());
            }

            Environment.Exit(0);

        }

        private static X509Certificate2 ObtenerX509Certificado(byte[] pfx)
        {
            return new X509Certificate2(pfx, password, X509KeyStorageFlags.MachineKeySet |
                            X509KeyStorageFlags.PersistKeySet |
                            X509KeyStorageFlags.Exportable);
        }

        private static ResultadoVerificacion ValidarSolicitud(X509Certificate2 certifcate, string autorization, string idSolicitud, string rfcSolicitante)
        {
            VerificaSolicitud verifica = new VerificaSolicitud(urlVerificarSolicitud, urlVerificarSolicitudAction);
            string xmlVerifica = verifica.Generate(certifcate, rfcSolicitante, idSolicitud);

            return EjecutarConRetry(() => verifica.SendObj(autorization));
        }

        //private static string GenerarSolicitud(X509Certificate2 certifcate, string autorization)
        //{
        //    Solicitud solicitud = new Solicitud(urlSolicitud, urlSolicitudAction);
        //    string xmlSolicitud = solicitud.Generate(certifcate, rfcEmisor, Constants.RFC_RECEPTOR, Constants.RFC_SOLICITANTE, FechaInicial, FechaFinal);
        //    return solicitud.Send(autorization);
        //}
        private static ResultadoSolicitud GenerarSolicitud(X509Certificate2 certifcate, string autorization, string rfcReceptor, string rfcSolicitante)
        {
            Solicitud solicitud = new Solicitud(urlSolicitud, urlSolicitudAction);

            if (urlSolicitudAction.Contains("Recibidos"))
            {
                solicitud.Generate(certifcate, rfcEmisor, rfcReceptor, rfcSolicitante, FechaInicial, FechaFinal);
            }
            else
            {
                solicitud.GenerateEmitidas(certifcate, rfcEmisor, rfcReceptor, rfcSolicitante, FechaInicial, FechaFinal);
            }

            var resultado = solicitud.SendObj(autorization);

            if (resultado.EsError)
            {
                string errorMsg = $@"
                    Error al generar solicitud

                    Empresa: {rfcReceptor}
                    RFC Emisor: {rfcEmisor}
                    Mensaje: {resultado.Mensaje}
                    Código: {resultado.CodEstatus}
                    ";

                Log.WriteLog(errorMsg);
            }

            return resultado;
        }


        private static string ObtenerToken(X509Certificate2 certifcate)
        {
            Autenticacion service = new Autenticacion(urlAutentica, urlAutenticaAction);
            string xml = service.Generate(certifcate);
            return service.Send();
        }

        private static X509Certificate2 GetCertificate(string thumbprint)
        {
            try
            {
                X509Store store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
                store.Open(OpenFlags.ReadOnly);

                var certificates = store.Certificates;
                var certificateEnc = certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);

                if (certificateEnc.Count > 0)
                {
                    X509Certificate2 certificate = certificateEnc[0];
                    return certificate;
                }

                return null;
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                var line = frame.GetFileLineNumber();

                Log.WriteLog(ex.Message, EventLogEntryType.Error);
                Log.WriteLog("SolicitudesCFDI.cs" + " " + line.ToString());

                return null;
            }
        }

        public static string ObtenerArchivos()
        {
            XmlDocument xml = new XmlDocument();
            var path = AppDomain.CurrentDomain.BaseDirectory + "Paquetes\\E48F6FF3-F607-496F-BBB1-89589E064BE2_01\\4a055720-7145-4675-a7af-de0ac5c7929e.xml";

            xml.Load(path);
            string firstName = null;
            XmlNode objNode;

            string tipoComprobante = xml.GetElementsByTagName("cfdi:Comprobante")[0].Attributes["TipoDeComprobante"].Value;

            objNode = xml.DocumentElement["cfdi:Receptor"];

            string t = objNode.Attributes["Rfc"].InnerText;

            return firstName;
        }

        private static void SaveSolicitud(string idsolicitud, int intEmpresa)
        {

            Entity_Solicitud obj;
            obj = new Entity_Solicitud();
            
            obj.IntEmpresa = intEmpresa;
            obj.StrSolicitud = idsolicitud;
            obj.DatFechaAlta = DateTime.Now;
            obj.StrUsuarioAlta = "";
            obj.StrMaquinaAlta = "PC";
            obj.IntDescarga = 0;
            obj.DatFechaIncial = Convert.ToDateTime(FechaInicial);
            obj.DatFechaFinal = Convert.ToDateTime(FechaFinal);
            
            DACSolicitud.Save(obj);
            
        }
        private static void SaveSolicitudError(string idsolicitud, int intEmpresa, string strError)
        {

            Entity_Solicitud obj;
            obj = new Entity_Solicitud();
            
            obj.IntEmpresa = intEmpresa;
            obj.StrSolicitud = idsolicitud;
            obj.DatFechaAlta = DateTime.Now;
            obj.StrUsuarioAlta = "";
            obj.StrMaquinaAlta = "PC";
            obj.IntDescarga = 0;
            obj.DatFechaIncial = Convert.ToDateTime(FechaInicial);
            obj.DatFechaFinal = Convert.ToDateTime(FechaFinal);
            obj.StrError = strError;
            DACSolicitud.SaveError(obj);
            
        }

        static ResultadoVerificacion EjecutarConRetry(Func<ResultadoVerificacion> accion, int maxIntentos = 3)
        {
            int intento = 0;

            while (intento < maxIntentos)
            {
                try
                {
                    var result = accion();

                    if (!result.EsError)
                        return result;

                    // estado 5 = en proceso → retry
                    if (result.Estado == 5)
                    {
                        Thread.Sleep(5000);
                        intento++;
                        continue;
                    }

                    return result;
                }
                catch
                {
                    intento++;
                    Thread.Sleep(3000);
                }
            }

            return new ResultadoVerificacion
            {
                EsError = true,
                Mensaje = "Falló después de varios intentos"
            };
        }



        public static void EnviarCorreo(string asunto, string mensaje)
        {
            Entity_Servidor objS = new Entity_Servidor();
            Servidor s = new Servidor();
            objS = s.Values(1);

            Entity_Servidor objS2 = new Entity_Servidor();
            objS2 = s.Values(2);

            try
            {
                MailMessage mail = new MailMessage();

                MailMessage mm = new MailMessage();

                mm.From = new MailAddress("SEM@marfil.com", "Marfil Sistemas");
                mm.To.Add(new MailAddress("migueljaras@marfil.com", "MiguelJaras"));
                // mm.Bcc.Add(new MailAddress("rubenmora@marfil.com", "rubenmora"));

                string local = AppDomain.CurrentDomain.BaseDirectory + "Temp\\Formato.htm";

                string path = AppDomain.CurrentDomain.BaseDirectory + "Img\\top_empresa.png";

                mm.IsBodyHtml = true;
                mm.Subject = "Error en Solicitud de Descarga Masiva de CFDI's";
                //mm.Attachments.Add(new Attachment(path));
                mm.Body = mensaje;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = objS.StrValor2 == "" ? 0 : Convert.ToInt32(objS.StrValor2);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Host = objS.StrValor;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential(objS2.StrValor, objS2.StrValor2);

                try
                {
                    smtp.Send(mm);
                }
                catch (Exception e)
                {
                    Log.WriteLog("Error enviando correo: " + e.Message);
                    return;
                }

                mm.Attachments.Dispose();
                mm.Dispose();
                mm = null;
                smtp = null;
            }
            catch (Exception ex)
            {
                Log.WriteLog("Error enviando correo: " + ex.Message);
            }
        }

    }
}
