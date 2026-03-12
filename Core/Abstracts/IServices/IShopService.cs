using Core.Concretes.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Abstracts.IServices
{
    public interface IShopService
    {
        Task<IEnumerable<ProductListItemDto>> GetProductsAsync();
        Task<IEnumerable<ProductListItemDto>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<ProductListItemDto>> GetProductsByBrandAsync(int brandId);

        Task<ProductDetailDto> GetProductAsync(int id);
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
        Task<IEnumerable<BrandDto>> GetBrandsAsync();
    }
}
