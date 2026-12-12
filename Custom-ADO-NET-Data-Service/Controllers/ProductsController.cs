using System.Data;
using CustomAdoNetDataService.Data;
using CustomAdoNetDataService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
namespace CustomAdoNetDataService.Controllers;
[ApiController, Route("api/[controller]")]
public sealed class ProductsController : ControllerBase {
 private readonly IProductRepository _repo; private readonly IMemoryCache _cache; private readonly CacheSettings _settings;
 public ProductsController(IProductRepository repo, IMemoryCache cache, IOptions<CacheSettings> settings) { _repo=repo; _cache=cache; _settings=settings.Value; }
 [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) {
  if(!_cache.TryGetValue("products:all",out IReadOnlyList<Product>? products)) {
   products=await _repo.GetAllAsync(ct);
   _cache.Set("products:all",products,TimeSpan.FromSeconds(Math.Max(1,_settings.ProductListExpirationSeconds)));
  } return Ok(products);
 }
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id,CancellationToken ct) {
  var key=$"products:{id}";
  if(!_cache.TryGetValue(key,out Product? product)) {
   product=await _repo.GetByIdAsync(id,ct); if(product is null)return NotFound();
   _cache.Set(key,product,TimeSpan.FromSeconds(Math.Max(1,_settings.ProductExpirationSeconds)));
  } return Ok(product);
 }
 [HttpGet("disconnected")] public async Task<IActionResult> Disconnected(CancellationToken ct) {
  DataSet ds=await _repo.GetProductsDataSetAsync(ct); var t=ds.Tables["Products"]!;
  var rows=t.AsEnumerable().Select(x=>new Product { ProductId=x.Field<int>("ProductId"),Name=x.Field<string>("Name")!,Price=x.Field<decimal>("Price"),StockQuantity=x.Field<int>("StockQuantity") });
  return Ok(rows);
 }
 [HttpPost] public async Task<IActionResult> Create(ProductRequest request,CancellationToken ct) {
  int id=await _repo.CreateAsync(request,ct); ClearCache();
  return CreatedAtAction(nameof(Get),new{id},await _repo.GetByIdAsync(id,ct));
 }
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,ProductRequest request,CancellationToken ct) {
  if(!await _repo.UpdateAsync(id,request,ct))return NotFound(); ClearCache(id); return NoContent();
 }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id,CancellationToken ct) {
  if(!await _repo.DeleteAsync(id,ct))return NotFound(); ClearCache(id); return NoContent();
 }
 private void ClearCache(int? id=null) { _cache.Remove("products:all"); if(id.HasValue)_cache.Remove($"products:{id.Value}"); }
}