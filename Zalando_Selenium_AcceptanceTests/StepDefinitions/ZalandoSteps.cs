namespace Gibz.SeleniumIntroduction.AcceptanceTests.StepDefinitions;

[Binding]
public class ZalandoSteps
{
    List<Article> articles = new();
    List<JsonData> dataList = new();
    List<JsonData> jsonDatas = new();
    readonly string path = @"C:\temp\UnitTest\AcceptanceTestFile.json";

    /// <summary>
    /// Before every test run clear the testfile
    /// </summary>
    [BeforeScenario]
    public void Setup()
    {
        File.WriteAllText(path, string.Empty);
    }

    [Given(@"I have scraped the three newest products from the Zalando website")]
    public void GivenIHaveScrapedTheThreeNewestProductsFromTheZalandoWebsite()
    {
        articles = Scraper.Scrape_Zalando();
    }

    [When(@"I save the information to a JSON file")]
    public void WhenISaveTheInformationToAJSONFile()
    {
        Helper.SaveToJson(articles, path);
    }

    [When(@"I read out the information from the JSON File")]
    public void WhenIReadOutTheInformationFromTheJSONFile()
    {
        jsonDatas = Helper.GetJsonDataFromFile(path);        
    }

    [Then(@"the JSON file should contain the information about the three newest products")]
    public void ThenTheJSONFileShouldContainTheInformationAboutTheThreeNewestProducts()
    {
        dataList = Helper.GetJsonDataFromFile(path);
        foreach (var data in dataList)
        {
            Assert.Contains(data.Articles, x => articles.Any(y => y.ArticleNumber == x.ArticleNumber));
        }
    }

    [Then(@"the information from the scraped products will be printed on the console")]
    public void ThenTheInformationFromTheScrapedProductsWillBePrintedOnTheConsole()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        Helper.PrintDataForDate(DateTime.Now.Date, jsonDatas);

        var expected = @$"----
Date: {jsonDatas[0].dateTime:G}

Articles: 
Producttitle: {jsonDatas[0].Articles[0].ProductTitle}
Brandname: {jsonDatas[0].Articles[0].BrandName}
Articlelnumber: {jsonDatas[0].Articles[0].ArticleNumber}
Price: {jsonDatas[0].Articles[0].Price}
Producttitle: {jsonDatas[0].Articles[1].ProductTitle}
Brandname: {jsonDatas[0].Articles[1].BrandName}
Articlelnumber: {jsonDatas[0].Articles[1].ArticleNumber}
Price: {jsonDatas[0].Articles[1].Price}
Producttitle: {jsonDatas[0].Articles[2].ProductTitle}
Brandname: {jsonDatas[0].Articles[2].BrandName}
Articlelnumber: {jsonDatas[0].Articles[2].ArticleNumber}
Price: {jsonDatas[0].Articles[2].Price}
----

";
        Assert.Equal(expected, stringWriter.ToString());
    }

}
