using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace aspnet_core_dynamic_table.DTOs
{
    // DTO containing the list of items to be saved
    public class SaveItemsRequestDto
    {
        [Required(ErrorMessage = "Items list cannot be null.")]
        [MinLength(1, ErrorMessage = "At least one item must be submitted.")]
        public List<ItemDto> Items { get; set; } = new List<ItemDto>();
    }
}
