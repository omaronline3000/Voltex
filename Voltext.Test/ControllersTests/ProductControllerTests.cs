using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Voltex.API.Controllers.v1;
using Voltex.API.Helper;
using Voltex.API.Mappers;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Product;
using Voltex.Core.Helper;
using Voltex.Core.Interfaces;
using Voltex.Core.Services;
using Voltex.Core.Sharing;
using Voltex.Infrastructure.Repositories;
namespace Voltext.Test.ControllersTests
{
    public class ProductControllerTests
    {
        private readonly ProductController _sut;
        private readonly Mock<IMapper> _mapper;
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<IProductRepository> _productRepository;
        private readonly Mock<IImageManagementService> _imageManagement;
        private readonly Mock<IImageRepository> _imageRepository;
        public ProductControllerTests()
        {
            _mapper = new();
            _unitOfWork = new();
            _productRepository = new();
            _imageManagement = new();
            _imageRepository = new ();
            _sut = new ProductController(_unitOfWork.Object, _mapper.Object, _imageManagement.Object, null!);
        }

        [Fact]
        public async Task ProductController_GetById_ReturnsOkObjectResult()
        {

            //Arrange
            int id = 1;
            var product = new Product();
            var productDto = new ProductDTO();

            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);

            _productRepository.Setup(p => p.GetByIdAsync(id, It.IsAny<Expression<Func<Product, object>>>() , It.IsAny<Expression<Func<Product, object>>>() )).ReturnsAsync(product);
            
            _mapper.Setup(m => m.Map<ProductDTO>(product)).Returns(productDto);
            
            //Act
            var result = await _sut.GetById(id);

            //Assertion
            result.Should().BeOfType<OkObjectResult>();
            var obj = result as OkObjectResult;
            obj.Value.Should().BeOfType<ResponseApi<ProductDTO>>();
        }

        [Fact]
        public async Task ProductController_GetById_ReturnsNotFoundObjectResult()
        {

            //Arrange
            int id = 0;
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);

            _productRepository.Setup(p => p.GetByIdAsync(id, It.IsAny<Expression<Func<Product, object>>>(), It.IsAny<Expression<Func<Product, object>>>())).ReturnsAsync((Product?)null);
            //Act
            var result = await _sut.GetById(id);

            //Assertion
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task ProductController_GetAll_ReturnOkObjectOfPaginationObjectOfProductsDTO() {
            // Arrange
            var pms = new QueryParameters();
            var productsDTO = new PagedResults<ProductDTO>();
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);
            _productRepository.Setup(p => p.GetAllAsync(pms,It.IsAny<Expression<Func<Product, object>>>())).ReturnsAsync(productsDTO);

            //Act
            var result = await _sut.GetAll(pms);

            //Assert
            var obj = result.Should().BeOfType<OkObjectResult>().Subject;
            obj.Value.Should().BeOfType<ResponseApi<PagedResults<ProductDTO>>>();
        }
        [Fact]
        public async Task ProductController_Add_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var AddproductDto = new AddProductDTO();
            var prodcut = new Product();
            var productDto = new ProductDTO();
            var ImagesUrls = new List<Image>();
            _mapper.Setup(m => m.Map<Product>(AddproductDto)).Returns(prodcut);
            _mapper.Setup(m => m.Map<ProductDTO>(prodcut)).Returns(productDto);
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);
            _unitOfWork.Setup(u => u.imageRepository).Returns(_imageRepository.Object);
            _productRepository.Setup(p => p.AddAsync(prodcut)).ReturnsAsync(prodcut);
            _imageManagement.Setup(i => i.SaveImageAync(It.IsAny<IFormFileCollection>(), It.IsAny<string>())).ReturnsAsync(new List<string>() { });
            _imageRepository.Setup(i => i.AddRangeAsync(ImagesUrls));

            //Act
            var result = await _sut.Add(AddproductDto);

            //Assert
            var obj = (ResponseApi<ProductDTO>?)result.Should().BeOfType<CreatedAtActionResult>().Subject.Value;
            obj.Should().BeOfType<ResponseApi<ProductDTO>>();
            obj.Data.Id.Should().Be(prodcut.Id);
        }
        [Fact]
        public async Task ProductController_Update_ReturnsNoContentObjectResult()
        {
            //Arrange
            int id = 1;
            var updateProductDTO = new UpdateProductDTO();
            var product = new Product()
            {
                images = new List<Image>()
            };
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);
            _unitOfWork.Setup(u => u.imageRepository).Returns(_imageRepository.Object);
            _mapper.Setup(m => m.Map(updateProductDTO, product));
            _productRepository.Setup(p => p.UpdateAsync(product));
            _productRepository.Setup(p => p.GetByIdAsync(id, It.IsAny<Expression<Func<Product, object>>>())).ReturnsAsync(product);
            _imageManagement.Setup(i => i.SaveImageAync(It.IsAny<IFormFileCollection>(), It.IsAny<string>())).ReturnsAsync(new List<string>() { });
            _imageRepository.Setup(i => i.AddRangeAsync(It.IsAny<List<Image>>()));
            _imageRepository.Setup(i => i.DeleteAsync(It.IsAny<Image>()));
            _imageManagement.Setup(i => i.DeleteImageAsync(It.IsAny<string>()));

            //Act
            var result = await _sut.Update(id, updateProductDTO);

            //Assert
            result.Should().BeOfType<NoContentResult>();

        }
        [Fact]
        public async Task ProductController_Update_ReturnsNotFoundResult()
        {
            //Arrange
            int id = 0;
            var updateProductDTO = new UpdateProductDTO();
            var product = new Product();
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);

            _productRepository.Setup(p => p.GetByIdAsync(id, It.IsAny<Expression<Func<Product, object>>>())).ReturnsAsync((Product?)null!);

            //Act
            var result = await _sut.Update(id, updateProductDTO);

            //Assert
            result.Should().BeOfType<NotFoundObjectResult>();

        }

        [Fact]
        public async Task ProductController_Delete_ReturnsNoContentResult()
        {
            //Arrange
            int id = 1;
            var product = new Product();
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);
            _productRepository.Setup(p => p.DeleteAsync(product));
            _productRepository.Setup(p => p.GetByIdAsync(id)).ReturnsAsync(product);
            //Act
            var result = await _sut.Delete(id);

            //Assert
            result.Should().BeOfType<NoContentResult>();

        }

        [Fact]
        public async Task ProductController_Delete_ReturnsNotFoundObjectResult()
        {
            //Arrange
            int id = 0;
            var product = new Product();
            _unitOfWork.Setup(u => u.productRepository).Returns(_productRepository.Object);
            _productRepository.Setup(p => p.GetByIdAsync(id)).ReturnsAsync((Product?)null!);
            //Act
            var result = await _sut.Delete(id);

            //Assert
            result.Should().BeOfType<NotFoundObjectResult>();

        }
    }
}
