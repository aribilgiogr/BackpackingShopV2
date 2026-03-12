using Core.Concretes.DTOs;
using System.Collections.Generic;

namespace UI.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<ProductListItemDto> Products { get; set; }
        public IEnumerable<CategoryDto> Categories { get; set; }
        public IEnumerable<BrandDto> Brands { get; set; }
    }
}