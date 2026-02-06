using System;
using System.Threading.Tasks;
using AngleSharp.Dom;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi;
using OpenQA.Selenium.BiDi.Script;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class Tc4CheckoutTest : BaseTest
{
    [Test]
    public void TC4_CartAndPurchaseProcess()
    {
        var driver = Globals.WebDriver;
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        var js = (IJavaScriptExecutor)driver;

        var actions = new Actions(driver);

        // 1. Initialize the HomePage and clear the shopping cart
        HomePage homePage = new HomePage();
        homePage.Open();
        homePage.WaitForReady();
        homePage.ClearBasketIfAny();

        // 2. Add the first product from the "Cameras" category
        
        bool added = homePage.AddToBasketFirstProductFromCategory("Cameras");
        Assert.That(added, Is.True, "Greška: Prvi proizvod iz kategorije 'Cameras' nije dodat u korpu.");

        // 3. Open the shopping cart via the header
        wait.Until(d => homePage.Header.GetBasketCount() > 0);
        homePage.Header.OpenBasketContainer();

        // 4. Proceed to checkout
       
        IWebElement checkoutBtn = wait.Until(d =>
            d.FindElement(By.XPath("//button[contains(.,'Checkout')] | //a[contains(.,'Checkout')] | //*[contains(@class,'checkout')]")));

        js.ExecuteScript("arguments[0].click();", checkoutBtn);

        // 5. Checkout
        
        IWebElement firstInput = wait.Until(d =>
        {
            return d.FindElements(By.TagName("input")).FirstOrDefault(i => i.Displayed);
        });


        js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", firstInput);
        firstInput.Click();

        // 1.Fill in the fields sequentially using the Tab key
        actions.Click(firstInput)
     .SendKeys("Jan")
     .SendKeys(Keys.Tab).SendKeys("Novak")
     .SendKeys(Keys.Tab).SendKeys("Dlouha 123")
     .SendKeys(Keys.Tab).SendKeys("Prag")
     .SendKeys(Keys.Tab).SendKeys("11000")
     .Perform();

        // 2. E-MAIL
        IWebElement emailField = wait.Until(d => d.FindElement(By.XPath("//input[@type='email' or contains(@name,'mail')]")));
        js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", emailField);
        emailField.Click(); 
        emailField.SendKeys("jan.novak@email.cz");

        // 3. Phone
        IWebElement phoneField = driver.FindElement(By.XPath("//input[@type='tel' or contains(@name,'phone')]"));
        js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", phoneField);
        phoneField.Click();
        phoneField.SendKeys("777123456");

        // 4. 
        new Actions(driver).SendKeys(Keys.Tab).Perform();


        System.Threading.Thread.Sleep(1000); 

        // 6. Optional: Student discount (15%) or date of birth (65+).

        try
        {
            IWebElement studentCheckbox = driver.FindElement(By.XPath("//input[@type='checkbox']"));
            if (!studentCheckbox.Selected) studentCheckbox.Click();
        }
        catch {  }

        // 7. Shipping method
        // Select "In-store pickup" (free)
        IWebElement payBtn = wait.Until(d =>
            d.FindElement(By.XPath("//button[contains(.,'Pay')] | //button[contains(.,'Zaplatit')]")));
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", payBtn);

        // 8. VERIFY WE MOVED TO CONFIRMATION
        // The Pay button was already clicked
        //Wait for the confirmation page to load.
        System.Threading.Thread.Sleep(4000);

        // 9. READ TEXT FROM THE PAGE USING JAVASCRIPT
        
        System.Threading.Thread.Sleep(2000);
        string visibleText = ((IJavaScriptExecutor)driver).ExecuteScript("return document.body.innerText;").ToString();
        string visibleTextLower = visibleText.ToLower();

        // 10. Final verification on confirmation page
        Assert.Multiple(() =>
        {
            // Verify payment method is Credit Card
            Assert.That(visibleTextLower, Does.Contain("credit card"),
                "Payment method is not Credit Card.");

            // Verify that some total price is displayed on the page
            bool totalExists = visibleTextLower.Contains("total");  
            Assert.That(totalExists, Is.True, "Total price is missing on confirmation page.");

            // Verify Back to shop button is present
            Assert.That(visibleTextLower, Does.Contain("back to shop"),
                "'Back to shop' button is not displayed.");
        });



    }

    [TearDown]
    public void TearDown()
    {
        
        if (TestContext.CurrentContext.Result.Outcome != ResultState.Success)
        {
            try
            {
                var driver = Globals.WebDriver;
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
                string fileName = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{TestContext.CurrentContext.Test.Name}_{timestamp}.png");

                ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(fileName);
                System.IO.File.WriteAllText(fileName.Replace(".png", ".log"), TestContext.CurrentContext.Result.Message);
            }
            catch {  }
        }
    }
}
