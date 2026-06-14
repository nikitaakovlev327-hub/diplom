using Domain.Stock;

namespace Domain.Services.Stock;

public interface IStockBalancesRepository
{
    Task<List<StockBalance>> GetAllAsync();

    Task<Guid> CreateOrUpdateAsync(StockBalanceBlank blank);

    Task SoftDeleteAsync(Guid id);
}
