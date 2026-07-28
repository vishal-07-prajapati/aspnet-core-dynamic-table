using System.ComponentModel.DataAnnotations;

namespace aspnet_core_dynamic_table.DTOs
{
    // DTO representing item values submitted for updating an existing item
    public class UpdateItemDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Item Code is required.")]
        [StringLength(50, ErrorMessage = "Item Code cannot exceed 50 characters.")]
        public string ItemCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Qty { get; set; }

        [Range(0.0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal Price { get; set; }

        [Range(0.0, 100.0, ErrorMessage = "GST must be between 0 and 100.")]
        public decimal Gst { get; set; }
    }
}
