using ARIDotNetCoreAutomationFrameWork.Base;
using Newtonsoft.Json;
using Microsoft.Data.SqlClient;

namespace ARIDotNetCoreAutomationFrameWork.Config
{
    /// <summary>
    /// Convert appsettings.json configuration file data to Properties
    /// </summary>
    [JsonObject("testSettings")]
    public class TestSettings
    {

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("aut")]
        public string AUT { get; set; }

        [JsonProperty("browser")]
        public BrowserType Browser { get; set; }

        [JsonProperty("browserVersion")]
        public string BrowserVersion { get; set; }

        [JsonProperty("testType")]
        public string TestType { get; set; }

        [JsonProperty("isLog")]
        public bool IsLog { get; set; }

        [JsonProperty("logPath")]
        public string LogPath { get; set; }

        [JsonProperty("autConnectionString")]
        public string AUTConnectionString { get; set; }

        [JsonProperty("remoteUrl")]
        public string RemoteUrl { get; set; }

        [JsonProperty("remoteDir")]
        public string RemoteDir { get; set; }

        [JsonProperty("timeOut")]
        public string TimeOut { get; set; }

        [JsonProperty("executionType")]
        public string ExecutionType { get; set; }

        [JsonProperty("cloudOption")]
        public string CloudOption { get; set; }

        [JsonProperty("sqlConnection")]
        public SqlConnection SqlConnection { get; set; }

        [JsonProperty("environment")]
        public string Environment { get; set; }

        [JsonProperty("isCustomCapabilities")]
        public bool IsCustomCapabilities { get; set; }

        [JsonProperty("isIncognito")]
        public bool IsIncognito { get; set; } = true;
   
        
    }
}
