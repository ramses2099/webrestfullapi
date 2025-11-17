using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webrestfullapi.application.Commands;
using webrestfullapi.application.Queries;
using webrestfullapi.domain.Enitities;

namespace webrestfullapi.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly ISender _sender;

        public ProductController(ISender sender)
        {

            this._sender = sender;
        }

        [HttpPost("")]
        public async Task<IActionResult> AddProduct([FromBody] Product Product)
        {
            var result = await _sender.Send(new AddProductCommand(Product));

            return Ok(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetallProduct()
        {
            var result = await _sender.Send(new GetAllProductsQuery());

            return Ok(result);
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductById([FromRoute] int productId)
        {
            var result = await _sender.Send(new GetProductByProductIdQuery(productId));

            return Ok(result);
        }

        [HttpPut("{productId}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] int productId, [FromBody] Product Product)
        {
            var result = await _sender.Send(new UpdateProductCommand(productId, Product));

            return Ok(result);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] int productId)
        {
            var result = await _sender.Send(new DeleteProductCommand(productId));

            return Ok(result);
        }



    }
}
