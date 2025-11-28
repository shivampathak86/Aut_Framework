using ARIDotNetCoreAutomationFrameWork.Config;
using System;
using System.IO;

namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    /// <summary>
    /// Perform log operations
    /// </summary>
    public class LogHelpers
    {
        //Global Declaration
        private static string _logFileName = string.Format("{0:yyyymmddhhmmss}", DateTime.Now);
        private static StreamWriter _streamw = null;

        /// <summary>
        /// Create a .log file which to store the log information
        /// </summary>
        public static void CreateLogFile()
        {
            string dir = Settings.LogPath;
            if (Settings.FileCreated == false)
                if (Directory.Exists(dir))
                {
                    Settings.FileCreated = true;
                    _streamw = File.AppendText(dir + _logFileName + ".log");
                }
                else
                {
                    Settings.FileCreated = true;
                    Directory.CreateDirectory(dir);
                    _streamw = File.AppendText(dir + _logFileName + ".log");
                }
        }



        /// <summary>
        /// Write to the .log file
        /// </summary>
        /// <param name="logMessage">Log information</param>
        public static void Write(string logMessage)
        {
            _streamw.Write("{0}", TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "Pacific Standard Time").ToString("yyyy-MM-dd hh.mm.ss.ffffff tt"));
            _streamw.WriteLine("    {0}", logMessage);
            _streamw.Flush();
        }


    }
}
