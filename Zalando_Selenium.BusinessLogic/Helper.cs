namespace Zalando_Selenium;
public static class Helper
{
    /// <summary>
    /// stores a given list of articles in json format in a file 
    /// </summary>
    /// <param name="articles"></param>
    /// <param name="path"></param>
    /// <returns>the json string which will be saved in the file</returns>
    public static string SaveToJson(List<Article> articles, string path)
    {
        // Create a new JsonData object with the current date and time and the list of articles
        JsonData newData = new JsonData()
        {
            dateTime = DateTime.Now,
            Articles = articles
        };

        string json = "";
        string existingJsonString = File.ReadAllText(path);

        List<JsonData> existingData = new List<JsonData>();

        if (!string.IsNullOrEmpty(existingJsonString))
        {
            // Check if the JSON string is an array or a single object
            if (existingJsonString.StartsWith("["))
            {
                // Deserialize the JSON string into a list of JsonData objects
                existingData.AddRange(JsonConvert.DeserializeObject<List<JsonData>>(existingJsonString));
            }
            else
            {
                // Deserialize the JSON string into a single JsonData object
                JsonData data = JsonConvert.DeserializeObject<JsonData>(existingJsonString);
                existingData.Add(data);
            }
        }

        // If the existing data is not null, add a new element to it with the current date and the list of articles
        if (existingData.Count >= 1)
        {
            List<JsonData> datarows = new List<JsonData>() { };
            datarows.AddRange(existingData);
            datarows.Add(newData);
            // Serialize the JSON string from a list of JsonData objects
            json = JsonConvert.SerializeObject(datarows, Formatting.Indented);
        }
        else
        {
            // Serialize the JSON string from a single JsonData object
            json = JsonConvert.SerializeObject(newData, Formatting.Indented);
        }

        // Write the JSON string to the file
        File.WriteAllText(path, json);

        return json;
    }

    /// <summary>
    /// Reads out and deserializes 
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static List<JsonData> GetJsonDataFromFile(string path)
    {
        try
        {
            string jsonFile = File.ReadAllText(path);
            if (!string.IsNullOrEmpty(jsonFile))
            {
                if (jsonFile.StartsWith("["))
                {
                    return JsonConvert.DeserializeObject<List<JsonData>>(jsonFile);
                }
                else
                {
                    return new List<JsonData>() { JsonConvert.DeserializeObject<JsonData>(jsonFile) };
                }
            };
            return new List<JsonData>() { };
        }
        catch (Exception ex)
        {
            throw new Exception("JSON file was not in correct format");
        }

    }

    public static void PrintDataForDate(DateTime date, List<JsonData> dataList)
    {
        // Read the JSON file and deserialize it into a list of objects
        bool found = false;

        foreach (JsonData data in dataList)
        {
            if (data.dateTime.Year == date.Year && data.dateTime.Month == date.Month && data.dateTime.Day == date.Day)
            {
                Console.WriteLine("----");
                Console.WriteLine("Date: " + data.dateTime.ToString("G"));
                Console.WriteLine();
                Console.WriteLine("Articles: ");
                foreach (Article article in data.Articles)
                {
                    Console.WriteLine("Producttitle: " + article.ProductTitle);
                    Console.WriteLine("Brandname: " + article.BrandName);
                    Console.WriteLine("Articlelnumber: " + article.ArticleNumber);
                    Console.WriteLine("Price: " + article.Price);
                }
                Console.WriteLine("----");
                Console.WriteLine();
                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("No data found for this date.");
        }
    }
}