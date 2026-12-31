using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Subcatalog.Application.Products;
using Subcatalog.Application.Subcategories;

namespace SubcatalogWebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/subcatalog")]
    public class SubcatalogController : ControllerBase
    {
        private readonly ISender _sender;

        public SubcatalogController(ISender sender)
        {
            _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        }

        private static readonly HashSet<string> ReservedQueryKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "search", "minPrice", "maxPrice", "page", "pageSize"
        };

        [HttpGet("categories/{categoryId:guid}/subcategories")]
        [ProducesResponseType(typeof(IReadOnlyList<SubcategoryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubcategoriesByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken)
        {
            var query = new GetSubcategoriesByCategoryIdQuery(categoryId);
            var subcategories = await _sender.Send(query, cancellationToken);
            return Ok(subcategories);
        }

        [HttpGet("subcategories/{subcategoryId:guid}/products")]
        [ProducesResponseType(typeof(IReadOnlyList<ProductDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProducts(
            Guid subcategoryId,
            [FromQuery] string? search,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            CancellationToken cancellationToken,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20
            )
        {
            var filters = Request.Query.Where(q => !ReservedQueryKeys.Contains(q.Key))
                .ToDictionary(q => q.Key, q => (IReadOnlyList<string>)q.Value.OfType<string>().ToList());
            var query = new GetProductsInSubcategoryQuery(subcategoryId, search, minPrice, maxPrice, page, pageSize, filters);
            var result = await _sender.Send(query, cancellationToken);
            return Ok(result);
        }

    }
}
