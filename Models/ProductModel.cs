using Microsoft.Extensions.VectorData;

namespace CoffeeShop.Models;

public class ProductModel
{
    [VectorStoreKey] public int Id { get; set; }
    [VectorStoreData(StorageName = "Title")]
    public string Title { get; set; } = string.Empty;
    [VectorStoreData(StorageName = "Category")]
    public string Category { get; set; } = string.Empty;

    [VectorStoreData(StorageName = "Description")]
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityOnHand { get; set; }

    //[VectorStoreData(1024)] public string ImageUrl { get; set; } = string.Empty;

}
