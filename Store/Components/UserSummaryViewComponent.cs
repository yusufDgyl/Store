using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace Store.Components
{
    public class UserSummaryViewComponent : ViewComponent
    {
        private readonly IServiceManager serviceManager;

        public UserSummaryViewComponent(IServiceManager serviceManager)
        {
            this.serviceManager = serviceManager;
        }
        public string Invoke()
        {
            return serviceManager
                .AuthService
                .GetAllUsers()
                .Count()
                .ToString();
        }
    }
}
