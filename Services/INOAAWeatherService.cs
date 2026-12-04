using StallChoice.Models;

namespace StallChoice.Services;

public interface INOAAWeatherService
{
    Task<(Outlook Forecast, bool LiveUnavailable)> GetAsync(Market market, bool archiveOnly, CancellationToken token);
}
