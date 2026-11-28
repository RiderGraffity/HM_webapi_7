
using HM_webapi_7.Model; 
namespace HM_webapi_7.ServicesInterfaces.Db
{
    public class DbServis : IDbServis 
    {
        private readonly ProductsDbContext _DbContext; 

        public DbServis(ProductsDbContext dbContext)
        {
            _DbContext = dbContext;
        } 

        public List<ProductEntity> GetProducts()
        {
            try
            {
                var products = _DbContext.Products.ToList();
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public bool AddProduct(ProductEntity product)
        {
            try
            {
                _DbContext.Products.Add(product);
                _DbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;   
            }
        } 

        public bool UpdateProduct(ProductEntity product)
        {
            try
            {
                var existingProduct = _DbContext.Products.Find(product.Id);
                if (existingProduct == null)
                {
                    return false;
                }
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Quantity = product.Quantity;
                _DbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        
        public bool DeleteProduct(Guid productId)
        {
            try
            {
                var product = _DbContext.Products.Find(productId);
                if (product == null)
                {
                    return false;
                }
                _DbContext.Products.Remove(product);
                _DbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        } 
    }
}
