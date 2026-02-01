using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr14server.DB;
using pr14server.DTOs;

namespace pr14server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockItemsController : ControllerBase
    {
        private readonly ExamContext _context;

        // GET: api/StockItems/Info
        [HttpGet("Info")]
        public async Task<ActionResult<IEnumerable<StockItemInfoDTO>>> GetStockItemInfoDTO()
        {
            await _context.Warehouses.LoadAsync();
            await _context.Products.LoadAsync();

            return await _context.StockItems
                .Select(p => new StockItemInfoDTO(p))
                .ToListAsync();
        }

        public StockItemsController(ExamContext context)
        {
            _context = context;
        }

        // GET: api/StockItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockItem>>> GetStockItems()
        {
            return await _context.StockItems.ToListAsync();
        }

        // GET: api/StockItems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StockItem>> GetStockItem(int id)
        {
            var stockItem = await _context.StockItems.FindAsync(id);

            if (stockItem == null)
            {
                return NotFound();
            }

            return stockItem;
        }

        // POST: api/StockItems
        [HttpPost]
        public async Task<ActionResult<StockItem>> PostStockItem(StockItemEditDTO stockItemDTO)
        {
            if (!_context.Warehouses.Any(w => w.Id == stockItemDTO.WarehouseId))
            {
                return BadRequest("Склад не найден");
            }

            if (!_context.Products.Any(p => p.Id == stockItemDTO.ProductId))
            {
                return BadRequest("Товар не найден");
            }

            StockItem stockItem = new StockItem
            {
                WarehouseId = stockItemDTO.WarehouseId,
                ProductId = stockItemDTO.ProductId,
                Quantity = stockItemDTO.Quantity
            };

            _context.StockItems.Add(stockItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStockItem", new { id = stockItem.Id }, stockItem);
        }

        // PUT: api/StockItems/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStockItem(int id, StockItemEditDTO stockItemDTO)
        {
            if (id != stockItemDTO.Id)
            {
                return BadRequest("Неверный запрос!");
            }

            var stockItem = await _context.StockItems.FindAsync(id);
            if (stockItem == null)
            {
                return NotFound($"Запись id={id} не обнаружена!");
            }

            if (!_context.Warehouses.Any(w => w.Id == stockItemDTO.WarehouseId))
            {
                return BadRequest("Склад не найден");
            }

            if (!_context.Products.Any(p => p.Id == stockItemDTO.ProductId))
            {
                return BadRequest("Товар не найден");
            }

            stockItem.WarehouseId = stockItemDTO.WarehouseId;
            stockItem.ProductId = stockItemDTO.ProductId;
            stockItem.Quantity = stockItemDTO.Quantity;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StockItemExists(id))
                {
                    return NotFound($"Запись id={id} не обнаружена!");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/StockItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStockItem(int id)
        {
            var stockItem = await _context.StockItems.FindAsync(id);
            if (stockItem == null)
            {
                return NotFound();
            }

            _context.StockItems.Remove(stockItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StockItemExists(int id)
        {
            return _context.StockItems.Any(e => e.Id == id);
        }
    }
}