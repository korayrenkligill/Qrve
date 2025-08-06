using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.ProductContainer.Category;
using Qrve.Application.Interfaces.Services.ProductContainer.Category;
using Qrve.Application.Wrappers;

namespace Qrve.Api.Controllers;

[ApiExplorerSettings(GroupName = "Products")]
[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _cs;

    public CategoryController(ICategoryService cs)
    {
        _cs = cs;
    }

    [HttpGet("all")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<CategoryResponseWithoutProductsDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> All()
    {
        var result = await _cs.GetAll();
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<CategoryResponseWithoutProductsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _cs.GetById(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPost("create")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var result = await _cs.Create(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("update")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] UpdateCategoryDto dto)
    {
        var result = await _cs.Update(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromQuery] string categoryId)
    {
        var result = await _cs.Delete(categoryId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("by-businessId")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<CategoryResponseWithoutProductsDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByBusinessId([FromQuery] string businessId)
    {
        var result = await _cs.GetByBusinessId(businessId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

}
