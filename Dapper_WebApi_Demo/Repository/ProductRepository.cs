using Dapper;
using Dapper_WebApi_Demo.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Dapper_WebApi_Demo.Repository
{
    public class ProductRepository:IProductRepository
    {
        private readonly IConfiguration _config;
        public ProductRepository(IConfiguration config)
        {
            _config = config;
        }

        private IDbConnection Connection => new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            //using var cmd = new SqlCommand("SELECT * FROM Products", conn);
            //using var reader = cmd.ExecuteReader();

            //var products = new List<Product>();
            //while (reader.Read())
            //{
            //    products.Add(new Product
            //    {
            //        Id = (int)reader["Id"],
            //        Name = reader["Name"].ToString(),
            //        Price = (decimal)reader["Price"]
            //    });
            //}

            using var conn = Connection;
           
            return await conn.QueryAsync<Product>("SELECT * FROM Products");
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var conn = Connection;
            return await conn.QueryFirstOrDefaultAsync<Product>("SELECT * FROM Products WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Product product)
        {
            using var conn = Connection;
            //var query = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price); SELECT SCOPE_IDENTITY();";
            //using (var cmd = new SqlCommand(query, conn))
            //{
            //    cmd.Parameters.AddWithValue("@Name", product.Name);
            //    cmd.Parameters.AddWithValue("@Price", product.Price);
            //    await conn.OpenAsync();
            //    var result = await cmd.ExecuteScalarAsync();
            //    return Convert.ToInt32(result); // returns the newly inserted Id
            //}
            string sql = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price);";
            return await conn.ExecuteScalarAsync<int>(sql, product);
        }

        public async Task<int> UpdateAsync(Product product)
        {
            using var conn = Connection;
            string sql = "UPDATE Products SET Name = @Name, Price = @Price WHERE Id = @Id";
            return await conn.ExecuteAsync(sql, product);
        }

       
    }
}
