using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GestionPesajeQ.Services
{
    public interface IStockService
    {
        Task RegisterMovementAsync(int productId, int branchId, MovementType type, decimal weight, string reference, string note, string operatorName);
        Task<decimal> GetProductStockAsync(int productId, int branchId);
    }

    public class StockService : IStockService
    {
        private readonly AppDbContext _context;

        public StockService(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegisterMovementAsync(int productId, int branchId, MovementType type, decimal weight, string reference, string note, string operatorName)
        {
            // 1. Create the movement record
            var movement = new StockMovement
            {
                ProductId = productId,
                BranchId = branchId,
                Type = type,
                Weight = weight,
                Date = DateTime.Now,
                Reference = reference,
                Note = note,
                OperatorName = operatorName
            };

            _context.StockMovements.Add(movement);

            // 2. Update or Create the current stock record
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == productId && s.BranchId == branchId);

            if (stock == null)
            {
                stock = new Stock
                {
                    ProductId = productId,
                    BranchId = branchId,
                    CurrentWeight = 0,
                    LastUpdated = DateTime.Now
                };
                _context.Stocks.Add(stock);
            }

            // Adjust stock depending on type
            switch (type)
            {
                case MovementType.Entry:
                case MovementType.TransferIn:
                    stock.CurrentWeight += weight;
                    break;
                case MovementType.Exit:
                case MovementType.TransferOut:
                    stock.CurrentWeight -= weight;
                    break;
                case MovementType.Adjustment:
                    // Note: In an adjustment, 'weight' could be the delta or the new total. 
                    // For simplicity, let's treat it as a delta here.
                    stock.CurrentWeight += weight;
                    break;
            }

            stock.LastUpdated = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<decimal> GetProductStockAsync(int productId, int branchId)
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ProductId == productId && s.BranchId == branchId);

            return stock?.CurrentWeight ?? 0;
        }
    }
}
