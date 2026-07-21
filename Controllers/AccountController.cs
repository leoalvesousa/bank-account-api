using BankAccountApi.DTOs;
using BankAccountApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BankAccountApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _service;

    public AccountsController(IAccountService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<AccountResponseDto>> CreateAsync(CreateAccountDto dto)
    {
        var account = await _service.CreateAsync(dto);

        return CreatedAtRoute(
            "GetAccountById",
            new { id = account.Id },
            account);
    }

    [HttpGet]
    public async Task<ActionResult<List<AccountResponseDto>>> GetAllAsync()
    {
        var accounts = await _service.GetAllAsync();

        return Ok(accounts);
    }

    [HttpGet("{id}", Name = "GetAccountById")]
    public async Task<ActionResult<AccountResponseDto>> GetByIdAsync(int id)
    {
        var account = await _service.GetByIdAsync(id);

        if (account is null)
            return NotFound();

        return Ok(account);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AccountResponseDto>> UpdateAsync(int id, UpdateAccountDto dto)
    {
        try
        {
            var account = await _service.UpdateAsync(id, dto);

            return Ok(account);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("{id}/deposit")]
    public async Task<ActionResult<AccountResponseDto>> DepositAsync(int id, [FromBody] decimal amount)
    {
        try
        {
            var account = await _service.DepositAsync(id, amount);

            return Ok(account);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/withdraw")]
    public async Task<ActionResult<AccountResponseDto>> WithdrawAsync(int id, [FromBody] decimal amount)
    {
        try
        {
            var account = await _service.WithdrawAsync(id, amount);

            return Ok(account);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        try
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}