using Entities.Models;
using Store.Infrastructure.Extensions;
using System.Text.Json.Serialization;

namespace Store.Models
{
    public class CartSession : Cart
    {
        [JsonIgnore]
        public ISession Session { get; set; }

        public static Cart GetCart(IServiceProvider service)
        {
            ISession? session = service.GetRequiredService<IHttpContextAccessor>().HttpContext?.Session;

            CartSession cart = session?.GetJson<CartSession>("cart") ?? new CartSession();
            cart.Session = session;

            return cart;    
        }

        public override void AddItem(Product product, int quantity)
        {
            base.AddItem(product, quantity);
            Session?.SetJson("cart", this);
        }

        public override void Clear()
        {
            base.Clear();
            Session?.Remove("cart");
        }

        public override void RemoveLine(Product product)
        {
            base.RemoveLine(product);
            Session?.SetJson("cart", this);
        }
    }
}
