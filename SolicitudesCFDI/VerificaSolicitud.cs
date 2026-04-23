using System;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

namespace SolicitudesCFDI
{
    internal class VerificaSolicitud : SoapRequestBase
    {
        public VerificaSolicitud(string url, string action)
            : base(url, action)
        {
        }

        #region Crea el XML para enviar
        public string Generate(X509Certificate2 certificate, string rfcSolicitante, string idSolicitud)
        {
            string canonicalTimestamp = "<des:VerificaSolicitudDescarga xmlns:des=\"http://DescargaMasivaTerceros.sat.gob.mx\">"
                + "<des:solicitud IdSolicitud=\"" + idSolicitud + "\" RfcSolicitante=\"" + rfcSolicitante + ">"
                + "</des:solicitud>"
                + "</des:VerificaSolicitudDescarga>";

            string digest = CreateDigest(canonicalTimestamp);

            string canonicalSignedInfo = @"<SignedInfo xmlns=""http://www.w3.org/2000/09/xmldsig#"">" +
                                            @"<CanonicalizationMethod Algorithm=""http://www.w3.org/2001/10/xml-exc-c14n#""></CanonicalizationMethod>" +
                                            @"<SignatureMethod Algorithm=""http://www.w3.org/2000/09/xmldsig#rsa-sha1""></SignatureMethod>" +
                                            @"<Reference URI=""#_0"">" +
                                               "<Transforms>" +
                                                  @"<Transform Algorithm=""http://www.w3.org/2001/10/xml-exc-c14n#""></Transform>" +
                                               "</Transforms>" +
                                               @"<DigestMethod Algorithm=""http://www.w3.org/2000/09/xmldsig#sha1""></DigestMethod>" +
                                               "<DigestValue>" + digest + "</DigestValue>" +
                                            "</Reference>" +
                                         "</SignedInfo>";
            string signature = Sign(canonicalSignedInfo, certificate);
            string soap_request = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"" xmlns:des=""http://DescargaMasivaTerceros.sat.gob.mx"" xmlns:xd=""http://www.w3.org/2000/09/xmldsig#"">" +
                        @"<s:Header/>" +
                        @"<s:Body>" +
                            @"<des:VerificaSolicitudDescarga>" +
                                @"<des:solicitud " +
                                @"IdSolicitud=""" + idSolicitud +
                                @""" RfcSolicitante=""" + rfcSolicitante +
                                @""">" +
                                                    @"<Signature xmlns=""http://www.w3.org/2000/09/xmldsig#"">" +
                                                    @"<SignedInfo>" +
                                                    @"<CanonicalizationMethod Algorithm=""http://www.w3.org/2001/10/xml-exc-c14n#""/>" +
                                                    @"<SignatureMethod Algorithm=""http://www.w3.org/2000/09/xmldsig#rsa-sha1""/>" +
                                                    @"<Reference URI=""#_0"">" +
                                                        @"<Transforms>" +
                                                        @"<Transform Algorithm=""http://www.w3.org/2001/10/xml-exc-c14n#""/>" +
                                                        @"</Transforms>" +
                                                        @"<DigestMethod Algorithm=""http://www.w3.org/2000/09/xmldsig#sha1""/>" +
                                                        @"<DigestValue>" + digest + @"</DigestValue>" +
                                                    @"</Reference>" +
                                                    @"</SignedInfo>" +
                                                    @"<SignatureValue>" + signature + "</SignatureValue>" +
                                                    @"<KeyInfo>" +
                                                        @"<X509Data>" +
                                                            @"<X509IssuerSerial>" +
                                                                @"<X509IssuerName>" + certificate.Issuer +
                                                                @"</X509IssuerName>" +
                                                                @"<X509SerialNumber>" + certificate.SerialNumber +
                                                                @"</X509SerialNumber>" +
                                                            @"</X509IssuerSerial>" +
                                                            @"<X509Certificate>" + Convert.ToBase64String(certificate.RawData) + "</X509Certificate>" +
                                                        @"</X509Data>" +
                                                    @"</KeyInfo>" +
                                                    @"</Signature>" +
                                                    @"</des:solicitud>" +
                                                @"</des:VerificaSolicitudDescarga>" +
                                            @"</s:Body>" +
                                            @"</s:Envelope>";
            xml = soap_request;
            return soap_request;
        }
        #endregion
        public override string GetResult(XmlDocument xmlDoc)
        {
            string s = "";


            XmlNode node = xmlDoc.GetElementsByTagName("VerificaSolicitudDescargaResult")[0];

            int estado = node.Attributes["EstadoSolicitud"] != null
                ? Convert.ToInt32(node.Attributes["EstadoSolicitud"].Value)
                : 0;

            int CodEstatus = node.Attributes["CodEstatus"] != null
                ? Convert.ToInt32(node.Attributes["CodEstatus"].Value)
                : 0;

            int CodigoEstadoSolicitud = node.Attributes["CodigoEstadoSolicitud"] != null
                ? Convert.ToInt32(node.Attributes["CodigoEstadoSolicitud"].Value)
                : 0;

            string mensajeEstadoSolicitud = node.Attributes["Mensaje"] != null
                ? node.Attributes["Mensaje"].Value
                : "";

            if (estado == 3)
            {
                s = xmlDoc.GetElementsByTagName("IdsPaquetes")[0].InnerXml;
                Log.WriteLog("Se obtuvo el paquete con idPaquete:{0}" + " " + s);
            }
            else
            {
                Log.WriteLog(String.Format("Se obtuvo el código:{0} con el idPaquete:{1}",estado,s));
                Log.WriteLog(String.Format("Se obtuvo el CodStatus:{0} con el idPaquete:{1}", CodEstatus, s));
                Log.WriteLog(String.Format("Se obtuvo el CodigoEstadoSolicitud:{0} con el idPaquete:{1}", CodigoEstadoSolicitud, s));
                Log.WriteLog(String.Format("Se obtuvo el MensajeEstadoSolicitud:{0} con el idPaquete:{1}", mensajeEstadoSolicitud, s));

                if (estado == 4 || estado == 5 || estado == 6 || estado == 0 )
                {
                    s = "error";
                    Log.WriteLog("Codigo de error:" + " " + estado.ToString());
                    Log.WriteLog("Codigo de CodEstatus:" + " " + CodEstatus.ToString());
                    Log.WriteLog("Codigo de CodigoEstadoSolicitud:" + " " + CodigoEstadoSolicitud.ToString());
                }
            }
            return s;
        }

        public ResultadoVerificacion GetResultObj(XmlDocument xmlDoc)
        {
            ResultadoVerificacion result = new ResultadoVerificacion();

            XmlNode node = xmlDoc.GetElementsByTagName("VerificaSolicitudDescargaResult")[0];

            result.Estado = node.Attributes["EstadoSolicitud"] != null
                ? Convert.ToInt32(node.Attributes["EstadoSolicitud"].Value)
                : 0;

            result.CodEstatus = node.Attributes["CodEstatus"] != null
                ? Convert.ToInt32(node.Attributes["CodEstatus"].Value)
                : 0;

            result.CodigoEstadoSolicitud = node.Attributes["CodigoEstadoSolicitud"] != null
                ? Convert.ToInt32(node.Attributes["CodigoEstadoSolicitud"].Value)
                : 0;

            result.Mensaje = node.Attributes["Mensaje"] != null
                ? node.Attributes["Mensaje"].Value
                : "";

            if (result.Estado == 3 || result.Estado == 5)
            {
                result.IdPaquete = node.Attributes["IdsPaquetes"] != null ? node.Attributes["IdsPaquetes"].Value : "";
                result.EsError = false;
            }
            else
            {
                result.EsError = (result.Estado == 4 || result.Estado == 6 || result.Estado == 0);
                // ⚠️ Estado 5 NO es error (sigue procesando)
            }

            return result;
        }

        public ResultadoVerificacion SendObj(string authorization)
        {
            string raw = base.SendRaw(authorization);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(raw);

            return GetResultObj(xmlDoc);
        }

       
    }
    public class ResultadoVerificacion
    {
        public bool EsError { get; set; }
        public string IdPaquete { get; set; }
        public int Estado { get; set; }
        public int CodEstatus { get; set; }
        public int CodigoEstadoSolicitud { get; set; }
        public string Mensaje { get; set; }
    }
}
