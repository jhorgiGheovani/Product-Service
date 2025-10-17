namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductUpdateRequest(Guid ProductID, string ProductName, CategoryOptions Category, double? Price, int? QuantityInStock)
{
    public ProductUpdateRequest() : this(default, default, default, default, default) { }

}
