string title = @"  ______     _                 _          _____                                
 |___  /    | |               | |        / ____|                               
    / / __ _| | __ _ _ __   __| | ___   | (___   ___ _ __ __ _ _ __   ___ _ __ 
   / / / _` | |/ _` | '_ \ / _` |/ _ \   \___ \ / __| '__/ _` | '_ \ / _ \ '__|
  / /_| (_| | | (_| | | | | (_| | (_) |  ____) | (__| | | (_| | |_) |  __/ |   
 /_____\__,_|_|\__,_|_| |_|\__,_|\___/  |_____/ \___|_|  \__,_| .__/ \___|_|   
                                                              | |              
                                                              |_|             ";
string subtitle = @"  __  __         _       _             _       _           _                   _   ___                  _ 
 |  \/  |__ _ __| |___  | |__ _  _    /_\  _ _(_)__ _ _ _ (_)___  __ _ _ _  __| | | _ \__ _ ___ __ __ _| |
 | |\/| / _` / _` / -_) | '_ \ || |  / _ \| '_| / _` | ' \| (_-< / _` | ' \/ _` | |  _/ _` (_-</ _/ _` | |
 |_|  |_\__,_\__,_\___| |_.__/\_, | /_/ \_\_|_/ \__,_|_||_|_/__/ \__,_|_||_\__,_| |_| \__,_/__/\__\__,_|_|
                              |__/          |__/                                                          ";
string command;
string path = @"C:\temp\File.json";

CreateFile(path);
ShowNavigation(title, subtitle);

do
{
    command = Console.ReadLine();
    if (command == "?")
    {
        ShowNavigation(title, subtitle);
    }
    else
    {
        switch (command)
        {
            case "1":
                {
                    Console.WriteLine("Zalando Scraper chosen.");
                    List<Article> articles = Scraper.Scrape_Zalando();
                    Helper.SaveToJson(articles, path);
                    Console.WriteLine("Done.");
                }
                break;
            case "2":
                {
                    Console.WriteLine("Dataprinter chosen.");
                    Console.Write("Please enter the date you want the data from: (yyyy-mm-dd) ");
                    DateTime date = new DateTime();
                    try
                    {
                        date = DateTime.Parse(Console.ReadLine());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Invalid date format.");
                        break;
                    }
                    Helper.PrintDataForDate(date, Helper.GetJsonDataFromFile(path));
                }
                break;
            default:
                Console.WriteLine("Invalid command.");
                break;
        }
        Console.WriteLine("---------------------------------------");
    }
}

while (command != "3");
{
    Environment.Exit(0);
};

static void ShowNavigation(string title, string subtitle)
{
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.Clear();
    Console.WriteLine(title);
    Console.WriteLine();
    Console.WriteLine(subtitle);
    Console.WriteLine();
    Console.WriteLine("Please enter a command number and press enter.");
    Console.WriteLine("Available commands:");
    Console.WriteLine("1: Scrape data from Zalando");
    Console.WriteLine("2: Print out data for a given date");
    Console.WriteLine("3: Exit");
    Console.WriteLine("?: Help");
    Console.WriteLine();
}


// Checks if a file from a given path already exists and if it does not it will create the directory and the file
static void CreateFile(string path)
{
    if (File.Exists(path))
    {
        return;
    }
    else
    {
        string dir = "";
        for (int i = 0; i < path.Split(@"\").Length - 1; i++) { dir = dir + path.Split(@"\")[i] + @"\"; }
        dir = dir.Remove(dir.Length - 1);
        if (Directory.Exists(dir))
        {
            using FileStream fs = File.Create(path);
        }
        else
        {
            Directory.CreateDirectory(dir);
            using FileStream fs = File.Create(path);
        };
    }
}


