using System.Data;
using CustomAdoNetDataService.Models;
using Microsoft.Data.SqlClient;
namespace CustomAdoNetDataService.Data;
public sealed class ProductRepository : IProductRepository {
 private readonly string _cs;
 public ProductRepository(IConfiguration config) => _cs = config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Missing connection string.");
 public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct) {
  const string sql = "SELECT ProductId,Name,Price,StockQuantity FROM dbo.Products ORDER BY ProductId";
  var result = new List<Product>();
  await using var con = new SqlConnection(_cs);
  await using var cmd = new SqlCommand(sql, con);
  await con.OpenAsync(ct);
  await using var reader = await cmd.ExecuteReaderAsync(ct);
  while (await reader.ReadAsync(ct)) result.Add(Map(reader));
  return result;
 }
 public async Task<Product?> GetByIdAsync(int id, CancellationToken ct) {
  const string sql = "SELECT ProductId,Name,Price,StockQuantity FROM dbo.Products WHERE ProductId=@id";
  await using var con = new SqlConnection(_cs);
  await using var cmd = new SqlCommand(sql, con);
  cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
  await con.OpenAsync(ct);
  await using var reader = await cmd.ExecuteReaderAsync(ct);
  return await reader.ReadAsync(ct) ? Map(reader) : null;
 }
 public async Task<DataSet> GetProductsDataSetAsync(CancellationToken ct) {
  var ds = new DataSet("Products");
  await using var con = new SqlConnection(_cs);
  await using var cmd = new SqlCommand("SELECT ProductId,Name,Price,StockQuantity FROM dbo.Products ORDER BY ProductId", con);
  using var adapter = new SqlDataAdapter(cmd);
  await con.OpenAsync(ct);
  ct.ThrowIfCancellationRequested();
  adapter.Fill(ds, "Products");
  return ds;
 }
 public async Task<int> CreateAsync(ProductRequest r, CancellationToken ct) {
  const string sql = "INSERT dbo.Products(Name,Price,StockQuantity) OUTPUT INSERTED.ProductId VALUES(@name,@price,@stock)";
  await using var con = new SqlConnection(_cs); await using var cmd = new SqlCommand(sql, con);
  AddParams(cmd,r); await con.OpenAsync(ct);
  return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
 }
 public async Task<bool> UpdateAsync(int id, ProductRequest r, CancellationToken ct) {
  const string sql = "UPDATE dbo.Products SET Name=@name,Price=@price,StockQuantity=@stock WHERE ProductId=@id";
  await using var con = new SqlConnection(_cs); await using var cmd = new SqlCommand(sql, con);
  AddParams(cmd,r); cmd.Parameters.Add("@id",SqlDbType.Int).Value=id; await con.OpenAsync(ct);
  return await cmd.ExecuteNonQueryAsync(ct)>0;
 }
 public async Task<bool> DeleteAsync(int id, CancellationToken ct) {
  await using var con = new SqlConnection(_cs);
  await using var cmd = new SqlCommand("DELETE dbo.Products WHERE ProductId=@id",con);
  cmd.Parameters.Add("@id",SqlDbType.Int).Value=id; await con.OpenAsync(ct);
  return await cmd.ExecuteNonQueryAsync(ct)>0;
 }
 public async Task<int> CreateOrderAsync(CreateOrderRequest r, CancellationToken ct) {
  const string insertOrder = "INSERT dbo.Orders(CreatedUtc) OUTPUT INSERTED.OrderId VALUES(SYSUTCDATETIME())";
  const string insertLine = @"INSERT dbo.OrderItems(OrderId,ProductId,Quantity,UnitPrice)
SELECT @orderId,ProductId,@qty,Price FROM dbo.Products WHERE ProductId=@productId AND StockQuantity>=@qty;
IF @@ROWCOUNT=0 THROW 50001,'Product not found or insufficient stock.',1;
UPDATE dbo.Products SET StockQuantity=StockQuantity-@qty WHERE ProductId=@productId;";
  await using var con = new SqlConnection(_cs); await con.OpenAsync(ct);
  await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
  try {
   int orderId;
   await using(var cmd=new SqlCommand(insertOrder,con,tx)) orderId=Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
   foreach(var line in r.Items) {
    await using var cmd=new SqlCommand(insertLine,con,tx);
    cmd.Parameters.Add("@orderId",SqlDbType.Int).Value=orderId;
    cmd.Parameters.Add("@productId",SqlDbType.Int).Value=line.ProductId;
    cmd.Parameters.Add("@qty",SqlDbType.Int).Value=line.Quantity;
    await cmd.ExecuteNonQueryAsync(ct);
   }
   await tx.CommitAsync(ct); return orderId;
  } catch { await tx.RollbackAsync(CancellationToken.None); throw; }
 }
 private static void AddParams(SqlCommand c, ProductRequest r) {
  c.Parameters.Add("@name",SqlDbType.NVarChar,120).Value=r.Name;
  var p=c.Parameters.Add("@price",SqlDbType.Decimal); p.Precision=18; p.Scale=2; p.Value=r.Price;
  c.Parameters.Add("@stock",SqlDbType.Int).Value=r.StockQuantity;
 }
 private static Product Map(SqlDataReader r) => new() {
  ProductId=r.GetInt32(0), Name=r.GetString(1), Price=r.GetDecimal(2), StockQuantity=r.GetInt32(3)
 };
}