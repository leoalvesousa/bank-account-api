using BankAccountApi.DTOs;
using BankAccountApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankAccountApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _service;

    public AuthController(IUserService service)
    {
        _service = service;
    }


    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> RegisterAsync(CreateUserDto dto)
    {
        try
        {
            var user = await _service.RegisterAsync(dto);

            return Ok(user);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> LoginAsync(LoginDto dto)
    {
        try
        {
            var response = await _service.LoginAsync(dto);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}