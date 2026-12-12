using System.ComponentModel.DataAnnotations;
namespace CustomAdoNetDataService.Models;
public sealed class ProductRequest {
 [Required, StringLength(120, MinimumLength=1)] public string Name { get; set; } = "";
 [Range(typeof(decimal), "0.01", "999999999")] public decimal Price { get; set; }
 [Range(0, int.MaxValue)] public int StockQuantity { get; set; }
}
public sealed class CreateOrderRequest {
 [Required, MinLength(1)] public List<OrderLineRequest> Items { get; set; } = [];
}
public sealed class OrderLineRequest {
 [Range(1, int.MaxValue)] public int ProductId { get; set; }
 [Range(1, 100000)] public int Quantity { get; set; }
}