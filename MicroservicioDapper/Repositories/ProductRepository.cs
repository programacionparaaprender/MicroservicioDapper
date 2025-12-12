using Dapper;
using MicroservicioDapper.Data;
using MicroservicioDapper.Interfaces;
using MicroservicioDapper.Models;
using MicroservicioDapper.Data;
using MicroservicioDapper.Interfaces;
using MicroservicioDapper.Models;
using System.Data;

namespace MicroservicioDapper.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly DapperContext _context;

        public ProductRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var query = "SELECT * FROM Products";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query);
                return products.ToList();
            }
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            var query = "SELECT * FROM Products WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                var product = await connection.QuerySingleOrDefaultAsync<Product>(query, new { id });
                return product;
            }
        }

        public async Task<int> CreateProductAsync(Product product)
        {
            var query = @"INSERT INTO Products (Name, Description, Price, Stock, CreatedDate) 
                         VALUES (@Name, @Description, @Price, @Stock, @CreatedDate);
                         SELECT CAST(SCOPE_IDENTITY() as int)";

            var parameters = new DynamicParameters();
            parameters.Add("Name", product.Name, DbType.String);
            parameters.Add("Description", product.Description, DbType.String);
            parameters.Add("Price", product.Price, DbType.Decimal);
            parameters.Add("Stock", product.Stock, DbType.Int32);
            parameters.Add("CreatedDate", DateTime.UtcNow, DbType.DateTime);

            using (var connection = _context.CreateConnection())
            {
                var id = await connection.QuerySingleAsync<int>(query, parameters);
                return id;
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            var query = @"UPDATE Products 
                         SET Name = @Name, Description = @Description, 
                             Price = @Price, Stock = @Stock 
                         WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                var rowsAffected = await connection.ExecuteAsync(query, product);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var query = "DELETE FROM Products WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                var rowsAffected = await connection.ExecuteAsync(query, new { id });
                return rowsAffected > 0;
            }
        }
    }
}