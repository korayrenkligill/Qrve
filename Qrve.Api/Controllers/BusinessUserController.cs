using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.BusinessContainer.BusinessUser;
using Qrve.Application.Interfaces.Services.BusinessContainer.BusinessUser;

namespace Qrve.Api.Controllers;

[ApiExplorerSettings(GroupName = "Businesses")]
[Route("api/[controller]")]
[ApiController]
public class BusinessUserController : ControllerBase
{
    private readonly IBusinessUserService _bus;

    public BusinessUserController(IBusinessUserService bus)
    {
        _bus = bus;
    }

    [HttpGet("all")]
    [AllowAnonymous]
    public async Task<IActionResult> All()
    {
        var result = await _bus.GetAllBusinessUsers();
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _bus.GetBusinessUser(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPost("create")]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateBusinessUserDto dto)
    {
        var result = await _bus.CreateBusinessUser(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("update")]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] UpdateBusinessUserDto dto)
    {
        var result = await _bus.UpdateBusinessUser(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize]
    public async Task<IActionResult> Delete([FromQuery] string businessUserId)
    {
        var result = await _bus.DeleteBusinessUser(businessUserId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-businessId")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByBusinessId([FromQuery] string businessId)
    {
        var result = await _bus.GetByBusinessId(businessId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-userId")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByUserId([FromQuery] string userId)
    {
        var result = await _bus.GetByUserId(userId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
}
