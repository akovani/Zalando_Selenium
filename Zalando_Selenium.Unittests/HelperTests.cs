namespace Zalando_Selenium.Unittests;

[TestClass]
public class HelperTests
{
    readonly string _path = ConfigurationManager.AppSettings["PathToUnittestFolder"] + "TestFile.json";

    [TestInitialize]
    public void DeleteContent()
    {
        File.WriteAllText(_path, string.Empty);
    }

    [TestMethod]
    public void Helper_SaveToJson_ArticlesAreCreatedNow_ReturnsExpectedResult()
    {
        // Arrange
        List<Article> articles = new List<Article>()
        {
            new Article { ProductTitle = "Jacket", BrandName = "Testbrand 1", ArticleNumber = "ABCD1234", Price = "CHF 14.00" },
            new Article { ProductTitle = "Hoodie", BrandName = "Testbrand 2", ArticleNumber = "EFGH5678", Price = "CHF 84.50" },
        };
        JsonData jsonData = new();

        // Act
        var result = Helper.SaveToJson(articles, _path);
        jsonData = JsonConvert.DeserializeObject<JsonData>(result);

        // Assert
        Assert.AreEqual(DateTime.Now.ToString(), jsonData.dateTime.ToString());
    }

    [TestMethod]
    public void Helper_SaveToJSON_CheckCountOfArticles_ReturnsExpectedResult()
    {
        // Arrange
        List<Article> articles = new List<Article>()
        {
            new Article { ProductTitle = "Jacket", BrandName = "Testbrand 1", ArticleNumber = "ABCD1234", Price = "CHF 14.00" },
            new Article { ProductTitle = "Hoodie", BrandName = "Testbrand 2", ArticleNumber = "EFGH5678", Price = "CHF 84.50" },
        };
        JsonData jsonData = new();

        // Act
        var result = Helper.SaveToJson(articles, _path);
        jsonData = JsonConvert.DeserializeObject<JsonData>(result);

        // Assert
        Assert.AreEqual(2, jsonData.Articles.Count);
    }

    [TestMethod]
    public void Helper_SaveToJSON_CheckProductTitles_ReturnsExpectedResult()
    {
        // Arrange
        List<Article> articles = new List<Article>()
        {
            new Article { ProductTitle = "Jacket", BrandName = "Testbrand 1", ArticleNumber = "ABCD1234", Price = "CHF 14.00" },
            new Article { ProductTitle = "Hoodie", BrandName = "Testbrand 2", ArticleNumber = "EFGH5678", Price = "CHF 84.50" },
        };
        JsonData jsonData = new();

        // Act
        var result = Helper.SaveToJson(articles, _path);
        jsonData = JsonConvert.DeserializeObject<JsonData>(result);

        // Assert
        for (int i = 0; i < jsonData.Articles.Count; i++)
        {
            Assert.AreEqual(articles[i].ProductTitle, jsonData.Articles[i].ProductTitle);
        }

    }

    [TestMethod]
    public void Helper_SaveToJSON_CheckBrandName_ReturnsExpectedResult()
    {
        // Arrange
        List<Article> articles = new List<Article>()
        {
            new Article { ProductTitle = "Jacket", BrandName = "Testbrand 1", ArticleNumber = "ABCD1234", Price = "CHF 14.00" },
            new Article { ProductTitle = "Hoodie", BrandName = "Testbrand 2", ArticleNumber = "EFGH5678", Price = "CHF 84.50" },
        };
        JsonData jsonData = new();

        // Act
        var result = Helper.SaveToJson(articles, _path);
        jsonData = JsonConvert.DeserializeObject<JsonData>(result);

        // Assert
        for (int i = 0; i < jsonData.Articles.Count; i++)
        {
            Assert.AreEqual(articles[i].BrandName, jsonData.Articles[i].BrandName);
        }

    }

