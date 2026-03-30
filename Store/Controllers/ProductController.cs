using Entities.Models;
using Entities.RequestParameters;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Repositories.Contracts;
using Services.Contracts;
using Store.Models;

namespace Store.Controllers
{
    public class ProductController : Controller
    {
        private readonly IServiceManager _services;

        public ProductController(IServiceManager services)
        {
            _services = services;
        }

        public IActionResult Index(ProductRequestParameters p)
        {
            var products = _services.ProductService.GetAllProductsWithDetails(p);
            var pagination = new Pagination()
            {
                CurrentPage = p.PageNumber,
                ItemsPerPage = p.PageSize,
                TotalItems = _services.ProductService.GetAllProducts(false).Count()
            };
            return View(new ProductListViewModel()
            {
                Pagination = pagination,
                Products = products
            });
        }
        public IActionResult Get([FromRoute] int id)
        {
            var model = _services.ProductService.GetOneProduct(id, false);
            ViewData["Title"] = model?.ProductName;
            return View(model);
        }
    }
}
