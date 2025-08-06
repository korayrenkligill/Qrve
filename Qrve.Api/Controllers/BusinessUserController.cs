using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.BusinessContainer.BusinessUser;
using Qrve.Application.Interfaces.Services.BusinessContainer.BusinessUser;
using Qrve.Application.Wrappers;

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
    [ProducesResponseType(typeof(Response<List<BusinessUserResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> All()
    {
        var result = await _bus.GetAllBusinessUsers();
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<BusinessUserResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _bus.GetBusinessUser(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPost("create")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateBusinessUserDto dto)
    {
        var result = await _bus.CreateBusinessUser(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("update")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] UpdateBusinessUserDto dto)
    {
        var result = await _bus.UpdateBusinessUser(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromQuery] string businessUserId)
    {
        var result = await _bus.DeleteBusinessUser(businessUserId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-businessId")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<BusinessUserResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByBusinessId([FromQuery] string businessId)
    {
        var result = await _bus.GetByBusinessId(businessId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-userId")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<BusinessUserResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUserId([FromQuery] string userId)
    {
        var result = await _bus.GetByUserId(userId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("active-user-businesses")]
    [Authorize]
    [ProducesResponseType(typeof(Response<List<DetailedBusinessListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveUserBusinesses()
    {
        var result = await _bus.GetActiveUserDetailedBusiness();
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("active-user-business")]
    [Authorize]
    [ProducesResponseType(typeof(Response<DetailedBusinessListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveUserBusiness([FromQuery] string businessId)
    {
        var result = await _bus.GetActiveUserBusiness(businessId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
}
