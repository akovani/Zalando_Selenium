namespace Zalando_Selenium
{
    public class Scraper
    {
        public static List<Article> Scrape_Zalando()
        {
            new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);

            var driver = new ChromeDriver();

            // Navigate to the Zalando website
            driver.Navigate().GoToUrl("https://www.zalando.ch/herrenbekleidung/");
            Thread.Sleep(3000);

            // Find cookie banner and accept it
            driver.FindElement(By.Id("uc-btn-accept-banner")).Click();

            // Find the "Sortieren nach" dropdown and click it
            driver.FindElement(By.XPath("//*[@id=\"collection_view_catalog-filters\"]/div[1]/div/div/button")).Click();

            // Find the "Neuerscheinungen" option and click it
            driver.FindElement(By.XPath("//span[text()='Neuerscheinungen']")).Click();
            List<Article> articles = new();

            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(2000);
                // has to be in for loop as dom changes during loop
                List<IWebElement> products = driver.FindElements(By.TagName("article")).ToList();
                if (products[i].FindElements(By.TagName("img")).Count == 0)
                {
                    products.Remove(products[i]);
                }

                products[i].Click();

                var h3titles = driver.FindElements(By.TagName("h3"));
                var brandName = h3titles[0].Text;

                var h1titles = driver.FindElements(By.TagName("h1"));
                var productTitle = h1titles[0].FindElement(By.TagName("span")).Text;

                var price = driver.FindElement(By.XPath("//div[@id='main-content']/div[1]/div[1]/div[1]/div[2]/x-wrapper-re-1-4[1]/div[1]/div[2]/div[1]/div[1]/div/p")).Text;

                //driver.FindElement(By.XPath("//div[@id='main-content']/div[1]/div[1]/div[1]/div[2]/div[3]/div[1]/div[2]/h2[1]/button[1]")).Click();
                driver.FindElement(By.XPath("//span[text()='Mehr zu diesem Produkt']/parent::*")).Click();
                Thread.Sleep(2000);

                var articleNumber = driver.FindElement(By.XPath("//span[text()='Artikelnummer']/following-sibling::*")).Text;
                articles.Add(CreateNewArticle(brandName, productTitle, price, articleNumber));
                driver.Navigate().Back();
            }
            // Close the browser
            driver.Quit();
            return articles;
        }

        public static Article CreateNewArticle(string brandname, string productTitle, string price, string articleNumber)
        {
            Article article = new Article()
            {
                ArticleNumber = articleNumber,
                BrandName = brandname,
                ProductTitle = productTitle,
                Price = price
            };
            return article;
        }
    }
}
