using ARIDotNetCoreAutomationFrameWork.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ExpectedConditions = SeleniumExtras.WaitHelpers;

namespace ARIDotNetCoreAutomationFrameWork.Extensions
{
    /// <summary>
    /// Contains IWebDriver and RemoteWebDriver extended methods for various actions on page elements
    /// </summary>
    public static class WebDriverExtensions
    {

        /// <summary>
        /// Wait for Angular script to be executed
        /// </summary>
        /// <param name="timeout">Max timeout in Seconds, defaults to 120 Seconds</param>
        public static void WaitForAngularComplete(this IWebDriver driver, TimeSpan? timeout = null)
        {
            try
            {
                new WebDriverWait(driver, timeout ?? TimeSpan.FromSeconds(120)).Until(
                    webdriver =>
                    {
                        IJavaScriptExecutor javaScriptExecutor = driver as IJavaScriptExecutor;
                        return javaScriptExecutor != null
                               &&
                               (bool)javaScriptExecutor.ExecuteScript(
                                   "return (window.angular !== undefined) && "
                                   + "(angular.element(document.body).injector() !== undefined) && "
                                   + "(angular.element(document.body).injector().get('$http').pendingRequests.length === 0)");
                    });
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Wait for page to be loaded
        /// </summary>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        public static void WaitForPageLoaded(this IWebDriver driver, int timeSecs = 10)
        {
            driver.WaitForCondition(dri =>
            {
                string state = ((IJavaScriptExecutor)dri).ExecuteScript("return document.readyState").ToString();
                return state == "complete";
            }, timeSecs);
        }

        /// <summary>
        /// Wait for conditional expression to be executed
        /// </summary>
        /// <typeparam name="T">Input type</typeparam>
        /// <param name="condition">Func delegate with input type T and result type bool</param>
        /// <param name="timeOutSecs">Max timeout in Seconds to wait for expression</param>
        /// <param name="pollMs">Polling interval in Milliseconds</param>
        public static void WaitForCondition<T>(this T obj, Func<T, bool> condition, int timeOutSecs, int pollMs = 250)
        {
            Func<T, bool> execute =
                (arg) =>
                {
                    try
                    {
                        return condition(arg);
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                };

            Stopwatch stopWatch = Stopwatch.StartNew();
            while (stopWatch.Elapsed < TimeSpan.FromSeconds(timeOutSecs))
            {
                Task.Delay(pollMs).Wait();

                if (execute(obj))
                    break;
            }
        }

        /// <summary>
        /// Declares WebDriverWait object
        /// </summary>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>IWait<IWebDriver></returns>
        public static IWait<IWebDriver> Wait(this IWebDriver driver, int timeSecs)
        {
            IWait<IWebDriver> wait = new WebDriverWait(driver, new TimeSpan(0, 0, timeSecs));
            return wait;
        }

        /// <summary>
        /// Wait for Ajax to complete
        /// </summary>
        /// <param name="timeOutSecs">Max timeout in Seconds</param>
        /// <param name="throwException">If true, throws Exception</param>
        public static void WaitForAjaxLoad(this IWebDriver driver, int timeOutSecs = 30, bool throwException = false)
        {
            Stopwatch stopWatch = Stopwatch.StartNew();

            try
            {
                while (stopWatch.Elapsed < TimeSpan.FromSeconds(timeOutSecs)) {
                    Task.Delay(250).Wait();
                    bool ajaxIsComplete = (bool)(driver as IJavaScriptExecutor).ExecuteScript("return jQuery.active == 0");

                    if (ajaxIsComplete)
                        break;
                }

                if (throwException) {
                    throw new Exception("WebDriver timed out waiting for AJAX call to complete");
                }
            }
            catch
            {
                throw new Exception("Error waiting for Ajax");
            }
        }

        /// <summary>
        /// Wait for element which is in progress, disappears
        /// </summary>
        /// <param name="ele">Page element</param>
        /// <param name="timeInSeconds"Max wait time in Seconds</param>
        /// <returns>True if element which is in progress, disappears, else false</returns>
        public static bool WaitForProgressComplete(this IWebDriver webDriver, IWebElement ele, int timeInSeconds = 30)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeInSeconds));
                wait.Until(d => !ele.IsDisplayed());
            }
            catch
            {
                return false;
            }
            return true;

        }

