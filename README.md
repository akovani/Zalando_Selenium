# Zalando_Selenium

A .NET console application that uses Selenium to scrape the top N men's articles on zalando.ch and write each product's name, brand, price and article number into a JSON file, ordered by date. This repository demonstrates automated browser-driven scraping with a focus on reliability, repeatability and clear output for downstream use.

## Table of contents

- [Features](#features)
- [Quickstart](#quickstart)
- [Prerequisites](#prerequisites)
- [Recommended NuGet packages](#recommended-nuget-packages)
- [Installation](#installation)
- [Configuration](#configuration)
- [Usage examples](#usage-examples)
- [Output format (sample)](#output-format-sample)
- [Implementation overview](#implementation-overview)
- [Suggested Product model (C#)](#suggested-product-model-c)
- [Selectors and resilience](#selectors-and-resilience)
- [Project structure (recommended)](#project-structure-recommended)
- [Testing](#testing)
- [CI / GitHub Actions example](#ci--github-actions-example)
- [Troubleshooting & tips](#troubleshooting--tips)
- [Security considerations](#security-considerations)
- [Docker (optional)](#docker-optional)
- [Roadmap / TODO ideas](#roadmap--todo-ideas)
- [Contributing](#contributing)
- [License](#license)
- [Contact / Author](#contact--author)

## Features

- Uses Selenium WebDriver to navigate zalando.ch and collect product data.
- Extracts product name, brand, price and article number.
- Outputs a compact, human- and machine-readable JSON file, ordered by product date.
- Configurable: number of top items, headless mode, output path, and target URL.
- Designed for reliability: explicit waits, controlled pacing, and error handling suggestions.

## Quickstart

1. Install .NET SDK 6.0+ (or your project target).
2. Clone the repo:
   ```
   git clone https://github.com/akovani/Zalando_Selenium.git
   ```
3. Change directory and restore:
   ```
   cd Zalando_Selenium
   dotnet restore
   ```
4. Run in headless mode and save output:
   ```
   dotnet run -- --count 3 --headless true --output ./top3_men.json
   ```

## Prerequisites

- .NET SDK (6.0 or later recommended). Adjust commands if your project targets a different runtime.
- Chrome or Chromium installed (or another supported browser).
- A Selenium WebDriver that matches your browser version:
  - Prefer using a driver manager library (e.g., WebDriverManager for .NET) to automatically download matching drivers.
  - Alternatively install chromedriver and ensure it is on PATH.

## Recommended NuGet packages (examples)

- Selenium.WebDriver
- Selenium.Support
- WebDriverManager (Optional — auto-manages driver binaries)
- Newtonsoft.Json or System.Text.Json
- (Optional) Serilog or Microsoft.Extensions.Logging for structured logging

## Installation

1. Ensure .NET SDK is installed and on your PATH.
2. Restore dependencies:
   ```
   dotnet restore
   ```
3. Build the app:
   ```
   dotnet build --configuration Release
   ```

## Configuration

This app should expose configurable options (via CLI args, environment variables, or an appsettings.json). Typical options:

- url: root URL to scrape (default: https://www.zalando.ch/men/)
- count: number of top items to collect (default: 3)
- headless: boolean flag to run browser headless (default: true)
- browser: "chrome" | "firefox" etc. (default: chrome)
- output: output JSON file path (default: ./output.json)
- delayMs: min delay between requests to avoid rate limits
- timeoutSeconds: WebDriver explicit wait timeout
- userAgent: override user agent when needed

Example appsettings.json:
```json
{
  "Scraper": {
    "Url": "https://www.zalando.ch/men/",
    "Count": 3,
    "Headless": true,
    "Browser": "chrome",
    "OutputPath": "top3_men.json",
    "TimeoutSeconds": 15
  }
}
```

## Usage examples

- Default run (reads defaults / appsettings):
  ```
  dotnet run
  ```

- Explicit arguments:
  ```
  dotnet run -- --url "https://www.zalando.ch/men/" --count 3 --headless true --output ./top3_men.json
  ```

- Build and run published exe:
  ```
  dotnet publish -c Release -r win-x64 --self-contained false
  ./bin/Release/net6.0/win-x64/publish/Zalando_Selenium.exe --count 3
  ```

## Output format (sample)

The app produces an array of product objects ordered by date (newest first by default). Example:
```json
[
  {
    "productName": "Classic Bomber Jacket",
    "brand": "BrandName",
    "price": "CHF 129.95",
    "articleNumber": "1234567890",
    "productUrl": "https://www.zalando.ch/...",
    "scrapedAt": "2025-11-06T18:58:00Z",
    "releaseDate": "2025-11-05"
  },
  {
    "productName": "Slim Fit Jeans",
    "brand": "AnotherBrand",
    "price": "CHF 79.90",
    "articleNumber": "0987654321",
    "productUrl": "https://www.zalando.ch/...",
    "scrapedAt": "2025-11-06T18:58:02Z",
    "releaseDate": "2025-11-04"
  }
]
```

Notes:
- If a product listing does not expose an explicit release date, consider using the scrapedAt timestamp or setting releaseDate to null. The repository sorts by date — ensure your scraping logic extracts a date field or uses scraped timestamp consistently.

## Implementation overview (developer notes)

- Browser initialization: central BrowserFactory creates the WebDriver instance based on configuration (supports headless).
- Navigation & waiting: use explicit waits (WebDriverWait) for element visibility and stability.
- Extraction: a ZalandoScraper class contains selectors and parsing logic. Keep selectors in one place so updates are localized when the site changes.
- Output: write output JSON with a stable model (Product model) and use either System.Text.Json or Newtonsoft.Json for serialization with deterministic property ordering.
- Error handling: wrap network/browser actions with try/catch, implement retry/backoff on transient failures, and use a finalizer to dispose the WebDriver.

## Suggested Product model (C#)

```csharp
public class Product
{
    public string ProductName { get; set; }
    public string Brand { get; set; }
    public string Price { get; set; }
    public string ArticleNumber { get; set; }
    public string ProductUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public DateTime ScrapedAt { get; set; }
}
```

## Selectors and resilience

- Put selectors into constants or a small map so they are easy to change when Zalando updates their layout.
- Prefer selecting elements by data-attributes or semantic classes if available. If selectors are fragile, add fallback selectors or multiple selector attempts.
- Use explicit waits (element exists, clickable, text present) rather than Thread.Sleep to improve reliability.

## Project structure (recommended)

```
src/
  Zalando.Selenium/   # main console app
    Program.cs
    ZalandoScraper.cs
    BrowserFactory.cs
    Models/
      Product.cs
    Services/
      JsonWriterService.cs
    Utilities/
      WaitHelpers.cs
tests/
  Zalando.Selenium.Tests/  # unit/integration tests
docs/
.github/workflows/   # CI config
```

## Testing

Unit tests:
- Extractor logic should be covered with unit tests using saved HTML fragments to ensure parsing robustness without requiring a live browser.

Integration tests:
- CI can spin a headless Chrome to run an end-to-end check (be careful with external site dependence). Example run:
  ```
  dotnet test
  ```

## CI / GitHub Actions example

Example workflow to build & test:
```yaml
name: CI
on: [push, pull_request]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '7.0.x' # adjust as needed
      - name: Restore
        run: dotnet restore
      - name: Build
        run: dotnet build --no-restore -c Release
      - name: Test
        run: dotnet test --no-build --verbosity normal
```

## Troubleshooting & tips

- Driver version mismatch: Use a driver manager library or ensure chromedriver matches the installed Chrome version.
- Selectors broken after site change: Keep selectors centralized so they can be updated quickly. Save sample HTML for regression tests.
- IP blocking / rate limits: Add randomized but conservative delays between page hits; respect robots.txt and legal constraints. Consider running with a user session or API if available.
- Headless differences: Some websites behave differently in headless mode. If results differ, try running non-headless and inspect elements manually.
- Captchas: If you encounter CAPTCHAs, automated scraping may not be appropriate — consider official APIs or partnership.

## Security considerations

- Do not commit credentials or driver binaries to the repository.
- If proxies or API keys are required, load them from environment variables or secure vaults.
- Respect website terms of service and legal constraints for scraping.

## Docker (optional)

A Dockerfile can help run the scraper in a consistent environment. Use a base image with the desired .NET runtime and include a matching Chrome + chromedriver installation for headless scraping.

## Roadmap / TODO ideas

- Add a config-driven selector map for multiple languages / country sites.
- Add retry policy with exponential backoff for flaky navigation.
- Add parallel scraping safely with rate limiting and concurrency controls.
- Add a Docker image and publish to a registry for reproducible runs.
- Add unit tests for all parsers and CI integration for an end-to-end smoke test.

## Contributing

- Fork the repo, create a branch named feat/your-feature, add tests, and open a PR with a clear description of changes.
- Add or update README/docs for any new configuration or behavior.

## License

MIT License.

## Contact / Author

akovani — feel free to open an issue or a PR with corrections or improvements.

Pascall — feel free to open an issue or a PR with corrections or improvements.

