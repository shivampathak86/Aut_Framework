using ARIDotNetCoreAutomationFrameWork.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using OpenQA.Selenium.Remote;
using System.Threading.Tasks;

namespace ARIDotNetCoreAutomationFrameWork.Extensions
{
    /// <summary>
    /// Extended methods on IWebDriver and RemoteWebDriver object to get page elements
    /// </summary>
    public static class JQueryExtension
    {
        /// <summary>
        /// Return whether jQuery is loaded in the current page
        /// </summary>
        public static bool JQueryLoaded(this IWebDriver driver)
        {
            bool result = false;
            try
            {
                result = (bool)((IJavaScriptExecutor)driver).ExecuteScript("return typeof jQuery == 'function'");
            }
            catch (WebDriverException)
            {
            }
            return result;
        }

        /// <summary>
        /// Loads jQuery from an external URL to the current page
        /// </summary>
        /// <param name="version">Version of jquery to load. By default takes current browser's jquery version. If current browser's jquery version not found, then loads the latest version.</param>
        /// <param name="timeout">Max timeout to load jquery. 30 seconds is default.</param>
        public static void LoadjQuery(this IWebDriver driver, string version = "", TimeSpan? timeout = null)
        {
            if (!driver.JQueryLoaded())
            {
                string jqueryVersion;
                if (version.Trim() == "" || version.Trim() == null)
                    try
                    {
                        jqueryVersion = ((IJavaScriptExecutor)driver).ExecuteScript("return jQuery.fn.jquery").ToString();
                    }
                    catch
                    {
                        jqueryVersion = "latest";
                    }
                else jqueryVersion = version;

                //Get the url to load jQuery from
                string jQueryURL = "";
                if (jqueryVersion == "" || jqueryVersion.ToLower() == "latest")
                    jQueryURL = "https://code.jquery.com/jquery-latest.min.js";
                else
                    jQueryURL = "https://ajax.googleapis.com/ajax/libs/jquery/" + jqueryVersion + "/jquery.min.js";

                //Script to load jQuery from external site
                string versionEnforceScript = version.ToLower() != "any" ?
                                              string.Format("if (typeof jQuery == 'function' && jQuery.fn.jquery != '{0}') jQuery.noConflict(true);", jqueryVersion)
                                              : string.Empty;
                string loadingScript =
                    @"if (typeof jQuery != 'function')
                  {
                      var headID = document.getElementsByTagName('head')[0];
                      var newScript = document.createElement('script');
                      newScript.type = 'text/javascript';
                      newScript.src = '" + jQueryURL + @"';
                      headID.appendChild(newScript);
                  }
                  return (typeof jQuery == 'function');";

                ((IJavaScriptExecutor)driver).ExecuteScript(versionEnforceScript + loadingScript);
                if (!driver.JQueryLoaded())
                {
                    //Wait for the script to load
                    //Verify library loaded
                    if (!timeout.HasValue)
                        timeout = new TimeSpan(0, 0, 30);
                    int timePassed = 0;
                    while (!driver.JQueryLoaded())
                    {
                        Thread.Sleep(500);
                        timePassed += 500;
                        if (timePassed > timeout.Value.TotalMilliseconds)
                            throw new Exception("Could not load jQuery");
                    }
                }
            }

            //string v = ((IJavaScriptExecutor)driver).ExecuteScript("return jQuery.fn.jquery").ToString();
        }

