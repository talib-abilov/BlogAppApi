using BlogApp.Business.DTOs.UserDTOs;
using BlogApp.Business.Helpers.Exceptions.Base;
using BlogApp.Business.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _service;

        public AuthController(IUserService service)
        {
            _service = service;
        }

        [HttpPost("[Action]")]
        public async Task<IActionResult> Register([FromForm]RegisterDto dto)
        {
            try
            {
                await _service.Register(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                if(ex is BaseException bexp)
                {
                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode = bexp.StatusCode,
                        Message = bexp.Message
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode=StatusCodes.Status400BadRequest,
                        ErrorMessage = ex.Message
                    });
                }
            }
        }
        [HttpPost("[Action]")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                return Ok(await _service.Login(dto));
            }
            catch (Exception ex)
            {
                if (ex is BaseException bexp)
                {
                    return StatusCode(bexp.StatusCode, new
                    {
                        StatusCode = bexp.StatusCode,
                        Message = bexp.Message
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        ErrorMessage = ex.Message
                    });
                }
            }
        }
    }
}
