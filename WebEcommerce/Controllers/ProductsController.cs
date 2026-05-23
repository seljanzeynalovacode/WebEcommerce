using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebEcommerce.Models;
using WebEcommerce.Repositeries;
using WebEcommerce.Repositeries.Interfaces;

namespace WebEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepostory _productRepository;

        public ProductsController(IProductRepostory productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Add(Product product)
        {
            var newProduct = await _productRepository.AddAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
        }
        [HttpPut]
        public async Task<IActionResult> Update(Product product)
        {
            var updatedProduct = await _productRepository.UpdateAsync(product);
            if (updatedProduct == null)
            {
                return NotFound();
            }
            return Ok(updatedProduct);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _productRepository.DeleteAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }




}
