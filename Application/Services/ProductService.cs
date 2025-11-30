using Application.DTOs;
using Application.Interfaces;
using Application.Validators;
using Domain.Entities;
using FluentValidation;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(
        IProductRepository repository,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _repository = repository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<PagedResultDto<ProductResponseDto>> GetAllProductsAsync(QueryParametersDto queryParameters)
    {
        var products = await _repository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(queryParameters.Category))
        {
            products = products.Where(p => p.Category.Equals(queryParameters.Category, StringComparison.OrdinalIgnoreCase));
        }

        if (queryParameters.MinPrice.HasValue)
        {
            products = products.Where(p => p.Price >= queryParameters.MinPrice.Value);
        }

        if (queryParameters.MaxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= queryParameters.MaxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryParameters.Name))
        {
            products = products.Where(p => p.Name.Contains(queryParameters.Name, StringComparison.OrdinalIgnoreCase));
        }

        if (queryParameters.MinStock.HasValue)
        {
            products = products.Where(p => p.StockQuantity >= queryParameters.MinStock.Value);
        }

        if (queryParameters.InStockOnly == true)
        {
            products = products.Where(p => p.StockQuantity > 0);
        }

        if (queryParameters.CreatedAfter.HasValue)
        {
            products = products.Where(p => p.CreatedAt >= queryParameters.CreatedAfter.Value);
        }

        if (queryParameters.CreatedBefore.HasValue)
        {
            products = products.Where(p => p.CreatedAt <= queryParameters.CreatedBefore.Value);
        }

        var sortBy = queryParameters.SortBy?.ToLower() ?? "id";
        var sortOrder = queryParameters.SortOrder?.ToLower() ?? "asc";

        products = sortBy switch
        {
            "name" => sortOrder == "desc" 
                ? products.OrderByDescending(p => p.Name) 
                : products.OrderBy(p => p.Name),
            "category" => sortOrder == "desc" 
                ? products.OrderByDescending(p => p.Category) 
                : products.OrderBy(p => p.Category),
            "price" => sortOrder == "desc" 
                ? products.OrderByDescending(p => p.Price) 
                : products.OrderBy(p => p.Price),
            "stockquantity" => sortOrder == "desc" 
                ? products.OrderByDescending(p => p.StockQuantity) 
                : products.OrderBy(p => p.StockQuantity),
            "createdat" => sortOrder == "desc" 
                ? products.OrderByDescending(p => p.CreatedAt) 
                : products.OrderBy(p => p.CreatedAt),
            _ => sortOrder == "desc" 
                ? products.OrderByDescending(p => p.Id) 
                : products.OrderBy(p => p.Id)
        };

        var totalCount = products.Count();

        var page = queryParameters.Page < 1 ? 1 : queryParameters.Page;
        var pageSize = queryParameters.PageSize < 1 ? 10 : queryParameters.PageSize;
        
        var pagedProducts = products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var mappedProducts = pagedProducts.Select(MapToResponseDto);

        return new PagedResultDto<ProductResponseDto>
        {
            Items = mappedProducts,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : MapToResponseDto(product);
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto createDto)
    {
        var validationResult = await _createValidator.ValidateAsync(createDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var product = new Product
        {
            Name = createDto.Name,
            Category = createDto.Category,
            Price = createDto.Price,
            StockQuantity = createDto.StockQuantity,
            CreatedAt = DateTime.UtcNow
        };

        var createdProduct = await _repository.CreateAsync(product);
        return MapToResponseDto(createdProduct);
    }

    public async Task<ProductResponseDto> UpdateProductAsync(int id, UpdateProductDto updateDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var existingProduct = await _repository.GetByIdAsync(id);
        if (existingProduct == null)
        {
            throw new KeyNotFoundException($"Product with ID {id} not found.");
        }

        existingProduct.Name = updateDto.Name;
        existingProduct.Category = updateDto.Category;
        existingProduct.Price = updateDto.Price;
        existingProduct.StockQuantity = updateDto.StockQuantity;

        var updatedProduct = await _repository.UpdateAsync(existingProduct);
        return MapToResponseDto(updatedProduct);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static ProductResponseDto MapToResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt,
            InStock = product.StockQuantity > 0
        };
    }
}

