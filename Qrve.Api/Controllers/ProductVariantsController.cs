using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Qrve.Application.DTOs.ProductContainer.ProductOptions;
using Qrve.Application.DTOs.ProductContainer.ProductVariants;
using Qrve.Application.Interfaces.Services.ProductContainer.Product;
using Qrve.Application.Wrappers;

namespace Qrve.Api.Controllers
{
    [ApiExplorerSettings(GroupName = "Products")]
    [Route("api/[controller]")]
    [ApiController]

    public class ProductVariantsController : ControllerBase
    {
        private readonly IProductService _ps;

        public ProductVariantsController(IProductService ps)
        {
            _ps = ps;
        }

        [HttpGet("by-product-id/{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(Response<List<ProductVariantsResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ByProduct(string id)
        {
            var result = await _ps.GetProductVariantsByProductId(id);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);
            return Ok(result);
        }

        [HttpPost("add")]
        [Authorize]
        [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
        public async Task<IActionResult> Add(CreateProductVariantsDto dto)
        {
            var result = await _ps.AddProductVariants(dto);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);
            return Ok(result);
        }

        [HttpPatch("update")]
        [Authorize]
        [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateProductVariantsDto dto)
        {
            var result = await _ps.UpdateProductVariants(dto);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);
            return Ok(result);
        }

        [HttpDelete("delete")]
        [Authorize]
        [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _ps.DeleteProductVariants(id);
            if (!result.IsSuccess)
                return StatusCode(result.StatusCode, result);
            return Ok(result);
        }
    }
}
