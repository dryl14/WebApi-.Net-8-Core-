using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApiBoilerPlate.Application.Service;
using WebApiBoilerPlate.Domain.Entities;

namespace WebApiBoilerPlate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // GET: api/products/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Product>> GetById(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdProduct = await _productService.CreateProductAsync(product);

            // Return 201 Created with URI of new product
            return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
        }

        // PUT: api/products/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, Product product)
        {
            if (id != product.Id) return BadRequest("Product ID mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var exists = await _productService.GetProductByIdAsync(id);
            if (exists == null) return NotFound();

            await _productService.UpdateProductAsync(product);
            return NoContent();
        }

        // PATCH: api/products/{id}
        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Patch(Guid id, Microsoft.AspNetCore.JsonPatch.JsonPatchDocument<Product> patchDoc)
        {
            if (patchDoc == null) return BadRequest();

            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            patchDoc.ApplyTo(product, ModelState);

            if (!TryValidateModel(product))
                return ValidationProblem(ModelState);

            await _productService.UpdateProductAsync(product);

            return NoContent();
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            await _productService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}
