using BlogApp.Business.DTOs.CategoryDTOs;
using BlogApp.Business.Helpers.Exceptions.Base;
using BlogApp.Business.Helpers.Exceptions.Category;
using BlogApp.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.Xml;

namespace BlogApp.Presentation.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult>GetById(int id)
        {
            try
            {
                var category = await _service.GetByIdAsync(id);
                return Ok(category);
            }
            catch(Exception ex)
            {
                if(ex is BaseException bexp)
                {

                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode= bexp.StatusCode,
                        Message= bexp.ErrorMessage
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ex.Message
                    });
                }
            }
        }
        [HttpGet]
        public  IActionResult GetAll()
        {
            try
            {
                return Ok(_service.GetAll());
            }
            catch(Exception ex)
            {
                if (ex is BaseException bexp)
                {

                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode = bexp.StatusCode,
                        Message = bexp.ErrorMessage
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ex.Message
                    });
                }
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            try
            {
                return Ok(await _service.CreateAsync(dto));
            }
            catch (Exception ex)
            {
                if(ex is BaseException bexp)
                {
                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode= bexp.StatusCode,
                        Message= bexp.ErrorMessage
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ex.Message
                    });
                }
            }
        }
        [HttpPut]
        public async Task<IActionResult>Update(UpdateCategoryDto dto)
        {
            try
            {
                return Ok(await _service.UpdateAsync(dto));
            }
            catch (Exception ex)
            {
                if(ex is BaseException bexp)
                {
                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode= bexp.StatusCode,
                        Message= bexp.ErrorMessage
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ex.Message
                    });
                }
            }
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex is BaseException bexp)
                {
                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode = bexp.StatusCode,
                        Message = bexp.ErrorMessage
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ex.Message
                    });
                }
            }
        }
        [HttpDelete]
        [Route("SoftDelete/{id}")]
        public async Task<IActionResult>SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                if(ex is BaseException bexp)
                {
                    return StatusCode(bexp.StatusCode,new
                    {
                        StatusCode = bexp.StatusCode,
                        Message = bexp.ErrorMessage
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ex.Message
                    });

                }
            }
        }
    }
}
