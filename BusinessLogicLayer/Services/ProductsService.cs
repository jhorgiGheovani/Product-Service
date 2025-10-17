using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace eCommerce.BusinessLogicLayer.Services;
public class ProductsService : IProductsService
{
    private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
    private readonly IMapper _mapper;
    private readonly IProductsRepository _productsRepository;

    public ProductsService(IValidator<ProductAddRequest> productAddRequestValidator, IValidator<ProductUpdateRequest> productUpdateRequestValidator, IMapper mapper, IProductsRepository productsRepository)
    {
        _productAddRequestValidator = productAddRequestValidator;
        _productUpdateRequestValidator = productUpdateRequestValidator;
        _mapper = mapper;
        _productsRepository = productsRepository;
    }


    public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
    {
        if (productAddRequest == null) {
            throw new ArgumentNullException(nameof(productAddRequest));
        }

        ValidationResult validationResult = await _productAddRequestValidator.ValidateAsync(productAddRequest);

        //Check the validation result
        if (!validationResult.IsValid)
        {
          string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage));
          throw new ArgumentException(errors);
        }


        //add the product
        Product product = _mapper.Map<Product>(productAddRequest);
        Product? addedProduct = await _productsRepository.AddProduct(product);

        if (addedProduct == null) {
            return null;
        }

        ProductResponse? addedProductResponse =  _mapper.Map<ProductResponse?>(addedProduct);

        return addedProductResponse;
    }

    public async Task<bool> DeleteProduct(Guid productID)
    {

        Product? existingProduct = await _productsRepository.GetProductByCondition(temp => temp.ProductID == productID);

        if (existingProduct == null)
        {
            return false;
        }

        bool isDeleted = await _productsRepository.DeleteProduct(productID);

        return isDeleted;
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {

        Product? product = await _productsRepository.GetProductByCondition(conditionExpression);

        if (product == null) {
            return null;
        }

        ProductResponse? productResponse = _mapper.Map<ProductResponse?>(product);
        
        return productResponse;
    }

    public async Task<List<ProductResponse?>> GetProducts()
    {
        IEnumerable<Product?> products = await _productsRepository.GetProducts();


        IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse?>>(products);
        return productResponses.ToList();
    }

    public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        IEnumerable<Product?> products = await _productsRepository.GetProductsByCondition(conditionExpression);


        IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse?>>(products);
        return productResponses.ToList();
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
    {
        Product? existingProduct =  await _productsRepository.GetProductByCondition(temp => temp.ProductID == productUpdateRequest.ProductID);


        if (existingProduct == null)
        {
            throw new ArgumentException($"Product with ID {productUpdateRequest.ProductID} does not exist.");
        }

        ValidationResult validationResult = await _productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
        //Check the validation result
        if (!validationResult.IsValid)
        {
            string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage));
            throw new ArgumentException(errors);
        }
        //map the fields from update request to existing product
        _mapper.Map(productUpdateRequest, existingProduct);
        Product? updatedProduct = await _productsRepository.UpdateProduct(existingProduct);
        if (updatedProduct == null) {
            return null;
        }
        ProductResponse? updatedProductResponse = _mapper.Map<ProductResponse?>(updatedProduct);
        return updatedProductResponse;
    }
}
