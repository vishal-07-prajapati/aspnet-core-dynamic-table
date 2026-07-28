using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using aspnet_core_dynamic_table.Models;
using aspnet_core_dynamic_table.DTOs;

namespace aspnet_core_dynamic_table.Repositories
{
    public class JsonItemRepository : IItemRepository
    {
        private readonly string _filePath;
        private static readonly SemaphoreSlim _fileSemaphore = new SemaphoreSlim(1, 1);

        public JsonItemRepository(IWebHostEnvironment env)
        {
            string dataFolder = Path.Combine(env.ContentRootPath, "Data");
            _filePath = Path.Combine(dataFolder, "items.json");

            // Ensure folder and file exist
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        // Helper to read all items from the JSON file
        private async Task<List<Item>> ReadAllItemsInternalAsync()
        {
            await _fileSemaphore.WaitAsync();
            try
            {
                if (!File.Exists(_filePath)) return new List<Item>();

                string jsonContent = await File.ReadAllTextAsync(_filePath);
                if (string.IsNullOrWhiteSpace(jsonContent)) return new List<Item>();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<Item>>(jsonContent, options) ?? new List<Item>();
            }
            catch
            {
                return new List<Item>();
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }

        // Helper to write all items back to the JSON file
        private async Task WriteAllItemsInternalAsync(List<Item> items)
        {
            await _fileSemaphore.WaitAsync();
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonContent = JsonSerializer.Serialize(items, options);
                await File.WriteAllTextAsync(_filePath, jsonContent);
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }

        // Get items based on page size, page number, sorting, and filters
        public async Task<ItemListResponseDto> GetItemsAsync(
            int page, 
            int pageSize, 
            string? search, 
            DateTime? startDate = null, 
            DateTime? endDate = null, 
            string? sortBy = null, 
            bool isAscending = true)
        {
            var allItems = await ReadAllItemsInternalAsync();
            var query = allItems.AsEnumerable();

            // Filter search. '%%' acts as wildcard to return all items.
            if (!string.IsNullOrWhiteSpace(search) && search.Trim() != "%%")
            {
                string searchLower = search.Trim().ToLowerInvariant();
                query = query.Where(i => i.ItemCode.ToLowerInvariant().Contains(searchLower));
            }

            // Start date filter (inclusive)
            if (startDate.HasValue)
            {
                query = query.Where(i => i.CreatedAt >= startDate.Value.Date);
            }

            // End date filter (inclusive)
            if (endDate.HasValue)
            {
                query = query.Where(i => i.CreatedAt <= endDate.Value.Date.AddDays(1).AddTicks(-1));
            }

            // Apply sorting
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = sortBy.Trim().ToLowerInvariant();
                query = sortBy switch
                {
                    "itemcode" => isAscending ? query.OrderBy(i => i.ItemCode) : query.OrderByDescending(i => i.ItemCode),
                    "qty" => isAscending ? query.OrderBy(i => i.Qty) : query.OrderByDescending(i => i.Qty),
                    "price" => isAscending ? query.OrderBy(i => i.Price) : query.OrderByDescending(i => i.Price),
                    "subtotal" => isAscending ? query.OrderBy(i => i.Subtotal) : query.OrderByDescending(i => i.Subtotal),
                    "gst" => isAscending ? query.OrderBy(i => i.Gst) : query.OrderByDescending(i => i.Gst),
                    "gsttotal" => isAscending ? query.OrderBy(i => i.GstTotal) : query.OrderByDescending(i => i.GstTotal),
                    "total" => isAscending ? query.OrderBy(i => i.Total) : query.OrderByDescending(i => i.Total),
                    "createdat" => isAscending ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt),
                    _ => isAscending ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt)
                };
            }
            else
            {
                query = query.OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id);
            }

            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (totalPages == 0) totalPages = 1;

            int currentPage = page < 1 ? 1 : page;
            var paginatedItems = query
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Calculate page totals on server
            decimal pageSubtotal = paginatedItems.Sum(i => i.Subtotal);
            decimal pageGstTotal = paginatedItems.Sum(i => i.GstTotal);
            decimal pageTotal = paginatedItems.Sum(i => i.Total);

            return new ItemListResponseDto
            {
                Items = paginatedItems,
                Page = currentPage,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                PageSubtotal = pageSubtotal,
                PageGstTotal = pageGstTotal,
                PageTotal = pageTotal
            };
        }

        // Get single item details by ID
        public async Task<Item?> GetItemByIdAsync(int id)
        {
            var items = await ReadAllItemsInternalAsync();
            return items.FirstOrDefault(i => i.Id == id);
        }

        // Save multiple new items
        public async Task SaveItemsAsync(List<Item> newItems)
        {
            if (newItems == null || newItems.Count == 0) return;

            var allItems = await ReadAllItemsInternalAsync();
            int currentMaxId = allItems.Any() ? allItems.Max(i => i.Id) : 0;

            foreach (var item in newItems)
            {
                currentMaxId++;
                item.Id = currentMaxId;
                item.CreatedAt = DateTime.UtcNow;
                allItems.Add(item);
            }

            await WriteAllItemsInternalAsync(allItems);
        }

        // Update details of an existing item
        public async Task UpdateItemAsync(Item updatedItem)
        {
            var allItems = await ReadAllItemsInternalAsync();
            int index = allItems.FindIndex(i => i.Id == updatedItem.Id);
            if (index != -1)
            {
                updatedItem.CreatedAt = allItems[index].CreatedAt; // Keep original timestamp
                allItems[index] = updatedItem;
                await WriteAllItemsInternalAsync(allItems);
            }
        }

        // Delete an item by ID
        public async Task DeleteItemAsync(int id)
        {
            var allItems = await ReadAllItemsInternalAsync();
            int index = allItems.FindIndex(i => i.Id == id);
            if (index != -1)
            {
                allItems.RemoveAt(index);
                await WriteAllItemsInternalAsync(allItems);
            }
        }
    }
}
