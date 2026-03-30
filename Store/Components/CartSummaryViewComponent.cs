using Entities.Models;
using Microsoft.AspNetCore.Mvc;

namespace Store.Components
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly Cart _cart;

        public CartSummaryViewComponent(Cart cart)
        {
            _cart = cart;
        }

        public string Invoke()
        {
            return _cart.Lines.Count.ToString();
        }
    }
}
