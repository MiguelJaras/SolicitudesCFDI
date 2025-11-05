using DataAccess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using static System.Net.WebRequestMethods;

namespace MonitoreoFacturas
{
    class Program
    {
        static string password = "";

        static string urlAutentica = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/Autenticacion/Autenticacion.svc";
        static string urlAutenticaAction = "http://DescargaMasivaTerceros.gob.mx/IAutenticacion/Autentica";

        static string urlSolicitud = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/SolicitaDescargaService.svc";
        static string urlSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/ISolicitaDescargaService/SolicitaDescargaEmitidos";
        //static string urlSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/ISolicitaDescargaService/SolicitaDescargaPeticion";

        static string urlVerificarSolicitud = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/VerificaSolicitudDescargaService.svc";
        static string urlVerificarSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/IVerificaSolicitudDescargaService/VerificaSolicitudDescarga";

        static string urlDescargarSolicitud = "https://cfdidescargamasiva.clouda.sat.gob.mx/DescargaMasivaService.svc";
        static string urlDescargarSolicitudAction = "http://DescargaMasivaTerceros.sat.gob.mx/IDescargaMasivaTercerosService/Descargar";

        //static string FechaInicial = "2022-03-02 00:01";
        //static string FechaFinal = "2022-04-30  00:02";
        //static string FechaInicial = "2022-03-02";
        //static string FechaFinal = "2022-04-30";
        static string FechaInicial = "2024-01-01";
        static string FechaFinal = "2024-12-31";
        static string rfcEmisor;
        static string autorization;
        static int intEmpresa = 5;
        static List<string> paquetesLista;
        static List<string> paquetesListaError;

        static X509Certificate2 certifcate;

        static void Main(string[] args)
        {
            paquetesLista = new List<string>();

            paquetesListaError = new List<string>();

            //Leer XML's
            //ObtenerArchivos();

            //Obtener Certificados
            Log.WriteLog("Se obtiene el certificado");
            certifcate = GetCertificate(Constants.THUMBPRINT);

            //Obtener Token
            Log.WriteLog("Se obtiene token");
            string token = ObtenerToken(certifcate);
            autorization = String.Format("WRAP access_token=\"{0}\"", HttpUtility.UrlDecode(token));
            Console.WriteLine("Token: " + token);

            try
            {
                //Generar Solicitud
                foreach (var item in Constants.RFC_EMISOR)
                {
                    rfcEmisor = item;
                    string idSolicitud = GenerarSolicitud(certifcate, autorization);
                    //string idSolicitud = "5cf9a5da-3b0a-4f80-b6a2-8b90fcac753b";
                    Console.WriteLine("IdSolicitud: " + idSolicitud);
                    Log.WriteLog("Solicitud: " + " " + idSolicitud +  " en fechas:  " + FechaInicial+ "     ----    "+ FechaFinal + " RFCEMISOR: "+ rfcEmisor + "  ---  RFCRECEPTOR: "+ Constants.RFC_RECEPTOR);
                    //Validar Solicitud
                    string idPaquete = ValidarSolicitud(certifcate, autorization, idSolicitud);
                    Console.WriteLine("IdPaquete: " + idPaquete);

                    if (idPaquete != "error" && idSolicitud != "")
                    {
                        SaveSolicitud(idSolicitud);
                    }
                    else
                    {
                        Log.WriteLog("Error al generar la slicitud:" + " " + idSolicitud + "  en fechas:  " + FechaInicial+ "     ----    "+ FechaFinal);
                    }
                }
            }
            catch (Exception ex)
            {
                string h = ex.Message;
            }
        }

        private static X509Certificate2 ObtenerX509Certificado(byte[] pfx)
        {
            return new X509Certificate2(pfx, password, X509KeyStorageFlags.MachineKeySet |
                            X509KeyStorageFlags.PersistKeySet |
                            X509KeyStorageFlags.Exportable);
        }

        private static string ValidarSolicitud(X509Certificate2 certifcate, string autorization, string idSolicitud)
        {
            VerificaSolicitud verifica = new VerificaSolicitud(urlVerificarSolicitud, urlVerificarSolicitudAction);
            string xmlVerifica = verifica.Generate(certifcate, Constants.RFC_SOLICITANTE, idSolicitud);
            return verifica.Send(autorization);
        }

        //private static string GenerarSolicitud(X509Certificate2 certifcate, string autorization)
        //{
        //    Solicitud solicitud = new Solicitud(urlSolicitud, urlSolicitudAction);
        //    string xmlSolicitud = solicitud.Generate(certifcate, rfcEmisor, Constants.RFC_RECEPTOR, Constants.RFC_SOLICITANTE, FechaInicial, FechaFinal);
        //    return solicitud.Send(autorization);
        //}
        private static string GenerarSolicitud(X509Certificate2 certifcate, string autorization)
        {
            Solicitud solicitud = new Solicitud(urlSolicitud, urlSolicitudAction);
            string tipoCFDI = "Recibidas"; //ojo, especifico que quiero facturas que he recibido 
            string xmlSolicitud = solicitud.Generate(certifcate, rfcEmisor, Constants.RFC_RECEPTOR, Constants.RFC_SOLICITANTE, FechaInicial, FechaFinal, tipoCFDI);
            return solicitud.Send(autorization);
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
                Log.WriteLog("MonitoreoFacturas.cs" + " " + line.ToString());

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

        private static void SaveSolicitud(string idsolicitud)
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
    }
}
