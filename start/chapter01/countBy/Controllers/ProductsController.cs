using Microsoft.AspNetCore.Mvc;
using CountBy.Models;
using CountBy.Services;

namespace CountBy.Controllers;

[Route("[controller]")]
[ApiController]
public class ProductsController(IProductReadService productReadService, ILogger<ProductsController> logger) : ControllerBase
{
    // GET: /Products
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ProductDTO>))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllProducts()
    {
        logger.LogInformation("Retrieving all products");

        try
        {
            var products = await productReadService.GetAllProductsAsync();

            if (!products.Any())
                return NoContent();

            return Ok(products);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving all products");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    // GET: /Products/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDTO>> GetAProduct(int id)
    {
        logger.LogInformation($"Retrieving product with id {id}");

        try
        {
            var product = await productReadService.GetAProductAsync(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"An error occurred while retrieving product with id {id}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet("CategoryInfo")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CategoryDTO>))]
    [ProducesResponseType(StatusCodes.Status204NoContent, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategoryInfo(IProductsService productsService)
    {
        logger.LogInformation("Retrieving Category Info");
        try
        {
            var products = await productsService.GetCategoryInfoAsync();
            if (!products.Any())
            {
                return Problem(
                detail: "An unexpected error occurred while processing your request.",
                title: "Internal Server Error",
                statusCode: StatusCodes.Status204NoContent,
                instance: HttpContext.TraceIdentifier
            );
            }
            return Ok(products);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving all products");
            return Problem(
                detail: "An unexpected error occurred while  processing your request.",
                title: "Internal Server Error",
                statusCode: StatusCodes.Status500InternalServerError,
                instance: HttpContext.TraceIdentifier
            );
        }
    }
}
