using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.ProductContainer.ProductLikes;
using Qrve.Application.Interfaces.Services.ProductContainer.Product;

namespace Qrve.Api.Controllers;

[ApiExplorerSettings(GroupName = "Products")]
[Route("api/[controller]")]
[ApiController]
public class ProductLikesController : ControllerBase
{
    private readonly IProductService _ps;

    public ProductLikesController(IProductService ps)
    {
        _ps = ps;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Add(CreateProductLikesDto dto)
    {
        var result = await _ps.LikeOrDisslikeProject(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _ps.DeleteLikeOrDisslikeProject(id);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result);
        return Ok(result);
    }
}
