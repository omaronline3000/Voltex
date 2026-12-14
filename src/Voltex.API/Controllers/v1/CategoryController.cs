using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Voltex.API.Helper;
using Voltex.Core.DTOs;
using Voltex.Core.Entities.Product;
using Voltex.Core.Interfaces;
namespace Voltex.API.Controllers.v1
{
    [ApiVersion("1.0")]
    public class CategoryController : BaseController
    {

        public CategoryController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.categoryRepository.GetAllAsync();
                    return Ok(new ResponseApi<IReadOnlyList<Category>>
                        (message: "Successfully Returned Data" , data: categories));

        }
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
                var category = await _unitOfWork.categoryRepository.GetByIdAsync(id);

                if(category is not null) 
                return Ok(new ResponseApi<Category>
                        (message: "Successfully Returned Data", data: category));
                else return NotFound(new ProblemDetails()
                {
                    Status = 404,
                    Title = "Not Found",
                    Detail = "Not Found Category with that Id"
                });
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(CategoryDTO categoryDTO)
        {

                var category = _mapper.Map<Category>(categoryDTO);

                var entity = await _unitOfWork.categoryRepository.AddAsync(category);

                var NewCategory = _mapper.Map<CategoryDTO>(entity); 

                return CreatedAtAction(nameof(GetById) ,
                    new {id = category.Id } ,
                    new ResponseApi<CategoryDTO>(message: "Successfully Created Resource" , data: NewCategory));
            
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id , UpdateCategoryDTO categoryDTO)
        {
            var category = await _unitOfWork.categoryRepository.GetByIdAsync(id);
            if (category is not null)
            {
                _mapper.Map(categoryDTO, category);
                category.Id = id;
                await _unitOfWork.categoryRepository.UpdateAsync(category);
                return NoContent();
            }
            else return NotFound(new ProblemDetails()
            {
                Status = 404,
                Title = "Not Found",
                Detail = "Not Found Category with that Id"
            });
                
           
        }
        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {

            var category = await _unitOfWork.categoryRepository.GetByIdAsync(id);
            if (category is not null)
            {
                await _unitOfWork.categoryRepository.DeleteAsync(category);
                return NoContent();
            }
            else return NotFound(new ProblemDetails()
            {
                Status = 404,
                Title = "Not Found",
                Detail = "Not Found Category with that Id"
            });

            
        }

    }
}
