using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<PagedResultDto<ProductResponseDto>> GetAllProductsAsync(QueryParametersDto queryParameters);
    Task<ProductResponseDto?> GetProductByIdAsync(int id);
    Task<ProductResponseDto> CreateProductAsync(CreateProductDto createDto);
    Task<ProductResponseDto> UpdateProductAsync(int id, UpdateProductDto updateDto);
    Task<bool> DeleteProductAsync(int id);
}

