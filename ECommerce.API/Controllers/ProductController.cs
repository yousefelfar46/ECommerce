
using Ecommerce.API.Controllers.BaseController;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOS.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers
{

    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
                 
      
        [Authorize]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParameter parameters, CancellationToken ct)
        {

            var res = await _productService.GetAllProductsAsync(parameters, ct);
            return ToActionResult(res);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id, CancellationToken ct)
        {
            var res = await _productService.GetProductByIdAsync(id, ct);
            return ToActionResult(res);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var res = await _productService.GetAllTypesAsync(ct);
            return ToActionResult(res);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrand(CancellationToken ct)
        {
            var res = await _productService.GetAllBrandsAsync(ct);
            return ToActionResult(res);
        }
    }
}

