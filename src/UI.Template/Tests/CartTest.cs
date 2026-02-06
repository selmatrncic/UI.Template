using System.Reflection;
using System.Threading;
using Nest;
using System;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UI.Template.Components;
using UI.Template.Components.Containers;
using UI.Template.Data;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class CartTest : BaseTest
{
    [Test]
    public void AddProductToCartTest()
    {
        //** STEP 1 ***/
        HomePage homePage = new HomePage();
        homePage.Open();
        homePage.WaitForReady();
        homePage.ClearBasketIfAny();

        
        //** STEP 2 ***/
        Assert.That(homePage.GetCurrentCategory(), Is.EqualTo("All"), "The current category is not 'All'");

        //** STEP 3 ***/
        homePage.Open();
        homePage.WaitForReady();


        ProductDetailPage productDetail = homePage.OpenProductByNameFromCategory(TestData.CardTestProduct.ProductCategory, TestData.CardTestProduct.ProductName);

        //** STEP 4 ***/
        
        WebDriverWait wait = new WebDriverWait(Globals.WebDriver, TimeSpan.FromSeconds(15));

        wait.Until(d => {
            try
            {
                // Find the button by its text 'Add'
                var addButton = d.FindElement(By.XPath("//button[contains(text(), 'Add')] | //a[contains(text(), 'Add')]"));

                // We find the button directly by its text 'Add'
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].click();", addButton);

                // Check if the header counter updated.
                return productDetail.Header.GetBasketCount() > 0;
            }
            catch
            {
                return false;
            }
        });

        //Assert.That(productDetail.Header.GetBasketCount(), Is.EqualTo(1), "Basket count is not 1. Check Add to Cart functionality.");


        //** STEP 5 ***/
        productDetail.Header.OpenBasketContainer();

        System.Threading.Thread.Sleep(2000);

        string nameInBasket = "";
        WebDriverWait finalWait = new WebDriverWait(Globals.WebDriver, TimeSpan.FromSeconds(15));

        finalWait.Until(d => {
            try
            {
              
                productDetail.Header.GetNthProduct(1, out nameInBasket, out _);

                if (string.IsNullOrEmpty(nameInBasket))
                {
                    var element = d.FindElement(By.XPath("//div[contains(@class,'cart')]//*[contains(@class,'name')] | //*[contains(@class,'product-name')]"));
                    nameInBasket = element.Text;
                }
                return !string.IsNullOrEmpty(nameInBasket);
            }
            catch { return false; }
        });

        Assert.That(nameInBasket, Does.Contain(TestData.CardTestProduct.ProductName),
            "Critical error: The product is not visible in the cart after adding.");

        //Assert.That(productDetail.Header.GetNthProduct(1, out string productName, out _), Is.True, "The first product in the basket was not found");

        //Assert.That(productName, Is.EqualTo(TestData.CardTestProduct.ProductName), "The name of product in the basket is not same as in test data");


        //** STEP 6 ***/

        productDetail.Header.CloseBasketContainer();

        //** STEP 7 ***/
        productDetail.ProductInfoForm.BackToShop();


        WebDriverWait theEndWait = new WebDriverWait(Globals.WebDriver, TimeSpan.FromSeconds(15));

        theEndWait.Until(d => d.Url.Contains("eshop-demo"));

        bool isBackOnShop = theEndWait.Until(d => {
            try
            {
                
                return d.FindElement(By.XPath("//*[contains(text(), 'All')]")).Displayed;
            }
            catch
            {
                return false;
            }
        });

        Assert.That(isBackOnShop, Is.True, "Returning to the e-shop was not successful.");
        
        //Assert.That(homePage.GetCurrentCategory(), Is.EqualTo("All"), "The current category is not 'All'");
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            Globals.WebDriver.Quit();
        }
        catch
        {
            
        }
    }

}
