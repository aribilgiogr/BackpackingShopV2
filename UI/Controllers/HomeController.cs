using Business.Services;
using Core.Abstracts.IServices;
using System.Threading.Tasks;
using System.Web.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IShopService service = new ShopService();

        // GET: Home
        public async Task<ActionResult> Index(int? categoryId, int? brandId)
        {
            var model = new HomeIndexViewModel();
            if (categoryId != null)
            {
                model.Products = await service.GetProductsByCategoryAsync((int)categoryId);
            }
            else if (brandId != null)
            {
                model.Products = await service.GetProductsByBrandAsync((int)brandId);
            }
            else
            {
                model.Products = await service.GetProductsAsync();
            }
            model.Brands = await service.GetBrandsAsync();
            model.Categories = await service.GetCategoriesAsync();
            return View(model);
        }

        public async Task<ActionResult> Details(int id)
        {
            return View(await service.GetProductAsync(id));
        }
    }
}