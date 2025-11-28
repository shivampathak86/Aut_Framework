using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace ARIDotNetCoreAutomationFrameWork.Extensions
{
    /// <summary>
    /// Contains IWebElement extended methods for various actions on page elements
    /// </summary>
    public static class WebElementExtensions
    {
        /// <summary>
        /// Get selected option in a dropdown
        /// </summary>
        /// <returns>Selected text value of dropdown</returns>
        public static string GetSelectedDropDown(this IWebElement element)
        {
            SelectElement ddl = new SelectElement(element);
            return ddl.SelectedOption.GetText();
        }

        /// <summary>
        /// Get selected options in a listbox
        /// </summary>
        /// <returns>IList<IWebElement> containing all the selected options in a listbox</returns>
        public static IList<IWebElement> GetSelectedListOptions(this IWebElement element)
        {
            SelectElement ddl = new SelectElement(element);
            return ddl.AllSelectedOptions;
        }

        /// <summary>
        /// Get text of the element
        /// </summary>
        /// <returns>Text value of the element</returns>
        public static string GetText(this IWebElement element)
        {
            return element.Text;
        }

        /// <summary>
        /// Clear text from element
        /// </summary>
        /// <param name="element">Page element</param>
        public static void ClearText(this IWebElement element)
        {
            element.Clear();
        }

        /// <summary>
        /// Clear element and enter text value
        /// </summary>
        /// <param name="value">Text value</param>
        public static void EnterText(this IWebElement element, string value)
        {
            element.Clear();
            element.SendKeys(value);
        }

        /// <summary>
        /// Select option in a dropdown by text
        /// </summary>
        /// <param name="value">Text option to be selected</param>
        public static void SelectByText(this IWebElement element, string value)
        {
            SelectElement select = new SelectElement(element);
            List<IWebElement> lstOptions = select.Options.ToList();
            select.SelectByIndex(lstOptions.FindIndex(c => c.Text.Trim().Equals(value)));
        }

        /// <summary>
        /// Select option in a dropdown by value property
        /// </summary>
        /// <param name="value">Value property</param>
        public static void SelectByValue(this IWebElement element, string value)
        {
            SelectElement select = new SelectElement(element);
            select.SelectByValue(value);
        }

        /// <summary>
        /// Select option in a dropdown by index. If index is greater than 0 select by given index, else select by random index 
        /// </summary>
        /// <param name="id">Index</param>
        /// <returns>Text value of selected option</returns>
        public static string SelectByIndex(this IWebElement element, int id = 0)
        {
            SelectElement select = new SelectElement(element);
            if (id > 0)
            {
                select.SelectByIndex(id);
            }
            else
            {
                Random rnd = new Random();
                select.SelectByIndex(rnd.Next(1, select.Options.Count - 1));
            }
            return select.SelectedOption.Text;
        }

        /// <summary>
        /// Verify if element is displayed on page
        /// </summary>
        /// <returns>True if element is dispayed else false</returns>
        public static bool IsDisplayed(this IWebElement element)
        {
            if (element != null)
                return element.Displayed;
            else return false;
        }

        /// <summary>
        /// Verify if element is visible on page
        /// </summary>
        /// <exception cref="Exception">Thrown when element is not visible</exception>
        public static void AssertElementPresent(this IWebElement element)
        {
            if (!IsDisplayed(element))
                throw new Exception(string.Format("Element Not Present exception"));
        }

        /// <summary>
        /// Find status code of a Hyperlink
        /// </summary>
        /// <returns>Tuple where T1 is true, T2 is status Code and T3 is string value which contains href value with Status Code</returns>
        private static readonly HttpClient client = new HttpClient();
        public static async Task<Tuple<bool, HttpStatusCode, string>> BrokenLinks(this IWebElement element)
        {
            string url = element.GetAttribute("href");
            HttpResponseMessage response;

            try
            {
                response = await client.GetAsync(url);
                var statusMessage = response.StatusCode;
                var status = $"URL: {url} status is :{response.StatusCode}";
                return new Tuple<bool, HttpStatusCode, string>(true, statusMessage, status);
            }
            catch (HttpRequestException e)
            {
                var status = $"URL: {url} status is :{e.StatusCode}";
                return new Tuple<bool, HttpStatusCode, string>(false, e.StatusCode.GetValueOrDefault(), status);
            }
        }

        /// <summary>
        /// Get character length of value attribute
        /// </summary>
        /// <returns>Length of character in value attribute</returns>
        public static int GetCharacterLength(this IWebElement element)
        {
            return element.GetAttribute("value").ToString().Length;
        }

        /// <summary>
        /// Wait untill element disappears
        /// </summary>
        /// <param name="timeoutInSeconds">Max wait time</param>
        public static void WaitTillElementDisappears(this IWebElement element, int timeoutInSeconds = 120)
        {
            if(element != null)
            {
                DefaultWait<IWebElement> wait = new DefaultWait<IWebElement>(element)
                {
                    Timeout = TimeSpan.FromSeconds(timeoutInSeconds),
                    PollingInterval = TimeSpan.FromMilliseconds(100)
                };
                
                try
                {
                    wait.Until(d => !element.IsDisplayed());
                }
                catch (StaleElementReferenceException) { }
            }
        }

        /// <summary>
        /// Wait until element becomes invisible
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="timeInSeconds">Max wait time in Seconds</param>
        /// <returns>True if element becomes invisible, else false</returns>
        public static bool ElementNotVisible(this IWebElement element, int timeInSeconds = 5)
        {
            try
            {
                WaitTillElementDisappears(element, timeInSeconds);
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Perform click using javascript
        /// </summary>
        /// <param name="driver">IWebDriver instance</param>
        public static void JavaScriptClick(this IWebElement element) {

            IWebDriver driver = ((IWrapsDriver)element).WrappedDriver;

            IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
            executor.ExecuteScript("arguments[0].click();", element);
        }

        /// <summary>
        /// Wait until element text contains a substring
        /// </summary>
        /// <param name="driver">IWebDriver instance</param>
        /// <param name="text">Substring to be checked in Text value</param>
        /// <param name="time">Max wait time in Seconds</param>
        /// <returns>True if Text value contains substring</returns>
        public static bool VerifyElementTextPresent(this IWebElement element, string text, int time = 10)
        {
            IWebDriver driver = ((IWrapsDriver)element).WrappedDriver;

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(time));
            return wait.Until(d => element.Text.Contains(text));
        }

        /// <summary>
        /// Retrieve substring from text value till last occurance of a character, including the character
        /// </summary>
        /// <param name="character">Character value</param>
        /// <returns>Substring from text value, returns null if element is not displayed or exception is caught</returns>
        public static string GetSubstringOfElementText(this IWebElement element, string character)
        {
            try
            {
                if (element.IsDisplayed()) 
                {
                    string input = element.Text.Trim();
                    int index = input.LastIndexOf(character);
                    input = input.Substring(0, index + 1);
                    return input;
                }
                else
                    return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Select dropdown value by Javascript
        /// </summary>
        /// <param name="driver">IWebDriver instance</param>
        /// <param name="value">Dropdown text option</param>
        public static void SelectDrpDownValueByJavascript(this IWebElement element, string value)
        {
            IWebDriver driver = ((IWrapsDriver)element).WrappedDriver;
            var js = (IJavaScriptExecutor)driver;
            element.SendKeys(value);
            js.ExecuteScript("$(arguments[0]).change();", element);
        }
    }
}
