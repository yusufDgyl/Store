using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepositoryManager repositoryManager;

        public CategoryService(IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        public IEnumerable<Category> GetAllCategories(bool trackChanges)
        {
            return repositoryManager.Category.FindAll(trackChanges);
        }
    }
}
