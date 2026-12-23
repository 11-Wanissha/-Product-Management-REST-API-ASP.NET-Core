using Microsoft.AspNetCore.Mvc;
using webapi.Models;
using Microsoft.Data.SqlClient;


namespace WebAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IConfiguration connectionString) : ControllerBase {
       
        private readonly string _connectionString = connectionString.GetConnectionString("SqlServerDb") ?? throw new InvalidOperationException("Connection string not found");
    
    [HttpPost]
    public IActionResult CreateProduct(ProductsDto productsDto) {
            try {
                using (var connection = new SqlConnection(_connectionString)) {
                connection.Open();

                string query = "INSERT INTO products " + 
                "(name, brand, category, price, description) VALUES " +
                "(@name, @brand, @category, @price, @description)";
                
                using (var command = new SqlCommand(query, connection)){
                    command.Parameters.AddWithValue("@name", productsDto.Name);
                    command.Parameters.AddWithValue("@category", productsDto.Category);
                    command.Parameters.AddWithValue("@brand", productsDto.Brand);
                    command.Parameters.AddWithValue("@price", productsDto.Price);
                    command.Parameters.AddWithValue("@description", productsDto.Description);
                    command.ExecuteNonQuery();
                }
            }
            } catch(Exception e) {
                ModelState.AddModelError("Products", e.ToString());
                return BadRequest(ModelState);
            }
            return Ok();
        }
    [HttpGet]
    public IActionResult getProducts()
    {
            List<Products> products = new List<Products>();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Products";
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Products productsRead = new Products();
                                productsRead.Id = reader.GetInt32(0);
                                productsRead.Name = reader.GetString(1);
                                productsRead.Brand = reader.GetString(2);
                                productsRead.Category = reader.GetString(3);
                                productsRead.Price = reader.GetDecimal(4);
                                productsRead.Description = reader.GetString(5);
                                productsRead.CreateAt = reader.GetDateTime(6);

                                products.Add(productsRead);
                            }
                        }
                    }
                
                }
            } catch (Exception e)
            {
               ModelState.AddModelError("Products", e.ToString());
               return BadRequest(ModelState); 
            }
            return Ok(products);
    }
    
    [HttpGet("{id}")]
    public IActionResult getProductById(int id) {
            Products products = new Products();
            try {
                using (var connection = new SqlConnection(_connectionString)) {
                    connection.Open();
                    string query = "SELECT * FROM PRODUCTS WHERE id=@id";
                    using (var command = new SqlCommand(query, connection)) {
                        command.Parameters.AddWithValue("@id", id);
                        using(var reader = command.ExecuteReader()) {
                            if(reader.Read()) {
                                products.Id = reader.GetInt32(0);
                                products.Name = reader.GetString(1);
                                products.Brand = reader.GetString(2);
                                products.Category = reader.GetString(3);
                                products.Price = reader.GetDecimal(4);
                                products.Description = reader.GetString(5);
                                products.CreateAt = reader.GetDateTime(6);
                            } else {
                                return NotFound();
                            }
                        }
                    }
                }
            } catch (Exception e) {
                ModelState.AddModelError("Products", e.ToString());
                return BadRequest(ModelState);
            }
            return Ok(products);
        }
   
    [HttpPatch("{id}")]
    public IActionResult updateProduct(int id, ProductsDto productsDto) {
        try
        {
                
            
        using (var connection = new SqlConnection(_connectionString)) {
                connection.Open();

                string query = "UPDATE Products SET name=@name, brand=@brand, category=@category, price=@price, description=@description WHERE id=@id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", productsDto.Name);
                    command.Parameters.AddWithValue("@brand", productsDto.Brand);
                    command.Parameters.AddWithValue("@category", productsDto.Category);
                    command.Parameters.AddWithValue("@price", productsDto.Price);
                    command.Parameters.AddWithValue("@description", productsDto.Description);

                    command.ExecuteNonQuery();
                }
            }
        } catch (Exception e) {
                ModelState.AddModelError("Products", e.ToString());
                return BadRequest(ModelState);
        }
            return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult deleteProduct(int id)
        {
        try {
                using (var connection = new SqlConnection(_connectionString)) {
                connection.Open();
                string query = "DELETE FROM Products WHERE id=@id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        } catch (Exception e) {
                ModelState.AddModelError("Products", e.ToString());
                return BadRequest(ModelState);
        }
           
            return Ok();
        }
    }
}
