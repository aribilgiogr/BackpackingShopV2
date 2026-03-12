using Core.Abstracts;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Data;
using Data.Contexts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
namespace Business.Services
{
    public class ShopService : IShopService
    {
        private readonly IUnitOfWork unitOfWork;

        public ShopService()
        {
            unitOfWork = new UnitOfWork(new ShopContext());
        }

        public async Task<IEnumerable<BrandDto>> GetBrandsAsync()
        {
            return from b in await unitOfWork.BrandRepository.FindManyAsync()
                   select new BrandDto { Id = b.Id, Name = b.Name, LogoUrl = b.LogoUrl };
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            return from c in await unitOfWork.CategoryRepository.FindManyAsync()
                   select new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description };
        }

        public async Task<ProductDetailDto> GetProductAsync(int id)
        {
            var p = await unitOfWork.ProductRepository.FindByIdAsync(id);
            if (p == null) return null;

            var attributes = from a in p.Attributes
                             select new AttributeDto { Key = a.Key, Value = a.Value };

            var gallery = from pi in p.Images
                          select new ImageDto { Url = pi.Url, Caption = pi.Caption };

            return new ProductDetailDto
            {
                Id = p.Id,
                Title = p.Title,
                BrandId = p.BrandId,
                CategoryId = p.CategoryId,
                CoverImageUrl = p.CoverImageUrl,
                Price = p.Price,
                DiscountedPrice = p.Price * (100 - p.DiscountRate) / 100,
                BrandName = p.Brand.Name,
                CategoryName = p.Category.Name,
                Description = p.Description,
                Attributes = attributes,
                Gallery = gallery
            };
        }

        public async Task<IEnumerable<ProductListItemDto>> GetProductsAsync()
        {
            var products = await unitOfWork.ProductRepository.FindManyAsync(null, "Category", "Brand");

            // SELECT * FROM Products AS p
            return from p in products.ToList()
                   select new ProductListItemDto
                   {
                       Id = p.Id,
                       Title = p.Title,
                       BrandId = p.BrandId,
                       CategoryId = p.CategoryId,
                       CoverImageUrl = p.CoverImageUrl,
                       Price = p.Price,
                       DiscountedPrice = p.Price * (100 - p.DiscountRate) / 100,
                       BrandName = p.Brand.Name,
                       CategoryName = p.Category.Name
                   };
        }

        public async Task<IEnumerable<ProductListItemDto>> GetProductsByBrandAsync(int brandId)
        {
            var products = await unitOfWork.ProductRepository.FindManyAsync(x => x.BrandId == brandId, "Category", "Brand");

            // SELECT * FROM Products AS p
            return from p in products.ToList()
                   select new ProductListItemDto
                   {
                       Id = p.Id,
                       Title = p.Title,
                       BrandId = p.BrandId,
                       CategoryId = p.CategoryId,
                       CoverImageUrl = p.CoverImageUrl,
                       Price = p.Price,
                       DiscountedPrice = p.Price * (100 - p.DiscountRate) / 100,
                       BrandName = p.Brand.Name,
                       CategoryName = p.Category.Name
                   };
        }

        public async Task<IEnumerable<ProductListItemDto>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await unitOfWork.ProductRepository.FindManyAsync(x => x.CategoryId == categoryId, "Category", "Brand");

            // SELECT * FROM Products AS p
            return from p in products.ToList()
                   select new ProductListItemDto
                   {
                       Id = p.Id,
                       Title = p.Title,
                       BrandId = p.BrandId,
                       CategoryId = p.CategoryId,
                       CoverImageUrl = p.CoverImageUrl,
                       Price = p.Price,
                       DiscountedPrice = p.Price * (100 - p.DiscountRate) / 100,
                       BrandName = p.Brand.Name,
                       CategoryName = p.Category.Name
                   };
        }
    }
}
