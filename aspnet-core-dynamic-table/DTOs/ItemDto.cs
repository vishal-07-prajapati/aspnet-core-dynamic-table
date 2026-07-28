using System.ComponentModel.DataAnnotations;

namespace aspnet_core_dynamic_table.DTOs
{
    // DTO for receiving item values submitted by the client
    public class ItemDto
    {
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
