
using ConsolidatedFramework.Clients;
using ConsolidatedFramework.Extensions;
using ConsolidatedFramework.Models;
using RestSharp;

namespace ConsolidatedFramework.Pages;
public class LoginPage(IWebDriver driver)
{
    IWebElement UserName => driver.FindElement(By.Id("userEmail"));
    IWebElement Password => driver.FindElement(By.Id("userPassword"));
    IWebElement LoginButton => driver.FindElement(By.XPath("//input[@id='login']"));

    string _username = "aryas@test.com";
    string _password = "Aryas@123";

    public void Login()
    {
        UserName.EnterText(_username);
        Password.EnterText(_password);
        LoginButton.Click();
    }

    public void Login(string username, string password)
    {
        UserName.EnterText(username);
        Password.EnterText(password);
        LoginButton.Click();
    }

    public bool IsLoginSuccessful()
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        return wait.Until(d => d.Url.Contains("#/dashboard", StringComparison.OrdinalIgnoreCase));
    }

    public async Task<RestResponse<LoginResponse>> GetLoginResponseAsync()
    {
        return await RestApiClient.PostAsync<LoginResponse>(
            "https://rahulshettyacademy.com",
            "/api/ecom/auth/login",
            new { userEmail = _username, userPassword = _password });
    }
}