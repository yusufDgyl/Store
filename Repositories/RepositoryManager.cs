using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly IProductRepository productRepository;
        private readonly ICategoryRepository categoryRepository;
        private readonly IOrderRepository orderRepository;
        private readonly RepositoryContext context;

        public RepositoryManager
        (
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            RepositoryContext context,
            IOrderRepository orderRepository)
        {
            this.productRepository = productRepository;
            this.context = context;
            this.categoryRepository = categoryRepository;
            this.orderRepository = orderRepository;
        }

        public IProductRepository Product => productRepository;

        public ICategoryRepository Category => categoryRepository;

        public IOrderRepository Order => orderRepository;

        public void Save()
        {
            context.SaveChanges();
        }
    }
}
