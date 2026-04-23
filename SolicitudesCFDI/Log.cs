using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;

namespace SolicitudesCFDI
{
    public static class Log
    {
        public static void WriteLog(string log, System.Diagnostics.EventLogEntryType type = System.Diagnostics.EventLogEntryType.Information)
        {
            try
            {
                string logDirectory = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "logs" );
                if (!Directory.Exists(logDirectory))
                    Directory.CreateDirectory(logDirectory);

                string fileWriteLog = Path.Combine(logDirectory,"Log_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt");

                log = DateTime.Now.ToString("HH:mm:ss") + " = " + log;

                using (StreamWriter sw = File.AppendText(fileWriteLog))
                {
                    sw.WriteLine(log);
                }
            }
            catch (Exception ex)
            {
               // Log.WriteLog(ex.Message);
            }
        }
    }
}
