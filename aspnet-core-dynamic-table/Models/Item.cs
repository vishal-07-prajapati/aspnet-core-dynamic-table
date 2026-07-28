using System;

namespace aspnet_core_dynamic_table.Models
{
    // Domain model representing a persisted Item in the JSON storage.
    public class Item
    {
        public int Id { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Gst { get; set; }
        public decimal GstTotal { get; set; }
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
