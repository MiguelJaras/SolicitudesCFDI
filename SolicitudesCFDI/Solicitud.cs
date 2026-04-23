using System;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

namespace SolicitudesCFDI
{
    internal class Solicitud : SoapRequestBase
    {
        public Solicitud(string url, string action)
            : base(url, action)
        {
        }

        #region Crea el XML para enviar
        public string Generate(X509Certificate2 certificate, string rfcEmisor, string rfcReceptor, string rfcSolicitante, string fechaInicial = "", string fechaFinal = "", string tipoSolicitud = "CFDI")
        {
            //
            FixFecha(fechaInicial, fechaFinal, out fechaInicial, out fechaFinal);
            string canonicalTimestamp = "<SolicitaDescarga xmlns=\"http://DescargaMasivaTerceros.sat.gob.mx\">"
                + "<solicitud RfcEmisor=\"" + rfcEmisor + "\" RfcReceptor=\"" + rfcReceptor + "\" RfcSolicitante=\"" + rfcSolicitante + "\" FechaInicial=\"" + fechaInicial + "\" FechaFinal=\"" + fechaFinal + "\" TipoComprobante=\"I\"" + "\" TipoSolicitud=\"CFDI\" >"
                + "</solicitud>"
                + "</SolicitaDescarga>";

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
            string soap_request = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""  xmlns:xd=""http://www.w3.org/2000/09/xmldsig#"">" +
                        @"<s:Header/>" +
                        @"<s:Body>" +
                            @"<SolicitaDescargaRecibidos xmlns=""http://DescargaMasivaTerceros.sat.gob.mx"">" +
                                @"<solicitud  RfcSolicitante=""" + rfcSolicitante +
                                @""" RfcReceptor=""" + rfcReceptor +
                                @""" FechaInicial=""" + fechaInicial +
                                @""" FechaFinal =""" + fechaFinal +
                                @""" EstadoComprobante=""Vigente" +                                         //@""" TipoSolicitud=""" + tipoSolicitud +
                                                                                                     //@""" TipoComprobante=""I" +

                               @""" TipoSolicitud=""CFDI" +
                               //@""" TipoComprobante=""I" +
                                //@""" RfcACuentaTerceros="""  +
                                @""">" +
                                                    //@"<RfcReceptores>" +
                                                    //     @"<RfcReceptor>" + rfcReceptor + @"</RfcReceptor>" +
                                                    //@"</RfcReceptores>" +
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
                                                    @"</solicitud>" +
                                                @"</SolicitaDescargaRecibidos>" +
                                            @"</s:Body>" +
                                            @"</s:Envelope>";
            xml = soap_request;
            return soap_request;
        }
        #endregion
        public string GenerateEmitidas(X509Certificate2 certificate, string rfcEmisor, string rfcReceptor, string rfcSolicitante, string fechaInicial = "", string fechaFinal = "", string tipoSolicitud = "CFDI")
        {
            //
            FixFecha(fechaInicial, fechaFinal, out fechaInicial, out fechaFinal);
            string canonicalTimestamp = "<SolicitaDescarga xmlns=\"http://DescargaMasivaTerceros.sat.gob.mx\">"
                + "<solicitud RfcEmisor=\"" + rfcEmisor + "\" RfcReceptor=\"" + rfcReceptor + "\" RfcSolicitante=\"" + rfcSolicitante + "\" FechaInicial=\"" + fechaInicial + "\" FechaFinal=\"" + fechaFinal + "\" TipoComprobante=\"I\"" + "\" TipoSolicitud=\"CFDI\" >"
                + "</solicitud>"
                + "</SolicitaDescarga>";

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
            string soap_request = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/""  xmlns:xd=""http://www.w3.org/2000/09/xmldsig#"">" +
                        @"<s:Header/>" +
                        @"<s:Body>" +
                            @"<SolicitaDescargaEmitidos xmlns=""http://DescargaMasivaTerceros.sat.gob.mx"">" +
                                @"<solicitud  RfcEmisor=""" + rfcEmisor +
                                @""" RfcSolicitante=""" + rfcSolicitante +
                                @""" RfcReceptor=""" + rfcReceptor +
                                @""" FechaInicial=""" + fechaInicial +
                                @""" FechaFinal =""" + fechaFinal +
                               //@""" TipoSolicitud=""" + tipoSolicitud +
                               //@""" TipoComprobante=""I" +

                               @""" TipoSolicitud=""CFDI" +
                                //@""" TipoComprobante=""I" +
                                //@""" RfcACuentaTerceros="""  +
                                @""">" +
                                                    //@"<RfcReceptores>" +
                                                    //     @"<RfcReceptor>" + rfcReceptor + @"</RfcReceptor>" +
                                                    //@"</RfcReceptores>" +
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
                                                    @"</solicitud>" +
                                                @"</SolicitaDescargaEmitidos>" +
                                            @"</s:Body>" +
                                                @"</s:Envelope>";
            xml = soap_request;
            return soap_request;
        }
        
        private void FixFecha(string fechaInicial1, string fechaFinal1, out string fechaInicial, out string fechaFinal)
        {
            fechaInicial = fechaInicial1 + "T00:00:00.000Z";
            fechaFinal = fechaFinal1 + "T23:59:59.000Z";
        }
        public override string GetResult(XmlDocument xmlDoc)
        {
            var s = xmlDoc.GetElementsByTagName("SolicitaDescargaRecibidosResult")[0].Attributes["IdSolicitud"].Value;
            return s;
        }

        public ResultadoSolicitud GetResultObj(XmlDocument xmlDoc)
        {
            ResultadoSolicitud result = new ResultadoSolicitud();

            try
            {
                // 🔴 1. Detectar SOAP Fault
                var fault = xmlDoc.GetElementsByTagName("faultstring");
                if (fault.Count > 0)
                {
                    result.EsError = true;
                    result.Mensaje = fault[0].InnerText;
                    return result;
                }

                // 🔴 2. Obtener nodo correcto
                XmlNode node = xmlDoc.GetElementsByTagName("SolicitaDescargaRecibidosResult")[0];

                if (node == null)
                {
                    result.EsError = true;
                    result.Mensaje = "No se encontró nodo de respuesta";
                    return result;
                }

                // 🔴 3. Leer atributos seguros
                result.IdSolicitud = node.Attributes["IdSolicitud"] != null
                    ? node.Attributes["IdSolicitud"].Value
                    : "";

                result.CodEstatus = node.Attributes["CodEstatus"] != null
                    ? node.Attributes["CodEstatus"].Value
                    : "";

                result.Mensaje = node.Attributes["Mensaje"] != null
                    ? node.Attributes["Mensaje"].Value
                    : "";

                // 🔴 4. Lógica de éxito/error
                if (result.CodEstatus == "5000")
                {
                    result.EsError = false;
                }
                else if (result.CodEstatus == "5002")
                {
                    // No hay CFDIs → no es error técnico
                    result.EsError = false;
                }
                else
                {
                    result.EsError = true;
                }

                return result;
            }
            catch (Exception ex)
            {
                return new ResultadoSolicitud
                {
                    EsError = true,
                    Mensaje = "Error parseando XML: " + ex.Message
                };
            }
        }

        public ResultadoSolicitud SendObj(string authorization)
        {
           string raw = SendRaw(authorization); 

           XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(raw);

            return GetResultObj(xmlDoc);
        }

        public class ResultadoSolicitud
        {
            public bool EsError { get; set; }
            public string IdSolicitud { get; set; }
            public string CodEstatus { get; set; }
            public string Mensaje { get; set; }
        }
    }
}
