using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using FluentValidation;
using FluentValidation.Results;

namespace eCommerce.ProductMicroService.API.APIEndpoints
{
    public static class ProductAPIEndPoints
    {
        public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
        {
            // GET /api/products
            app.MapGet("/api/products", async(IProductsService productsService) =>
            {
                List<ProductResponse?> product = await productsService.GetProducts();
                return Results.Ok(product);
            });

            // GET /api/products/search/{searchText}
            app.MapGet("/api/products/search/{SearchString}", async (IProductsService productService, string SearchString) =>
            {
                List<ProductResponse?> productsByProductName = await productService.GetProductsByCondition(temp => temp.ProductName != null &&  temp.ProductName.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

                List<ProductResponse?> productsByCategory = await productService.GetProductsByCondition(temp => temp.Category != null && temp.Category.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

                // Combine both lists and remove duplicates
                var products = productsByProductName.Union(productsByCategory);

                return Results.Ok(products);
            });

            // GET /api/products/{id}
            app.MapGet("/api/products/{id:guid}", async (Guid id, IProductsService productsService) =>
            {
                ProductResponse? product = await productsService.GetProductByCondition(temp => temp.ProductID == id);
                if (product == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(product);
            });
            // POST /api/products
            app.MapPost("/api/products", async (ProductAddRequest productAddRequest, IProductsService productsService, IValidator<ProductAddRequest> productAddRequestValidator) =>
            {

                ValidationResult validationResult = await productAddRequestValidator.ValidateAsync(productAddRequest);

                if (!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors = validationResult.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        );
                    return Results.ValidationProblem(errors);
                }
                ProductResponse? addedProduct = await productsService.AddProduct(productAddRequest);
                if (addedProduct == null)
                {
                    return Results.BadRequest("Unable to Add the product.");
                }
                return Results.Created($"/api/products/{addedProduct.ProductID}", addedProduct);
            });

            // PUT /api/products/{id}
            app.MapPut("/api/products/{id:guid}", async (Guid id, ProductUpdateRequest productUpdateRequest, IProductsService productsService, IValidator<ProductUpdateRequest> productUpdateRequestValidator) =>
            {
                ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(productUpdateRequest);

                if (!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors = validationResult.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        );
                    return Results.ValidationProblem(errors);
                }
                ProductResponse? updatedProduct = await productsService.UpdateProduct(productUpdateRequest);
                if (updatedProduct == null)
                {
                    return Results.BadRequest("Unable to update the product.");
                }
                return Results.Created($"/api/products/{updatedProduct.ProductID}", updatedProduct);
            });
            // DELETE /api/products/{id}
            app.MapDelete("/api/products/{id:guid}", async (Guid id, IProductsService productsService) =>
            {
                bool isDeleted = await productsService.DeleteProduct(id);
                if (!isDeleted)
                {
                    return Results.NotFound();
                }
                return Results.Ok(isDeleted);
            });
            return app;
        }
    }
}
