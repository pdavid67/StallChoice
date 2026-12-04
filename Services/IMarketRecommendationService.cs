using StallChoice.Models;
namespace StallChoice.Services;

public interface IMarketRecommendationService
{
    Task<(string Offer, string Reason)> RecommendAsync(MarketDay day, string stall, CancellationToken token);
}
