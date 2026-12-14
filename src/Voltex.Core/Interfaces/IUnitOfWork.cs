using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.Services;

namespace Voltex.Core.Interfaces
{
    public interface IUnitOfWork
    {
        public ICategoryRepository categoryRepository { get;}
        public IProductRepository productRepository { get; }
        public IImageRepository imageRepository { get;}
        public ICartRepository cartRepository { get; }
        public IAuthenticationRepository authentication { get; }
        public IOrderRepository orderRepository { get; }
        public IShippingDataRepository shippingDataRepository { get; }
        public IUserRepository userRepository { get; }

        public Task ExecuteTransaction(Func<Task> action);

    }
}
