using System;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

public class LiveJournalTests : IDisposable
{
    private readonly IWebDriver driver;

    public LiveJournalTests()
    {
        var options = new ChromeOptions();
        driver = new ChromeDriver(options);
    }
    [Fact]
    public void LoginAndPostEntry()
    {
        driver.Navigate().GoToUrl("https://www.livejournal.com");

        Thread.Sleep(2000);
        driver.FindElement(By.XPath("//a[normalize-space(text())='Log in']")).Click();
        Thread.Sleep(2000);

        driver.FindElement(By.Id("user")).SendKeys("syneltest");
        driver.FindElement(By.Id("lj_loginwidget_password")).SendKeys("123qweASD");
        driver.FindElement(By.Name("action:login")).Click();

        Thread.Sleep(2000);

        driver.Navigate().GoToUrl("https://www.livejournal.com/post");
        Thread.Sleep(2000);


        driver.FindElement(By.CssSelector("textarea")).SendKeys("Asliddin");

        driver.FindElement(By.CssSelector("div.public-DraftStyleDefault-block.public-DraftStyleDefault-ltr")).SendKeys("Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum");

        Thread.Sleep(2000);
        IWebElement button = driver.FindElement(By.CssSelector("button.js--toggle-submission-popup"));
        button.Click();
        Thread.Sleep(2000);
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(10));
        IWebElement publishButton = wait.Until(drv => drv.FindElement(By.CssSelector("button.js--submit-post")));
        publishButton.Click();
        Thread.Sleep(5000);
  
    }

    public void Dispose()
    {
        driver.Quit();
    }
}