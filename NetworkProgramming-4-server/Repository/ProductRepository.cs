using Microsoft.EntityFrameworkCore;
using NetworkProgramming_4_server.DataAccess;
using NetworkProgramming_4_server.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkProgramming_4_server.Repository
{
    public class ProductRepository
    {
        private readonly FakeApiDBContext _context;

        public ProductRepository(FakeApiDBContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProduct()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetProduct(int id)
        {
            return await _context.Products.SingleOrDefaultAsync(p => p.Id == id);
        }

        public bool Add(Product product)
        {
            _context.Products.Add(product);
            var result = _context.SaveChanges();
            return result > 0;
        }
        public bool Update(Product product)
        {
            _context.Products.Update(product);
            var result = _context.SaveChanges();
            return result > 0;
        }
        public bool Delete(int id)
        {
            var product = _context.Products.SingleOrDefault(p => p.Id == id);

            if (product != null)
            {
                _context.Products.Remove(product);
            }

            var result = _context.SaveChanges();
            return result > 0;
        }
    }
}