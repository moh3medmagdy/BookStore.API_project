
using System.ComponentModel.DataAnnotations;

namespace BookStore.API.DTOs.CategoryDTOs
{
    public class CategoryRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } 
    }
}
