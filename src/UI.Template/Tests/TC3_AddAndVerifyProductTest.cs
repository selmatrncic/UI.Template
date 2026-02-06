using System.Collections.Generic;
using System.Linq;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.BrowsingContext;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using UI.Template.Components.Basic;
using UI.Template.Framework.Configurations;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class Tc3AddAndVerifyProductTest : BaseTest
{
    [Test]
    public void TC3_CreateAndVerifyNewProduct()
    {
        var driver = Globals.WebDriver;
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        var js = (IJavaScriptExecutor)driver;
        var actions = new Actions(driver);

        string user = WebConfiguration.UserName;
        string pass = WebConfiguration.UserPassword;
        string baseUrl = "eshop-demo-766125429055.europe-central2.run.app";

        // 1. Navigate to Admin
        driver.Navigate().GoToUrl($"https://{user}:{pass}@{baseUrl}/admin");

        // 2. Click "Add Product"
        IWebElement addBtn = wait.Until(d =>
            d.FindElement(By.XPath("//a[contains(.,'Add')] | //button[contains(.,'Add')]")));
        addBtn.Click();

        // 3. Wait modal
        wait.Until(d => d.FindElement(By.CssSelector("input[name='Name'], input[name='name']")).Displayed);

        // 4. Fill inputs
        var nameField = driver.FindElement(By.CssSelector("input[name='Name'], input[name='name']"));
        nameField.SendKeys("Camera M25");
        nameField.SendKeys(Keys.Tab);
        System.Threading.Thread.Sleep(200);

        var priceField = driver.FindElement(By.CssSelector("input[name='Price'], input[name='price']"));
        priceField.Clear();
        priceField.SendKeys("50");
        priceField.SendKeys(Keys.Tab);
        System.Threading.Thread.Sleep(200);

        var stockField = driver.FindElement(By.CssSelector("input[name='Stock'], input[name='stock']"));
        stockField.SendKeys("5");
        stockField.SendKeys(Keys.Tab); 
        System.Threading.Thread.Sleep(500);

        // 5. CATEGORY 
        //  Wait until the Category dropdown is visible
        IWebElement categoryDropdown = wait.Until(d =>
            d.FindElement(By.XPath("//label[contains(text(),'Category')]/following-sibling::*"))
        );

        //Scroll the dropdown into view
        js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", categoryDropdown);

        // Click on the dropdown
        categoryDropdown.Click();

        // Select the desired category
        IWebElement categoryOption = wait.Until(d =>
            d.FindElement(By.XPath("//*[contains(@class, 'option') or self::li or self::div][text()='Cameras' or contains(.,'Cameras')]"))
        );

        // Small JS click + pause to let the frontend update the value
        js.ExecuteScript("arguments[0].click();", categoryOption);
        System.Threading.Thread.Sleep(500);

        // 6. IMAGE - Select the image "Camera 2"
        // =====================

        //Wait until the Image dropdown is visible
        IWebElement imageDropdown = wait.Until(d =>
            d.FindElement(By.XPath("//label[contains(text(),'Image')]/following-sibling::*"))
        );

        // Scroll the dropdown into view
        js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", imageDropdown);

        // Click the dropdown to open the list of options
        imageDropdown.Click();
        System.Threading.Thread.Sleep(300); // mali wait da dropdown reaguje

        // Select the image "Camera 2" using the keyboard
        actions.SendKeys("c")          
               .SendKeys(Keys.ArrowDown)
               .SendKeys(Keys.Enter)
               //.SendKeys(Keys.Tab)  // 
               .Perform();

       
        System.Threading.Thread.Sleep(1500);

        // 7. ADD PRODUCT

       // Locate the "Add Product" button on the page
        IWebElement saveBtn = wait.Until(d =>
        {
            var btn = d.FindElement(By.XPath("//button[contains(.,'Add Product')] | //button[contains(.,'Add')]"));
            return (btn.Displayed && btn.Enabled) ? btn : null;
        });

        // Scroll and JS click
        js.ExecuteScript("arguments[0].scrollIntoView(true);", saveBtn);
        js.ExecuteScript("arguments[0].click();", saveBtn);

        // Wait for the modal to finish saving the product
        System.Threading.Thread.Sleep(4000);


        // 8. Pause to give the backend time to save the product
        System.Threading.Thread.Sleep(4000);

        // 9. Verification on the e-shop
        driver.Navigate().GoToUrl("https://eshop-demo-766125429055.europe-central2.run.app");
        System.Threading.Thread.Sleep(2000);

        // 10. Final verification 

        string visibleText = ((IJavaScriptExecutor)driver).ExecuteScript("return document.body.innerText;").ToString().ToLower();

        Assert.Multiple(() =>
        {
            Assert.That(visibleText, Does.Contain("camera m25"), "Product name not found on the shop page!");
            Assert.That(visibleText, Does.Contain("50"), "Product price not found on the shop page!");
        });

    }

    [TearDown]
    public void TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome != ResultState.Success)
        {
            var driver = Globals.WebDriver;
            string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:HHmm}.png");
            try
            {
                ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(fileName);
                File.WriteAllText(fileName.Replace(".png", ".log"), TestContext.CurrentContext.Result.Message);
            }
            catch { }
        }
    }
}
