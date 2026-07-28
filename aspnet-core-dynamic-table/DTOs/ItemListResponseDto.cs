using System.Collections.Generic;
using aspnet_core_dynamic_table.Models;

namespace aspnet_core_dynamic_table.DTOs
{
    public class ItemListResponseDto
    {
        public List<Item> Items { get; set; } = new List<Item>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        
        // Page level calculation totals from backend
        public decimal PageSubtotal { get; set; }
        public decimal PageGstTotal { get; set; }
        public decimal PageTotal { get; set; }
    }
}
