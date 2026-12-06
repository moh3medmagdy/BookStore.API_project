
using System.ComponentModel.DataAnnotations;

namespace BookStore.API.DTOs.PublisherDTOs
{
    public class PublisherRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } 
    }
}
