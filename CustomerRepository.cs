using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype;

public record Customer(int Id, string FullName, int Priority)
{
    public override string ToString() => $"#{Id}  {FullName}  (Priority {Priority})";
}

public class CustomerRepository(string connectionString)
{
    public void Initialize()
    {
        var builder = new SqlConnectionStringBuilder(connectionString) { InitialCatalog = "master" };
        using (var master = new SqlConnection(builder.ConnectionString))
        {
            master.Open();
            using var create = new SqlCommand("IF DB_ID(N'Week4Lab') IS NULL CREATE DATABASE Week4Lab;", master);
            create.ExecuteNonQuery();
        }

        Execute(@"IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
            CREATE TABLE dbo.Customers (
                CustomerId INT IDENTITY(1,1) PRIMARY KEY,
                FullName NVARCHAR(100) NOT NULL,
                Priority INT NOT NULL CHECK (Priority BETWEEN 1 AND 4));");
    }

    public int Add(string name, int priority) =>
        Execute("INSERT INTO dbo.Customers (FullName, Priority) VALUES (@name, @priority);",
            Name(name), Number("@priority", priority));

    public List<Customer> GetAll()
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(
            "SELECT CustomerId, FullName, Priority FROM dbo.Customers ORDER BY CustomerId;", connection);
        using var reader = command.ExecuteReader();
        var customers = new List<Customer>();
        while (reader.Read())
            customers.Add(new Customer(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2)));
        return customers;
    }

    public int Update(int id, string name, int priority) =>
        Execute("UPDATE dbo.Customers SET FullName = @name, Priority = @priority WHERE CustomerId = @id;",
            Name(name), Number("@priority", priority), Number("@id", id));

    public int Delete(int id) =>
        Execute("DELETE FROM dbo.Customers WHERE CustomerId = @id;", Number("@id", id));

    private int Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        return command.ExecuteNonQuery();
    }

    private static SqlParameter Name(string value) =>
        new("@name", SqlDbType.NVarChar, 100) { Value = value };

    private static SqlParameter Number(string key, int value) =>
        new(key, SqlDbType.Int) { Value = value };
}
