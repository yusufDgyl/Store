using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Extensions
{
    public static class ProductRepositoryExtension
    {
        public static IQueryable<Product> FilteredByCategoryId(this IQueryable<Product> products, int? categoryId)
        {
            if(categoryId is null)
                return products;
            else
                return products.Where(prd  => prd.CategoryId.Equals(categoryId));
        }
        public static IQueryable<Product> FilteredBySearchTerm(this IQueryable<Product> products, String? searchTerm)
        {
            if(String.IsNullOrWhiteSpace(searchTerm))
                return products;
            else
                return products.Where(prd  => prd.ProductName.ToLower()
                .Contains(searchTerm.ToLower()));
        }
        public static IQueryable<Product> FilteredByPrice(this IQueryable<Product> products, int maxPrice, int minPrice, bool isValidPrice)
        {
            if (!isValidPrice)
                return products;
            else
                return products.Where(prd => prd.Price >= minPrice && prd.Price <= maxPrice);
        }
        public static IQueryable<Product> ToPaginate(this IQueryable<Product> products, int pageSize , int pageNumber)
        {
            return products
                .Skip(((pageNumber - 1) * pageSize))
                .Take(pageSize);
        }
    }
}
