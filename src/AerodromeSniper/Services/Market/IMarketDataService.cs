// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using AerodromeSniper.Models;

namespace AerodromeSniper.Services.Market;

public interface IMarketDataService
{
    Task<IReadOnlyList<PoolInfo>> GetNewPoolsAsync(CancellationToken ct = default);
    Task<decimal?> GetTokenPriceUsdAsync(string tokenAddress, CancellationToken ct = default);
}
