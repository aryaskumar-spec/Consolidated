using ConsolidatedFramework.Models;
using Newtonsoft.Json;

namespace ConsolidatedFramework.Extensions;

public static class CustomMethods
{
    public static List<AppSettings> GetSiteDetails()
    {
        string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "appSettings.json");
        string json = File.ReadAllText(jsonFilePath);
        List<AppSettings> settings = JsonConvert.DeserializeObject<List<AppSettings>>(json);
        return settings;
    }
    public static void GoToSite(this IWebDriver driver, string uri)
    {
        driver.Navigate().GoToUrl(uri);
    }

    public static void EnterText(this IWebElement webElement, string text)
    {
        webElement.Clear();
        webElement.SendKeys(text);
    }

    public static IWebElement GetWebElement(this WebDriverWait wait, By locator)
    {
        IWebElement element = wait.Until(d =>
        {
            var elements = d.FindElements(locator);

            if (elements.Count == 0)
                return null;

            var ele = elements[0];

            if (!ele.Displayed || !ele.Enabled)
                return null;

            IJavaScriptExecutor js = (IJavaScriptExecutor)d;

            // Check whether another element is covering the target
            bool isClickable = (bool)js.ExecuteScript(@"
            var element = arguments[0];
            var rect = element.getBoundingClientRect();

            var x = rect.left + rect.width / 2;
            var y = rect.top + rect.height / 2;

            var topElement = document.elementFromPoint(x, y);

            return topElement === element || element.contains(topElement);", ele);

            return isClickable ? ele : null;
        });

        return element;
    }
}