using ConsolidatedFramework.Extensions;
using ConsolidatedFramework.Pages;
using Reqnroll;

namespace ConsolidatedFramework.StepDefinitions;

[Binding]
public sealed class LoginStepDefinitions
{
    private readonly IWebDriver _driver;
    private readonly LoginPage _loginPage;

    public LoginStepDefinitions(IWebDriver driver)
    {
        _driver = driver;
        _loginPage = new LoginPage(driver);
    }

    [Given("I am on the login page")]
    public void GivenIAmOnTheLoginPage()
    {
        _driver.GoToSite("https://rahulshettyacademy.com/client");
    }

    [When("I log in with valid credentials")]
    public void WhenILogInWithValidCredentials()
    {
        _loginPage.Login();
    }

    [Then("I should be redirected to the dashboard")]
    public void ThenIShouldBeRedirectedToTheDashboard()
    {
        Assert.That(_loginPage.IsLoginSuccessful(), Is.True, "The dashboard did not load after login.");
    }
}
