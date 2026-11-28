using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.Model; 
namespace HM_webapi_7.Controllers
{
    [ApiController]
    [Route("api")] 
    public class ShopController : ControllerBase
    {
        private readonly IDbServis _dbServis; 

        public ShopController(IDbServis dbServis)
        {
            _dbServis = dbServis;
        }
        [HttpGet("get-products")]
        public IActionResult GetProducts()
        {
           try
            {
                return Ok(new
                {
                    Status = 200,
                    data = _dbServis.GetProducts(),
                    message = "All is ok"
                }); 
            }catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = $"Error: {ex.Message}"
                });
            }
        }

        [HttpPost("add-product")]
        public IActionResult AddProduct([FromBody] ProductEntity product)
        {
            try
            {
                if(_dbServis.AddProduct(product))
                {
                    return Ok(new
                    {
                        Status = 200,  
                        message = "Product added successfully"
                    }); 
                }else
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Failed to add product"
                    }); 
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = $"Error: {ex.Message}" 
                });
            }
        }

        [HttpPost("update-product")]
        public IActionResult UpdateProduct([FromBody] ProductEntity product)
        {
            try
            {
                if (_dbServis.UpdateProduct(product))
                {
                    return Ok(new
                    {
                        Status = 200,
                        message = "Product updated successfully"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Failed to update product"
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = $"Error: {ex.Message}"
                });
            }
        }

        [HttpDelete("delete-product/{productId}")]
        public IActionResult DeleteProduct( Guid productId)
        {
            try
            {
                if (_dbServis.DeleteProduct(productId))
                {
                    return Ok(new
                    {
                        Status = 200,
                        message = "Product deleted successfully"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Failed to delete product"
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = $"Error: {ex.Message}"
                });
            }
        } 
    }
}
