# Wikipedia UI vs API Comparison

This project validates the **"Debugging features"** section from the Playwright Wikipedia article.

The section is extracted from:

- The Wikipedia UI using Playwright and the Page Object Model (POM)
- The MediaWiki Parse API

Both texts are normalized, unique words are counted, and the results are compared.

## Technologies

- .NET 8
- C#
- Playwright
- NUnit
- HtmlAgilityPack
- Newtonsoft.Json
- ExtentReports
- Microsoft Dependency Injection

## Project Organization

The test project is located in the `WikiComparison.Tests` folder.

### Api

Contains the MediaWiki API client responsible for retrieving and parsing the section content from Wikipedia.

### Base

Contains common test setup and teardown logic, including browser initialization and cleanup.

### Infrastructure

Contains Dependency Injection configuration.

### Pages

Contains the Page Object Model implementation used for interacting with the Wikipedia UI.

### Reports

Contains ExtentReports configuration used to generate HTML test reports.

### Services

Contains reusable business logic such as text normalization and unique word counting.

### Tests

Contains the automated test scenarios.

### Utilities

Contains logging functionality.

## Getting the Project

Clone the repository:

```bash
git clone https://github.com/YlberPllana/Wikipedia-UI-vs-API-Comparison.git
```

Navigate to the repository folder

```bash
cd Wikipedia-UI-vs-API-Comparison
```

Restore dependencies:

```bash
dotnet restore
```

Install Playwright browsers:

```bash
playwright install
```

## Running Tests

Run all tests:

```bash
dotnet test
```

## Logs

Execution logs are generated automatically and can be found under:

```text
WikiComparison.Tests/bin/Debug/net8.0/Logs
```

## HTML Reports

ExtentReports HTML reports are generated automatically and can be found under:

```text
WikiComparison.Tests/bin/Debug/net8.0/Reports
```