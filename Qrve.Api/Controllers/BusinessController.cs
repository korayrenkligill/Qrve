using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.BusinessContainer.Business;
using Qrve.Application.DTOs.UserContainer.Auth;
using Qrve.Application.Interfaces.Services.BusinessContainer.Business;
using Qrve.Application.Wrappers;
using Qrve.Domain.Enums.Businesses;

namespace Qrve.Api.Controllers;

[ApiExplorerSettings(GroupName = "Businesses")]
[ApiController]
[Route("api/[controller]")]
public class BusinessController : ControllerBase
{
    private readonly IBusinessService _bs;

    public BusinessController(IBusinessService bs)
    {
        _bs = bs;
    }

    [HttpGet("all")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<BusinessResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllBusiness()
    {
        var result = await _bs.GetAllBusiness();
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<BusinessResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBusiness(string id)
    {
        var result = await _bs.GetBusiness(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPost("create")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateBusiness(CreateBusinessDto dto)
    {
        var result = await _bs.CreateBusiness(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("update")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateBusiness(UpdateBusinessDto dto)
    {
        var result = await _bs.UpdateBusiness(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteBusiness(string id)
    {
        var result = await _bs.DeleteBusiness(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-slug")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<BusinessResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBusinessBySlug([FromQuery] string slug)
    {
        var result = await _bs.GetBySlug(slug);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-type")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<BusinessResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBusinessByType([FromQuery] BusinessType type)
    {
        var result = await _bs.GetByType(type);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
}


