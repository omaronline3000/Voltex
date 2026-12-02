//using AutoMapper;
//using FakeItEasy;
//using FluentAssertions;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Stripe;
//using System.Runtime.InteropServices;
//using Voltex.Core.Entities;
//using Voltex.Core.Entities.Product;
//using Voltex.Core.Interfaces;
//using Voltex.Core.Services;
//using Voltex.Infrastructure.Data;
//using Voltex.Infrastructure.Repositories;

//namespace Voltext.Test.ServicesTests
//{
//    public class OrderServiceTests
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        private readonly UserManager<AppUser> _userManager;
//        private readonly IPaymentService _paymentService;
//        public OrderServiceTests()
//        {
//            //_unitOfWork = A.Fake<UnitOfWork>()
//        }

//        [Fact]
//        public void BaseRepository_GetAllAsync_ReturnsReadOnlyList()
//        {
//            //Arrange
//            A.CallTo(() => _context.categories.AsNoTracking().ToListAsync()).Returns(new List<Category>() { }); 

//            // Act
//            var result = _categoryRepository.GetAllAsync();

//            // Assert
//            result.Should().BeOfType<IReadOnlyList<Category>>();
            
//        }
//    }
//}
