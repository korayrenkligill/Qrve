using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.ProductContainer.Product;
using Qrve.Application.Interfaces.Services.ProductContainer.Product;
using Qrve.Application.Wrappers;

namespace Qrve.Api.Controllers;

[ApiExplorerSettings(GroupName = "Products")]
[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _ps;

    public ProductController(IProductService ps)
    {
        _ps = ps;
    }

    [HttpGet("all")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<ProductResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> All()
    {
        var result = await _ps.GetAllProducts();
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
    [HttpGet("by-businessId")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<ProductResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ByBusinessId([FromQuery] string businessId)
    {
        var result = await _ps.GetByBusinessId(businessId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<ProductResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _ps.GetProduct(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPost("create")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var result = await _ps.CreateProduct(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("update")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] UpdateProductDto dto)
    {
        var result = await _ps.UpdateProduct(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromQuery] string productId)
    {
        var result = await _ps.DeleteProduct(productId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("change-is-active")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeStatus([FromQuery] string id, [FromQuery] bool status)
    {
        var result = await _ps.ChangeIsActive(id, status);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
}

