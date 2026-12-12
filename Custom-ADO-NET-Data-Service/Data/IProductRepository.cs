using System.Data;
using CustomAdoNetDataService.Models;
namespace CustomAdoNetDataService.Data;
public interface IProductRepository {
 Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct);
 Task<Product?> GetByIdAsync(int id, CancellationToken ct);
 Task<DataSet> GetProductsDataSetAsync(CancellationToken ct);
 Task<int> CreateAsync(ProductRequest request, CancellationToken ct);
 Task<bool> UpdateAsync(int id, ProductRequest request, CancellationToken ct);
 Task<bool> DeleteAsync(int id, CancellationToken ct);
 Task<int> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct);
}