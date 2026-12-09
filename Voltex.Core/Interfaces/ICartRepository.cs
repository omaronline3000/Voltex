using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.Entities.Cart;

namespace Voltex.Core.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart> GetCartAsync(string id);
        Task<Cart> UpdateCartAsync(Cart cart);
        Task<bool> DeleteCartAsync(string id);
        Task<(bool, string)> CheckItemsExistance(Cart cart);
    }
}
