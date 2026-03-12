using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public class ProductListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public string CoverImageUrl { get; set; }
    }

    public class ProductDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public string CoverImageUrl { get; set; }
        public IEnumerable<ImageDto> Gallery { get; set; }
        public IEnumerable<AttributeDto> Attributes { get; set; }
    }

    public class ImageDto
    {
        public string Url { get; set; }
        public string Caption { get; set; }
    }

    public class AttributeDto
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class BrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoUrl { get; set; }
    }
}
