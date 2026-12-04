# StallChoice

StallChoice helps pop-up vendors compare NOAA forecasts and plan what to sell in Morgantown, WV or College Park, MD. Coffee carts, bakeries and artisan stalls receive different recommendations. A plan stores the chosen forecast, offer, number of units, price, cost and prep notes.

## Run in Visual Studio 2022

1. Extract the ZIP. Open **StallChoice.sln** inside the **StallChoice** folder.
2. Use Visual Studio 2022 version 17.8 or later with the **ASP.NET and web development** workload and .NET 8 targeting support. Allow NuGet to restore packages on the first build.
3. Select **StallChoice** in the launch dropdown and press **Ctrl+F5**. The browser opens at **http://localhost:5195**.
4. Entity Framework Core applies the included migration on startup. It creates **App_Data/stallchoice.db** and seeds 18 weather-specific offers. Saved plans persist across restarts. In VS Code or a shell in the same folder, use `dotnet run --project StallChoice.csproj`.

## Demonstrate the assignment

1. On the home page select **Morgantown, WV** and **Bakery stall**, check **Use an archived forecast**, then click **Get recommendation**. Choose **Dec 3** and **Dec 4** in turn and click **Show day** to compare them. A 60% chance of precipitation on Dec 4 changes the bakery recommendation from mix-and-match pastry bags to rainy-day pickup boxes.
2. On Dec 4, click **Create plan**. Name the plan **Riverfront bakery**, enter **30** units, **5.00** for price and **2.00** for cost. Add **blue crates** to the prep notes and save. **Plan details** shows $90 estimated gross profit and a preorder target of 12 boxes to cover the $60 batch cost.
3. Click **Saved plans**. Search **blue crates** and click the plan name to read it. Click **Edit plan**, change expected units to **40**, then save. Estimated gross profit becomes **$120**.
4. Click **Delete plan** to open the confirmation page. Choose **Keep plan** to return or **Delete plan** to remove it.
5. For a fresh forecast, click **Planner**, choose a market and stall type, leave the archive box unchecked, and select **Get recommendation**. If the grid API fails, the app tries NOAA’s National Digital Forecast Database. If both feeds fail, the planner uses any remaining dates from the newest saved forecast and displays its issue time. Once those dates expire, the planner offers a retry or the separate classroom archive.

## Project layout

The solution uses ASP.NET Core MVC with Razor views, a forecast service and a SQLite database managed by Entity Framework Core.

| Folder | StallChoice implementation |
| --- | --- |
| Controllers | HomeController handles navigation. MarketPlanController implements search, create, details, edit and delete. RecommendationController coordinates weather lookup, offer selection and the results page. |
| Data | StallChoiceDbContext maps market plans and vendor offers. The JSON file holds dated NOAA forecasts for the classroom demonstration. |
| Migrations | An initial EF Core migration creates the tables, builds indexes and seeds the offer catalog. The model snapshot records this schema. |
| Models | MarketPlan, VendorOffer, market forecast data, form models and RecommendationViewModel. |
| Services | INOAAWeatherService and NOAAWeatherService retrieve forecasts. IMarketRecommendationService and MarketRecommendationService match conditions to a seeded offer. ForecastTicket preserves the exact forecast shown before saving. |
| Views | MarketPlan has separate Index, Create, Details, Edit and Delete pages. Recommendation has Index and Results. Home and Shared contain the home, privacy, error and layout views. |
| wwwroot | Local CSS and the unit-based profit calculator. CRUD and search use server-rendered MVC pages. |

## Forecast and business rules

The secondary feed uses NOAA’s 12-hour [NDFD XML service](https://digital.weather.gov/xml/rest.php). The planner matches daytime highs, precipitation and weather summaries by date. Successful forecasts are saved under App_Data. Data/saved-forecasts.json includes dated NWS snapshots for offline first runs. Each entry links to its source.

The app requests the NOAA National Weather Service point lookup, then follows the forecast URL for that grid cell. It uses unexpired daytime periods, shows the local market date, and caches a successful live response for 15 minutes. Unreported precipitation or wind stays unreported. Each saved plan retains the forecast, its origin and issue time.

Rules run in order. Disruptive conditions favor indoor pickup. A precipitation probability of at least 50% favors covered pickup. Wind reaching 20 mph favors quick collection. A high of at least 75°F or at most 55°F selects a warm- or cool-weather product. Other days get a browsing offer. Each rule selects a different product for each stall type.

Estimated gross profit = expected units sold × (unit sale price − unit cost). This assumes all expected units sell and excludes fees and overhead.

[NOAA / NWS API documentation](https://www.weather.gov/documentation/services-web-api) · [Morgantown source forecast page](https://forecast.weather.gov/MapClick.php?lat=39.63&lon=-79.96) · [College Park source forecast page](https://forecast.weather.gov/MapClick.php?lat=38.9963&lon=-76.9356)

The saved Morgantown example was issued November 28, 2026 at 5:26 a.m. EST. The College Park example was issued November 23, 2026 at 1:22 a.m. EST. The public forecast pages update over time.

