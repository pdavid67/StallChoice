using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using StallChoice.Models;

namespace StallChoice.Services;

// Carry the exact forecast the vendor viewed through the create form, even if NOAA updates it.
public sealed class ForecastTicket(IDataProtectionProvider provider)
{
    private readonly IDataProtector protector = provider.CreateProtector("StallChoice.Forecast.v1");
    public string Issue(PlanOrigin origin) => protector.Protect(JsonSerializer.Serialize(origin));
    public PlanOrigin? Read(string? ticket)
    {
        if (string.IsNullOrEmpty(ticket) || ticket.Length > 8000) return null;
        try { return JsonSerializer.Deserialize<PlanOrigin>(protector.Unprotect(ticket)); }
        catch (CryptographicException) { return null; }
        catch (JsonException) { return null; }
    }
}
