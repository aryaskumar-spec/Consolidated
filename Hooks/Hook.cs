using Reqnroll;
using Allure.Net.Commons;
using Reqnroll.BoDi;

namespace ConsolidatedFramework.Hooks
{
    [Binding]
    public class Hook
    {
        private readonly IObjectContainer _container;
        private IWebDriver? _driver;

        public Hook(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario(Order = 0)]
        public void BeforeScenario()
        {
            var options = new ChromeOptions();

            // Uncomment for headless execution
            // options.AddArgument("--headless=new");

            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            _driver = new ChromeDriver(options);

            _container.RegisterInstanceAs<IWebDriver>(_driver);
        }

        [AfterScenario(Order = 100)]
        public void AfterScenario()
        {
            if (_driver == null)
                return;

            try
            {
                var scenarioContext = _container.Resolve<ScenarioContext>();

                if (scenarioContext.TestError != null)
                {
                    byte[] screenshot =
                        ((ITakesScreenshot)_driver).GetScreenshot().AsByteArray;

                    AllureApi.AddAttachment(
                        "Failure Screenshot",
                        "image/png",
                        screenshot,
                        ".png"
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Failed to attach screenshot: {ex.Message}"
                );
            }
            finally
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}
