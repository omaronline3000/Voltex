using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Voltex.Core.Entities.Cart;
using Voltex.Core.Interfaces;
using Voltex.Infrastructure.Data;

namespace Voltex.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly IDatabase _database;
        private readonly AppDbContext _context;
        public CartRepository(IConnectionMultiplexer connect, AppDbContext context)
        {
            _database = connect.GetDatabase();
            _context = context;
        }

        public async Task<(bool, string)> CheckItemsExistance(Cart cart)
        {
            // Check the Stock
            var itemsIds = cart.Items
                .Select(i => i.Id)
                .Distinct()
                .ToList();

            var products = await _context.products
                .Where(p => itemsIds.Contains(p.Id))
                .Select(p => new { p.Id, p.Stock })
                .Distinct()
                .ToDictionaryAsync(p => p.Id);

            foreach(var item in cart.Items)
            {
                if (!products.TryGetValue(item.Id , out var product))
                {
                    return (false, $"Product {item.Name} Not Found");
                }
                if(item.Quantity > product.Stock)
                {
                    return (false, $"Insufficient stock for product {item.Name}");
                }
            }
            return (true, "");
        }

        public async Task<bool> DeleteCartAsync(string id)
        {
            return await _database.KeyDeleteAsync(id); 
        }

        public async Task<Cart> GetCartAsync(string id)
        {
            var cart = await _database.StringGetAsync(id);
            if (!cart.IsNullOrEmpty)
            {
                return JsonSerializer.Deserialize<Cart>(json: cart);
            }
            return null!;
        }

        public async Task<Cart> UpdateCartAsync(Cart cart)
        {
            
            var res = await _database.StringSetAsync(cart.Id, JsonSerializer.Serialize<Cart>(cart), TimeSpan.FromDays(3));
            if (res)
            {
                var cachedCart =  await _database.StringGetAsync(cart.Id);
                return JsonSerializer.Deserialize<Cart>(json: cachedCart);
            }
            return null!;
        }


        
    }
}
