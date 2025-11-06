namespace Zalando_Selenium.UnitTests;
[TestClass]
public class ScraperTests
{
    [TestMethod]
    public void Scraper_CreateNewArticle_IsAnInstanceOfArticle()
    {
        // Arrange
        string brandName = "Nike";
        string productTitle = "Hoodie";
        string articleNumber = "ABCD1234";
        string price = "100.00 CHF";

        // Act
        var result = Scraper.CreateNewArticle(brandName, productTitle, price, articleNumber);

        // Assert
        Assert.IsInstanceOfType(result, typeof(Article));
    }

    [TestMethod]
    public void Scraper_CreateNewArticle_ReturnsExpectedResult()
    {
        // Arrange
        string brandName = "Nike";
        string productTitle = "Hoodie";
        string articleNumber = "ABCD1234";
        string price = "100.00 CHF";

        Article expected = new Article()
        {
            ArticleNumber = articleNumber,
            BrandName = brandName,
            Price = price,
            ProductTitle = productTitle
        };

        // Act
        var result = Scraper.CreateNewArticle(brandName, productTitle, price, articleNumber);

        // Assert
        result.Should().BeEquivalentTo(expected);
    }
}
