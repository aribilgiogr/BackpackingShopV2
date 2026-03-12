using Core.Concretes.Entities;
using System.Data.Entity;

namespace Data.Contexts
{
    public class ShopContext : DbContext
    {
        public ShopContext() : base("name=shop")
        {

        }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<ProductAttribute> ProductAttributes { get; set; }
        public virtual DbSet<ProductImage> ProductImages { get; set; }
    }
}
