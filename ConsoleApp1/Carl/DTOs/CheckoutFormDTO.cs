using System.ComponentModel.DataAnnotations;

namespace Carl.DTOs
{
    public class CheckoutFormDTO
    {
        [Required(ErrorMessage = "Customer Name is required.")]
        [StringLength(100, ErrorMessage = "Customer Name cannot exceed 100 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string? CustomerEmail { get; set; }
    }
}