using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace Store.Components
{
    public class OrderInProgressViewComponent : ViewComponent
    {
        private readonly IServiceManager serviceManager;

        public OrderInProgressViewComponent(IServiceManager serviceManager)
        {
            this.serviceManager = serviceManager;
        }
        public string Invoke()
        {
            return serviceManager
                .OrderService
                .NumberOfInProcess
                .ToString();
        }
    }
}
