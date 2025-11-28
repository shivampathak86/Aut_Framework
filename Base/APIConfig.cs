using RestSharp;
using System;

namespace ARIDotNetCoreAutomationFrameWork.Base
{
    /// <summary>
    /// Public Properties for API test configuration
    /// </summary>
    public class APIConfig
    {
        public Uri BaseUrl { get; set; }
        public RestResponse Response { get; set; }
        public RestRequest Request { get; set; }
        public RestClient RestClient { get; set; }
        public RestClientOptions RestClientOptions { get; set; }

        public APIConfig()
        {
            RestClientOptions = new RestClientOptions();
            RestClient = new RestClient(RestClientOptions);
        }
    }

}
