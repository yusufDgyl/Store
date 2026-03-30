using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace Store.Components
{
    public class CategorySummaryViewComponent : ViewComponent
    {
        private readonly IServiceManager serviceManager;

        public CategorySummaryViewComponent(IServiceManager serviceManager)
        {
            this.serviceManager = serviceManager;
        }
        public string Invoke()
        {
            return serviceManager
                .CategoryService
                .GetAllCategories(false)
                .Count()
                .ToString();
        }
    }
}
