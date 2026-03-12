using Core.Abstracts;
using Core.Abstracts.IRepositories;
using Data.Contexts;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShopContext db;
        public UnitOfWork(ShopContext db)
        {
            this.db = db;
        }

        private IProductRepository productRepository;
        public IProductRepository ProductRepository => productRepository = productRepository ?? new ProductRepository(db);

        private IProductImageRepository productImageRepository;
        public IProductImageRepository ProductImageRepository => productImageRepository = productImageRepository ?? new ProductImageRepository(db);

        private IProductAttributeRepository productAttributeRepository;
        public IProductAttributeRepository ProductAttributeRepository => productAttributeRepository = productAttributeRepository ?? new ProductAttributeRepository(db);

        private ICategoryRepository categoryRepository;
        public ICategoryRepository CategoryRepository => categoryRepository = categoryRepository ?? new CategoryRepository(db);

        private IBrandRepository brandRepository;
        public IBrandRepository BrandRepository => brandRepository = brandRepository ?? new BrandRepository(db);

        public async Task CommitAsync()
        {
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}