    [TestMethod]
    public void Helper_SaveToJSON_CheckArticleNumber_ReturnsExpectedResult()
    {
        // Arrange
        List<Article> articles = new List<Article>()
        {
            new Article { ProductTitle = "Jacket", BrandName = "Testbrand 1", ArticleNumber = "ABCD1234", Price = "CHF 14.00" },
            new Article { ProductTitle = "Hoodie", BrandName = "Testbrand 2", ArticleNumber = "EFGH5678", Price = "CHF 84.50" },
        };
        JsonData jsonData = new();

        // Act
        var result = Helper.SaveToJson(articles, _path);
        jsonData = JsonConvert.DeserializeObject<JsonData>(result);

        // Assert
        for (int i = 0; i < jsonData.Articles.Count; i++)
        {
            Assert.AreEqual(articles[i].ArticleNumber, jsonData.Articles[i].ArticleNumber);
        }
    }

    [TestMethod]
    public void Helper_SaveToJSON_ArticlesNull_ReturnsExpectedResult()
    {
        // Arrange
        List<Article> articles = null;
        JsonData jsonData = new();

        // Act
        var result = Helper.SaveToJson(articles, _path);
        jsonData = JsonConvert.DeserializeObject<JsonData>(result);

        // Assert
        Assert.IsNull(jsonData.Articles);
    }


    [TestMethod]
    public void Helper_GetJsonDataFromFile_WithEmptyFile_ReturnsExpectedResult()
    {
        // Arrange
        string path = @"C:\temp\UnitTest\GetJsonDataTestFile_0.json";

        //Act
        var result = Helper.GetJsonDataFromFile(path);

        //Assert
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void Helper_GetJsonDataFromFile_With1JsonData_ReturnsExpectedResult()
    {
        // Arrange
        string path = @"C:\temp\UnitTest\GetJsonDataTestFile_1.json";
        DateTime date = DateTime.Parse("2023-01-01");
        Article article1 = new Article { ProductTitle = "Hoodie", BrandName = "Puma", ArticleNumber = "ABCD1234", Price = "CHF 50.00" };
        Article article2 = new Article { ProductTitle = "T-Shirt", BrandName = "Adidas", ArticleNumber = "EFGH1234", Price = "CHF 30.00" };
        Article article3 = new Article { ProductTitle = "Socks", BrandName = "Nike", ArticleNumber = "IJKL1234", Price = "CHF 10.00" };
        List<Article> articles = new List<Article>() { article1, article2, article3 };
        List<JsonData> jsonDatas = new List<JsonData>() { new JsonData() { dateTime = date, Articles = articles } };

        //Act
        var result = Helper.GetJsonDataFromFile(path);

        //Assert
        result.Should().BeEquivalentTo(jsonDatas);
    }

    [TestMethod]
    public void Helper_GetJsonDataFromFile_With3JsonDatas_ReturnsExpectedResult()
    {
        // Arrange
        string path = @"C:\temp\UnitTest\GetJsonDataTestFile_3.json";

        //Act
        var result = Helper.GetJsonDataFromFile(path);

        //Assert
        result.Count.Should().Be(3);
    }

    [TestMethod]
    public void Helper_GetJsonDataFromFile_WithWrongFormat_ThrowsException()
    {
        // Arrange
        string path = @"C:\temp\UnitTest\WrongFormat.json";

        //Act
        Action act = () => Helper.GetJsonDataFromFile(path);

        //Assert
        Assert.ThrowsException<Exception>(act);
    }

    [TestMethod]
    public void Helper_PrintData_ReturnsExpectedResult()
    {
        // Arrange
        DateTime date = DateTime.Parse("2023-01-01");
        Article article1 = new Article { ProductTitle = "Hoodie", BrandName = "Puma", ArticleNumber = "ABCD1234", Price = "CHF 50.00" };
        Article article2 = new Article { ProductTitle = "T-Shirt", BrandName = "Adidas", ArticleNumber = "EFGH1234", Price = "CHF 30.00" };

        List<Article> articles = new List<Article>() { article1, article2 };

        List<JsonData> jsonDatas = new List<JsonData>() { new JsonData() { dateTime = date, Articles = articles } };

        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        var expected = @"----
Date: 01.01.2023 00:00:00

Articles: 
Producttitle: Hoodie
Brandname: Puma
Articlelnumber: ABCD1234
Price: CHF 50.00
Producttitle: T-Shirt
Brandname: Adidas
Articlelnumber: EFGH1234
Price: CHF 30.00
----

";

        // Act
        Helper.PrintDataForDate(date, jsonDatas);

        // Assert
        Assert.AreEqual(expected, stringWriter.ToString());
    }

}
