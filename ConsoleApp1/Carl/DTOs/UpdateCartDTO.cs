using System.ComponentModel.DataAnnotations;

namespace Carl.DTOs
{
    public class UpdateCartDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}