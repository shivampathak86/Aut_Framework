using ARIDotNetCoreAutomationFrameWork.Base;
using Microsoft.Data.SqlClient;

namespace ARIDotNetCoreAutomationFrameWork.Config
{
    /// <summary>
    /// Contains global variables for test execution
    /// </summary>
    public class Settings
    {

        public static int Timeout { get; set; }

        public static string RemoteUrl { get; set; }

        public static string RemoteDir { get; set; }

        public static string TestType { get; set; }

        public static string AUT { get; set; }

        public static string BuildName { get; set; }

        public static BrowserType BrowserType { get; set; }

        public static string BrowserVersion { get; set; }

        public static SqlConnection ApplicationCon { get; set; }

        public static string AppConnectionString { get; set; }

        public static string ExecutionType { get; set; }

        public static string CloudOption { get; set; }

        public static string Environment { get; set; }

        public static string LogPath { get; set; }

        public static bool IsLog { get; set; }

        public static bool IsIncognito { get; set; }

        private static bool _fileCreated = false;
        public static bool FileCreated
        {
            get
            {
                return _fileCreated;
            }
            set
            {
                _fileCreated = value;
            }
        }

        public static bool IsCustomCapabilities { get; set; }
    }
}
