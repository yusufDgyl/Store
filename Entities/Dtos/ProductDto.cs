using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dtos
{
    public record ProductDto
    {
        public int ProductId { get; init; }
        [Required(ErrorMessage = "Product name is required.")]
        public string ProductName { get; init; } = string.Empty;
        [Required(ErrorMessage = "Product price is required.")]
        public decimal Price { get; init; }
        public int? CategoryId { get; init; }
        public String? Summary { get; init; } = string.Empty;
        [AllowNull]
        public String? ImageUrl { get; set; }
    }
}
