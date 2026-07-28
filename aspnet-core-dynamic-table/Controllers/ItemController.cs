using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using aspnet_core_dynamic_table.Models;
using aspnet_core_dynamic_table.DTOs;
using aspnet_core_dynamic_table.Repositories;

namespace aspnet_core_dynamic_table.Controllers
{
    public class ItemController : Controller
    {
        private readonly IItemRepository _itemRepository;

        public ItemController(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        // Renders primary dashboard view shell
        public IActionResult Index()
        {
            return View();
        }

        // Get filtered, sorted, paginated records as partial view
        [HttpGet]
        public async Task<IActionResult> GetItems(
            int page = 1, 
            int pageSize = 10, 
            string? search = null, 
            DateTime? startDate = null, 
            DateTime? endDate = null, 
            string? sortBy = null, 
            bool isAscending = true)
        {
            try
            {
                var response = await _itemRepository.GetItemsAsync(page, pageSize, search, startDate, endDate, sortBy, isAscending);
                
                ViewData["SortBy"] = sortBy;
                ViewData["IsAscending"] = isAscending;

                return PartialView("_ItemListPartial", response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error loading list.", details = ex.Message });
            }
        }

        // Fetch single item for edit modal fields
        [HttpGet]
        public async Task<IActionResult> GetItem(int id)
        {
            try
            {
                var item = await _itemRepository.GetItemByIdAsync(id);
                if (item == null) return NotFound(new { message = "Item not found." });
                return Json(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error loading details.", details = ex.Message });
            }
        }

        // Get an empty entry row partial HTML
        [HttpGet]
        public IActionResult GetEntryRow()
        {
            return PartialView("_EntryRowPartial");
        }

        // Calculate row subtotal, gst total, and total on server
        [HttpPost]
        public IActionResult CalculateRow([FromBody] CalculateRowDto request)
        {
            if (request == null) return BadRequest(new { message = "Invalid input." });

            decimal subtotal = request.Qty * request.Price;
            decimal gstTotal = (subtotal * request.Gst) / 100m;
            decimal total = subtotal + gstTotal;

            return Json(new { subtotal, gstTotal, total });
        }

        // Save multiple new entries
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveItemsRequestDto request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
            {
                return BadRequest(new { success = false, message = "Dynamic list cannot be empty." });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { success = false, message = "Validation errors present.", errors });
            }

            try
            {
                var itemsToSave = request.Items.Select(dto =>
                {
                    // Server-side calculations
                    decimal subtotal = dto.Qty * dto.Price;
                    decimal gstTotal = (subtotal * dto.Gst) / 100m;
                    decimal total = subtotal + gstTotal;

                    return new Item
                    {
                        ItemCode = dto.ItemCode.Trim(),
                        Qty = dto.Qty,
                        Price = dto.Price,
                        Subtotal = subtotal,
                        Gst = dto.Gst,
                        GstTotal = gstTotal,
                        Total = total
                    };
                }).ToList();

                await _itemRepository.SaveItemsAsync(itemsToSave);
                return Ok(new { success = true, message = "Items saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to save items.", details = ex.Message });
            }
        }

        // Update single entry details
        [HttpPost]
        public async Task<IActionResult> Update([FromBody] UpdateItemDto request)
        {
            if (request == null) return BadRequest(new { success = false, message = "Request body is required." });

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { success = false, message = "Validation error.", errors });
            }

            try
            {
                var existingItem = await _itemRepository.GetItemByIdAsync(request.Id);
                if (existingItem == null) return NotFound(new { success = false, message = "Item not found." });

                // Server-side math
                decimal subtotal = request.Qty * request.Price;
                decimal gstTotal = (subtotal * request.Gst) / 100m;
                decimal total = subtotal + gstTotal;

                existingItem.ItemCode = request.ItemCode.Trim();
                existingItem.Qty = request.Qty;
                existingItem.Price = request.Price;
                existingItem.Subtotal = subtotal;
                existingItem.Gst = request.Gst;
                existingItem.GstTotal = gstTotal;
                existingItem.Total = total;

                await _itemRepository.UpdateItemAsync(existingItem);
                return Ok(new { success = true, message = "Item updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to update item.", details = ex.Message });
            }
        }

        // Remove a single saved item
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingItem = await _itemRepository.GetItemByIdAsync(id);
                if (existingItem == null) return NotFound(new { success = false, message = "Item not found." });

                await _itemRepository.DeleteItemAsync(id);
                return Ok(new { success = true, message = "Item deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to delete item.", details = ex.Message });
            }
        }
    }
}
