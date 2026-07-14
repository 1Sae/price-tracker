using Dapper;
using Microsoft.Data.SqlClient;
using PriceComparisonAPI.Data;
using PriceComparisonAPI.DTOs;
using PriceComparisonAPI.Interfaces;

namespace PriceComparisonAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly Database _database;

    public ProductRepository(Database database)
    {
        _database = database;
    }

    public List<ProductListDto> GetAllProducts()
    {
        using SqlConnection connection = _database.GetConnection();

        string sql =
        """
        SELECT
            p.Id,
            p.Name AS Product,
            b.Name AS Brand,
            c.Name AS Category,
            s.Name AS Store,
            pp.Price,
            pp.LastUpdated
        FROM Products p
        JOIN Brands b
            ON p.BrandId = b.Id
        JOIN Categories c
            ON p.CategoryId = c.Id
        JOIN ProductPrices pp
            ON p.Id = pp.ProductId
        JOIN Stores s
            ON pp.StoreId = s.Id;
        """;

        return connection.Query<ProductListDto>(sql).ToList();
    }

    public ProductDetailsDto? GetProductById(int id)
    {
        using SqlConnection connection = _database.GetConnection();

        string productSql =
        """
        SELECT
            p.Id,
            p.Name AS Product,
            b.Name AS Brand,
            c.Name AS Category,
            p.ImageUrl
        FROM Products p
        JOIN Brands b
            ON p.BrandId = b.Id
        JOIN Categories c
            ON p.CategoryId = c.Id
        WHERE p.Id = @Id;
        """;

        ProductDetailsDto? product =
            connection.QueryFirstOrDefault<ProductDetailsDto>(
                productSql,
                new { Id = id });

        if (product == null)
        {
            return null;
        }

        string pricesSql =
        """
        SELECT
            s.Name AS Store,
            pp.Price,
            pp.LastUpdated
        FROM ProductPrices pp
        JOIN Stores s
            ON pp.StoreId = s.Id
        WHERE pp.ProductId = @Id
        ORDER BY pp.Price;
        """;

        product.Prices =
            connection.Query<ProductPriceDto>(
                pricesSql,
                new { Id = id })
            .ToList();

        return product;
    }

    public void AddProduct(CreateProductDto product)
    {
        using SqlConnection connection = _database.GetConnection();

        string sql =
        """
        INSERT INTO Products
        (
            Name,
            BrandId,
            CategoryId,
            ImageUrl
        )
        VALUES
        (
            @Name,
            @BrandId,
            @CategoryId,
            @ImageUrl
        );
        """;

        connection.Execute(sql, product);
    }
}