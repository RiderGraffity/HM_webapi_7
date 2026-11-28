using HM_webapi_7.Model; 
namespace HM_webapi_7.ServicesInterfaces.Db
{
    public interface IDbServis
    {
        public List<ProductEntity> GetProducts();
        public bool AddProduct(ProductEntity product);
        public bool UpdateProduct(ProductEntity product);
        public bool DeleteProduct(Guid productId); 


    }
}