        /// <summary>
        /// Wait for element to become clickable
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>IWebElement</returns>
        public static IWebElement ElementToBeClickable(this IWebDriver driver, IWebElement element, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.ElementToBeClickable(element));
        }

        /// <summary>
        /// Wait until page title contains substring
        /// </summary>
        /// <param name="title">Page title substring</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if page title contains substring</returns>
        public static bool TitleContains(this IWebDriver driver, string title, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.TitleContains(title));
        }

        /// <summary>
        /// Wait for element to be selected
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if element is selected</returns>
        public static bool ElementToBeSelected(this IWebDriver driver, IWebElement element, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.ElementToBeSelected(element));
        }

        /// <summary>
        /// Wait for element to become stale
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if element is stale</returns>
        public static bool StalenessOfElement(this IWebDriver driver, IWebElement element, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.StalenessOf(element));
        }

        /// <summary>
        /// Wait for text to be present in element
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="elementText">Element text</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if text is present</returns>
        public static bool TextToBePresentInElement(this IWebDriver driver, IWebElement element, string elementText, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.TextToBePresentInElement(element, elementText));
        }


        /// <summary>
        /// Wait until page url contains a substring
        /// </summary>
        /// <param name="fraction">Url substring</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if url contains the substring</returns>
        public static bool UrlContains(this IWebDriver driver, string fraction, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.UrlContains(fraction));
        }

        /// <summary>
        /// Wait for alert to be present
        /// </summary>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>IAlert</returns>
        public static IAlert AlertIsPresent(this IWebDriver driver, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.AlertIsPresent());
        }

        /// <summary>
        /// Verify if alert is present
        /// </summary>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if alert is present, else false</returns>
        public static bool VerifyAlertPresent(this IWebDriver driver, int timeSecs = 5)
        {
            try
            {
                IAlert alert = driver.AlertIsPresent(timeSecs);
                return alert != null;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Wait for element to have a selection state
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="selected">Selection state</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True if element has the specified selected state</returns>
        public static bool ElementSelectionStateToBe(this IWebDriver driver, IWebElement element, bool selected, int timeSecs = 15)
        {
            return driver.Wait(timeSecs).Until(ExpectedConditions.ExpectedConditions.ElementSelectionStateToBe(element, selected));
        }

        /// <summary>
        /// Drag an element to drop on another destination element on the page
        /// </summary>
        /// <param name="dragelement">Page element to be dragged</param>
        /// <param name="dropelement">Destination element</param>
        public static void DragAndDrop(this IWebDriver driver, IWebElement dragelement, IWebElement dropelement)
        {
            driver.GetActionObj().DragAndDrop(dragelement, dropelement).Perform();
        }

        /// <summary>
        /// Declare Actions object
        /// </summary>
        /// <returns>Actions</returns>
        public static Actions GetActionObj(this IWebDriver driver)
        {
            return new Actions(driver);
        }

        /// <summary>
        /// Accept or dismiss the alert if present
        /// </summary>
        /// <param name="acceptOrNot">bool value to accept or dismiss alert</param>
        public static void FindAndAcceptAlert(this IWebDriver driver, bool acceptOrNot = true)
        {
            IAlert alert = AlertIsPresent(driver);
            if (alert != null)
            {
                alert = driver.SwitchTo().Alert();
                if (acceptOrNot == false)
                    alert.Dismiss();
                else
                    alert.Accept();
            }
        }

        /// <summary>
        /// Hover over an element
        /// </summary>
        /// <param name="element">Page element</param>
        public static void HoverElement(this IWebDriver driver, IWebElement element)
        {
            driver.GetActionObj().MoveToElement(element).Perform();
        }

        /// <summary>
        /// Open new tab
        /// </summary>
        /// <param name="newtaburl">Url for new tab</param>
        public static void OpenNewTab(this IWebDriver driver, string newtaburl)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(string.Format("window.open('{0}', '_blank');", newtaburl));
        }

        /// <summary>
        /// Double click on element
        /// </summary>
        /// <param name="element">Page element</param>
        public static void DoubleClick(this IWebDriver driver, IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].dblclick; ", element);
        }

        /// <summary>
        /// Switch to other tab
        /// </summary>
        /// <param name="tab">0 based index of tab</param>
        public static void SwitchToOtherTab(this IWebDriver driver, int tab)
        {
            ReadOnlyCollection<string> handle = driver.WindowHandles;
            {
                driver.SwitchTo().Window(handle[tab]);
            }
        }

        /// <summary>
        /// Scroll to top of the page
        /// </summary>
        public static void ScrollToTop(this IWebDriver driver)
        {
            IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
            executor.ExecuteScript("window.scrollTo(0, 0);");
        }

        /// <summary>
        /// Static wait
        /// </summary>
        /// <param name="timeinsec">Wait time</param>
        public static void WaitForAction(this IWebDriver driver, int timeinsec = 2)
        {
            Thread.Sleep(new TimeSpan(0, 0, timeinsec));
        }

        /// <summary>
        /// Executes Javascript
        /// </summary>
        /// <typeparam name="T">Generic return type</typeparam>
        /// <param name="scripts">Javascript</param>
        /// <returns>Generic type T</returns>
        public static T ExecuteJavaScript<T>(this IWebDriver driver, string scripts)
        {
            IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
            return (T)executor.ExecuteScript(scripts);
        }

        /// <summary>
        /// Get collection of page elements
        /// </summary>
        /// <param name="by">Selector</param>
        /// <returns>ReadOnlyCollection<IWebElement>, returns empty list if no match found</returns>
        public static ReadOnlyCollection<IWebElement> GetElements(this IWebDriver driver, By by)
        {
            //First make sure we can use jQuery functions
            //driver.LoadjQuery();
            //Execute the jQuery selector as a script
            ReadOnlyCollection<IWebElement> collection = driver.FindElements(by) as
                    ReadOnlyCollection<IWebElement>;
            //Unlike FindElement, FindElements does not throw an exception if no elements are found
            //and instead returns an empty list
            if (collection == null)
                collection = new ReadOnlyCollection<IWebElement>(new List<IWebElement>());
            return collection;
        }
        
        /// <summary>
        /// Upload file
        /// </summary>
        /// <param name="element">Page element to upload file</param>
        /// <param name="filePath">Path of the file to be uploaded</param>
        public static void UploadFile(this IWebDriver driver, IWebElement element, string filePath)
        {
            IAllowsFileDetection allowsDetection = (IAllowsFileDetection)driver;
            allowsDetection.FileDetector = new LocalFileDetector();
            element.SendKeys(filePath);
        }

        /// <summary>
        /// Verify if element text contains a substring
        /// </summary>
        /// <param name="element">Page element</param>
        /// <param name="elementText">Partial text to match</param>
        /// <param name="timeSecs">Max wait time in Seconds</param>
        /// <returns>True, if element text contains substring value</returns>
        public static bool IsElementTextPresent(this IWebDriver driver, IWebElement element, string elementText, int timeSecs = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeSecs));
            return wait.Until(d => element.Text.Contains(elementText));
        }

        /// <summary>
        /// Clear element text by using Action class
        /// </summary>
        /// <param name="Element">Page element</param>
        public static void ClearElementText(this IWebDriver driver, IWebElement Element)
        {
            driver.GetActionObj().Click(Element)
           .KeyDown(Keys.Control)
           .SendKeys("a")
           .KeyUp(Keys.Control)
           .SendKeys(Keys.Backspace)
           .Build()
           .Perform();
            driver.WaitForAction(1);
        }

        /// <summary>
        /// Gets element on the page
        /// </summary>
        /// <param name="by">Selector</param>
        /// <param name="timeOut">Max timeout in Seconds to look for an element</param>
        /// <param name="forIsDisplayed">If true, JQuery is loaded first, then element is searhced on the page.</param>
        /// <returns>IWebElement, returns null if element not found within timeout</returns>
        public static IWebElement FindElement(this IWebDriver driver, By by, int timeOut = 10, bool forIsDisplayed=false)
        {
            if (!forIsDisplayed)
            {
                DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver);
                fluentWait.Timeout = TimeSpan.FromSeconds(timeOut);
                fluentWait.PollingInterval = TimeSpan.FromMilliseconds(250);
                /* Ignore the exception - NoSuchElementException that indicates that the element is not present */
                fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));
                fluentWait.Message = "Element : " + by + " to be searched not found";
                return fluentWait.Until(x => x.FindElement(by));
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
                            ? d.GetElements(by)[0]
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
        /// <param name="by">Selector</param>
        /// <param name="timeOut">Max timeout in Seconds to look for element(s)</param>
        /// <param name="forIsDisplayed">If true, JQuery is loaded first, then element(s) are searhced on the page.</param>
        /// <returns>ReadOnlyCollection<IWebElement>, returns null if element(s) are not found within timeout</returns>
        public static ReadOnlyCollection<IWebElement> FindElements(this IWebDriver driver, By by, int timeOut = 10, bool forIsDisplayed=false)
        {
            if (!forIsDisplayed)
            {
                DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver);
                fluentWait.Timeout = TimeSpan.FromSeconds(timeOut);
                fluentWait.PollingInterval = TimeSpan.FromMilliseconds(250);
                /* Ignore the exception - NoSuchElementException that indicates that the element is not present */
                fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));
                fluentWait.Message = "Elements : " + by + " to be searched not found";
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
        /// Scrolls to the element through javascript, returns the element found or throws exception
        /// </summary>
        /// <param name="driver">Remote web driver</param>
        /// <param name="by">Selector for the element</param>
        /// <returns>IWebElement element if found else throw exception</returns>
        public static IWebElement ScrollToElement(this WebDriver driver, By by) {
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

        /// <summary>
        /// Scroll to the top of element
        /// </summary>
        /// <param name="element">Page element</param>
        public static void ScrollToElementTop(this IWebDriver driver, string element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript($"document.querySelector('" + element + "').scroll(0, 0);");
        }

        /// <summary>
        /// Reloads the page
        /// </summary>
        public static void RefreshPageFromServer(this WebDriver driver) {
            driver.ExecuteScript("location.reload(true);");
            driver.WaitForPageLoaded();
        }

        /// <summary>
        /// Switch to other tab after static wait for 2 seconds
        /// </summary>
        /// <param name="tabNumber">0 based index of tab</param>
        public static void SwitchToTabNumber(this IWebDriver driver, int tabNumber)
        {
            driver.WaitForAction();
            driver.SwitchToOtherTab(tabNumber);
        }

        /// <summary>
        /// Close tab
        /// </summary>
        /// <param name="tabNumber">0 based index of tab</param>
        public static void CloseTabNumber(this IWebDriver driver, int tabNumber)
        {
            driver.SwitchToOtherTab(tabNumber);
            driver.Close();
        }
    }
}

