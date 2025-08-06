using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.ProductContainer.ProductContents;
using Qrve.Application.DTOs.ProductContainer.ProductOptions;
using Qrve.Application.Interfaces.Services.ProductContainer.Product;
using Qrve.Application.Wrappers;

namespace Qrve.Api.Controllers;

[ApiExplorerSettings(GroupName = "Products")]
[Route("api/[controller]")]
[ApiController]
public class ProductOptionsController : ControllerBase
{
    private readonly IProductService _ps;

    public ProductOptionsController(IProductService ps)
    {
        _ps = ps;
    }

    [HttpGet("by-product-id/{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<ProductOptionsResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ByProduct(string id)
    {
        var result = await _ps.GetProductOptionsByProductId(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPost("add")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Add(CreateProductOptionsDto dto)
    {
        var result = await _ps.AddProductOption(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpPatch("update")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(UpdateProductOptionsDto dto)
    {
        var result = await _ps.UpdateProductOption(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete("delete")]
    [Authorize]
    [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _ps.DeleteProductOption(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
}
