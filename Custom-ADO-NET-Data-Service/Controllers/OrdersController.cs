using CustomAdoNetDataService.Data;
using CustomAdoNetDataService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace CustomAdoNetDataService.Controllers;
[ApiController, Route("api/[controller]")]
public sealed class OrdersController : ControllerBase {
 private readonly IProductRepository _repo;
 public OrdersController(IProductRepository repo)=>_repo=repo;
 [HttpPost] public async Task<IActionResult> Create(CreateOrderRequest request,CancellationToken ct) {
  try { int id=await _repo.CreateOrderAsync(request,ct); return Created($"/api/orders/{id}",new{orderId=id,message="Order created"}); }
  catch(SqlException ex) when(ex.Number==50001) { return Conflict(new{error=ex.Message}); }
 }
}