using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;

namespace MonitoreoFacturas
{
    public static class Log
    {
        public static void WriteLog(string log, System.Diagnostics.EventLogEntryType type = System.Diagnostics.EventLogEntryType.Information)
        {
            try
            {
                log = DateTime.Now.ToString("hh:mm:ss = ") + log;

                string fileWriteLog = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "logs/Log_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt");

                using (StreamWriter sw = File.AppendText(fileWriteLog))
                {
                    sw.WriteLine(log);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLog(ex.Message);
            }
        }
    }
}