        /// <summary>
        /// Gets element on the page
        /// </summary>
        /// <param name="by">JQuery selector</param>
        /// <param name="timeOut">Max timeout in Seconds to look for an element</param>
        /// <param name="forIsDisplayed">If true, JQuery is loaded first, then element is searhced on the page.</param>
        /// <returns>IWebElement, returns null if element not found within timeout</returns>
        public static IWebElement FindElement(this IWebDriver driver, JQueryHelper.JQueryBy by, int timeOut = 10, bool forIsDisplayed = false)
        {
            IWebElement testElement = null;
            if (!forIsDisplayed)
            {
                testElement = GetWebElement(driver, by, timeOut);
                try
                {
                    if (driver.StalenessOfElement(testElement, 0))
                    {
                        return GetWebElement(driver, by, timeOut);

                    }
                    return testElement;
                }
                catch (WebDriverTimeoutException)
                {
                    return testElement;
                }
            }
            else
            {
                try
                {
                    driver.LoadjQuery();
                    IWait<IWebDriver> wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOut));
                    testElement = wait.Until((d) =>
                    {
                        return (d.GetElements(by) != null
                            ? d.GetElements(by)[0]
                            : null);
                    });
                    if (testElement != null)
                    {
                        try
                        {
                            if (driver.StalenessOfElement(testElement, 0))
                            {
                                return wait.Until((d) =>
                                {
                                    return d.GetElements(by)[0];
                                });

                            }
                            return testElement;
                        }
                        catch (WebDriverTimeoutException)
                        {
                            return testElement;
                        }
                    }
                    else
                        return testElement;
                }
                catch
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Gets collection of elements on the page
        /// </summary>
        /// <param name="by">JQuery selector</param>
        /// <param name="timeOut">Max timeout in Seconds to look for element(s)</param>
        /// <param name="forIsDisplayed">If true, JQuery is loaded first, then element(s) are searhced on the page.</param>
        /// <returns>ReadOnlyCollection<IWebElement>, returns null if element(s) are not found within timeout</returns>
        public static ReadOnlyCollection<IWebElement> FindElements(this IWebDriver driver, JQueryHelper.JQueryBy by, int timeOut = 10, bool forIsDisplayed = false)
        {
            if (!forIsDisplayed)
            {
                DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver);
                fluentWait.Timeout = TimeSpan.FromSeconds(timeOut);
                fluentWait.PollingInterval = TimeSpan.FromMilliseconds(250);
                /* Ignore the exception - NoSuchElementException that indicates that the element is not present */
                fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));
                fluentWait.Message = "Elements : " + by.Selector + " to be searched not found";
                return fluentWait.Until(x => x.GetElements(by));
            }
            else
            {
                try
                {
                    driver.LoadjQuery();
                    IWait<IWebDriver> wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeOut));
                    return wait.Until((d) =>
                    {
                        return (d.GetElements(by) != null
                             ? d.GetElements(by)
                             : null);
                    });
                }
                catch
                {
                    return null;
                }
            }

        }

        /// <summary>
        /// Gets collection of elements on the page
        /// </summary>
        /// <param name="by">JQuery selector</param>
        /// <returns>ReadOnlyCollection<IWebElement>, returns null if element(s) are not found</returns>
        public static ReadOnlyCollection<IWebElement> GetElements(this IWebDriver driver, JQueryHelper.JQueryBy by)
        {
            //First make sure we can use jQuery functions
            //driver.LoadjQuery();
            //Execute the jQuery selector as a script
            ReadOnlyCollection<IWebElement> collection = ((IJavaScriptExecutor)driver).ExecuteScript("return jQuery" + by.Selector + ".get()") as
                    ReadOnlyCollection<IWebElement>;
            //Unlike FindElement, GetElements does not throw an exception if no elements are found
            //and instead returns an empty list
            if (collection == null)
                return null;    //empty list
            return collection;
        }

        /// <summary>
        /// Gets element on the page
        /// </summary>
        /// <param name="by">JQuery selector</param>
        /// <returns>IWebElement, returns null if element not found</returns>
        public static IWebElement GetElement(this IWebDriver driver, JQueryHelper.JQueryBy by)
        {
            //First make sure we can use jQuery functions
            driver.LoadjQuery();
            ReadOnlyCollection<IWebElement> collection = ((IJavaScriptExecutor)driver).ExecuteScript("return jQuery" + by.Selector + ".get()") as
                    ReadOnlyCollection<IWebElement>;
            //Unlike FindElement, GetElement does not throw an exception if no elements are found
            //and instead returns an empty list
            if (collection == null)
                return null;
            //empty list
            return collection[0];
        }
        public static IWebElement GetWebElement(this IWebDriver driver, JQueryHelper.JQueryBy by, int timeOut = 10)
        {
            DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver);
            fluentWait.Timeout = TimeSpan.FromSeconds(timeOut);
            fluentWait.PollingInterval = TimeSpan.FromMilliseconds(250);
            /* Ignore the exception - NoSuchElementException that indicates that the element is not present */
            fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));
            fluentWait.Message = "Element : " + by.Selector + " to be searched not found";
            return fluentWait.Until(x => x.GetElement(by));
        }

        /// <summary>
        /// Scrolls to the element through javascript, returns the element found or throws exception
        /// </summary>
        /// <param name="driver">Remote web driver</param>
        /// <param name="by">Selector for the element</param>
        /// <returns>IWebElement element if found else throw exception</returns>
        public static IWebElement ScrollToElement(this WebDriver driver, JQueryHelper.JQueryBy by)
        {
            try
            {
                IJavaScriptExecutor js = driver as IJavaScriptExecutor;
                IWebElement element = driver.FindElement(by);
                js.ExecuteScript("arguments[0].scrollIntoView({ block: 'center' });", new object[] { element });
                Task.Delay(250).Wait();
                return element;
            }
            catch
            {
                throw;
            }
        }
    }
}