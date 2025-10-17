namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductAddRequest(string ProductName, CategoryOptions Category, double? Price, int? QuantityInStock)
{
    public ProductAddRequest(): this(default!, default, default, default) { }

}
