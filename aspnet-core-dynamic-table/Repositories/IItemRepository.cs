using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using aspnet_core_dynamic_table.Models;
using aspnet_core_dynamic_table.DTOs;

namespace aspnet_core_dynamic_table.Repositories
{
    // Repository interface for item operations
    public interface IItemRepository
    {
        // Get items with sorting, paging, and filters
        Task<ItemListResponseDto> GetItemsAsync(
            int page, 
            int pageSize, 
            string? search, 
            DateTime? startDate = null, 
            DateTime? endDate = null, 
            string? sortBy = null, 
            bool isAscending = true);

        // Save new items
        Task SaveItemsAsync(List<Item> items);

        // Get single item by ID
        Task<Item?> GetItemByIdAsync(int id);

        // Update existing item details
        Task UpdateItemAsync(Item item);

        // Delete an item from storage
        Task DeleteItemAsync(int id);
    }
}
