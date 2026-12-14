using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Transactions;
using Voltex.Core.Entities.Auth;
using Voltex.Core.Interfaces;
using Voltex.Core.Services;
using Voltex.Infrastructure.Data;

namespace Voltex.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IConnectionMultiplexer _connect;
        private readonly IEmailService _emailService;
        private readonly IGenerateTokenService _generateToken;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthenticationRepository> _authenticatinoRepositoryLogger;
        public ICategoryRepository categoryRepository { get; }

        public IProductRepository productRepository  {get;}

        public IImageRepository imageRepository { get; }

        public ICartRepository cartRepository { get; }
        public IAuthenticationRepository authentication { get; }
        public IOrderRepository orderRepository { get; }
        public IShippingDataRepository shippingDataRepository { get; }
        public IUserRepository userRepository { get; }
        public UnitOfWork(AppDbContext context, IConnectionMultiplexer connection, UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager, IEmailService emailService, IGenerateTokenService generateToken, IConfiguration configuration, ILogger<AuthenticationRepository> authenticatinoRepositoryLogger)
        {
            _context = context;
            _connect = connection;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _generateToken = generateToken;
            _configuration = configuration;
            _authenticatinoRepositoryLogger = authenticatinoRepositoryLogger;

            categoryRepository = new CategoryRepository(_context);
            productRepository = new ProductRepository(_context);
            imageRepository = new ImageRepository(_context);
            cartRepository = new CartRepository(_connect, _context);
            authentication = new AuthenticationRepository
                (_userManager, _signInManager,
                _emailService, _configuration, _generateToken, _context, _authenticatinoRepositoryLogger);
            orderRepository = new OrderRepository(_context);
            shippingDataRepository = new ShippingDataRepository(_context);
            userRepository = new UserRepository(_userManager);
        }

        public async Task ExecuteTransaction(Func<Task> action)
        {
            await using var transaction = 
                await _context.Database.BeginTransactionAsync();
            try
            {
                await action();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
