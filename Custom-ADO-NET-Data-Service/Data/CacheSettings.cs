namespace CustomAdoNetDataService.Data;
public sealed class CacheSettings {
 public int ProductListExpirationSeconds { get; set; } = 60;
 public int ProductExpirationSeconds { get; set; } = 60;
}