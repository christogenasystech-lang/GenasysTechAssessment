using Genasys.OrderProcessing.Application.Common.Exceptions;
using Genasys.OrderProcessing.Application.Services;
using Genasys.OrderProcessing.Contracts.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Genasys.OrderProcessing.Api.Controllers
{
    public class InventoryController : BaseApiController
    {
        private readonly IInventoryService _inventoryService;
        private readonly ILogger<InventoryController> _logger;

        public InventoryController(IInventoryService inventoryService, ILogger<InventoryController> logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;
        }

        [HttpGet("{productId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProductAvailability(string productId)
        {
            var item = await _inventoryService.GetProductAvailabilityAsync(productId);

            if (item == null)
            {
                _logger.LogWarning("Product {ProductId} not found.", productId);
                throw new NotFoundException(nameof(InventoryController), productId);
            }

            return Ok(item);
        }

        [HttpPost("{productId}/reserve")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ReserveItems(string productId, [FromBody] ReserveInventoryRequest request)
        {
            var success = await _inventoryService.ReserveItemsAsync(productId, request.Quantity);

            if (!success)
            {
                _logger.LogWarning("Failed to reserve stock for {ProductId}", productId);
                return BadRequest(new { Message = "Insufficient inventory or product not found." });
            }

            return NoContent();
        }

        [HttpPost("{productId}/release")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ReleaseItems(string productId, [FromBody] ReserveInventoryRequest request)
        {
            var success = await _inventoryService.ReleaseItemsAsync(productId, request.Quantity);

            if (!success)
            {
                _logger.LogWarning("Failed to release stock for {ProductId}", productId);
                return BadRequest(new { Message = "Product not found or invalid quantity." });
            }

            return NoContent();
        }
    }
}
