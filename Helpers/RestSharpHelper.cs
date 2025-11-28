using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    /// <summary>
    /// RestSharp extension
    /// </summary>
    public static class RestSharpHelper
    {
        /// <summary>
        /// Deserialize RestResponse JSON object to a Key Value Dictionary object
        /// </summary>
        /// <param name="restResponse">RestResponse JSON object</param>
        /// <returns>Dictionary<string, string> object</returns>
        public static Dictionary<string, string> DeserializeResponse(this RestResponse restResponse)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(restResponse.Content);
        }

        /// <summary>
        /// Retrieve value of a JSON object key
        /// </summary>
        /// <param name="responseObject">JSON object key</param>
        /// <returns></returns>
        public static string GetResponseObject(this RestResponse response, string responseObject)
        {
            JObject obs = JObject.Parse(response.Content);
            return obs[responseObject]?.ToString();
        }

        /// <summary>
        /// Execute request asynchronously
        /// </summary>
        /// <typeparam name="T">T is a class and has default constructor</typeparam>
        /// <param name="request">Rest request</param>
        /// <exception cref="ApplicationException">Thrown when Rest response has error</exception>
        /// <returns>Task<RestResponse<T>> object</returns>
        public static async Task<RestResponse<T>> ExecuteAsyncRequest<T>(this RestClient client, RestRequest request) where T : class, new()
        {
            var response = await client.ExecuteAsync<T>(request);
            if (response.ErrorException != null)
            {
                const string message = "Error retrieving response.";
                throw new ApplicationException(message, response.ErrorException);
            }

            return response;
        }
    }
}

