using System.Reflection;
using System.Text;
using Azure;
using Azure.Core;
using Microsoft.Data.SqlClient;

namespace TokenDBFiltr.Middleware
{
    public class BookMiddleware
    {
        private readonly RequestDelegate next;
        private readonly IConfiguration configuration;

        public BookMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            this.next = next;
            this.configuration = configuration;
        }

        public class Book {
            public int? Id { get; set; }

            public string? Name { get; set; }

            public string? Category { get; set; }
        } 
        public async Task InvokeAsync(HttpContext context)
        {

            var token = context.Request.Query["token"];

            var category = context.Request.Query["category"].ToString();
            string sql = "SELECT Id, Name, Category FROM Books WHERE Category = @Category";

            var response = context.Response;

            //var configurationService = app.Services.GetService<IConfiguration>();
            string? connectionString = configuration["ConnectionStrings:DefaultConnection"];

            if (context.Request.Path == "/getbooks" & token == "123"  )
            {

                List<Book> books = new List<Book>();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Category", category);

                     
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (!reader.HasRows)
                            {
                                response.StatusCode = 404;
                                await response.WriteAsync(GenerateHtmlPage("", "No books found in this category"));
                                return;
                            }
                            while (await reader.ReadAsync())
                            {
                                if (reader.HasRows)
                                {
                                    while (await reader.ReadAsync())
                                    {
                                        books.Add(new Book
                                        {
                                            Id = reader.GetInt32(0),
                                            Name = reader.GetString(1).Trim(),
                                            Category = reader.GetString(2).Trim()
                                        });
                                    }
                                }

                            }
                        }
                    }

                }
                await response.WriteAsync(GenerateHtmlPage(BuildHtmlTable(books), "All Users from DataBase"));
            }
            else if (context.Request.Path == "/allbooks")
            {
                List<Book> books = new List<Book>();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    sql = "SELECT Id, Name, Category FROM Books";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                if (reader.HasRows)
                                {
                                    while (await reader.ReadAsync())
                                    {
                                        books.Add(new Book
                                        {
                                            Id = reader.GetInt32(0),
                                            Name = reader.GetString(1).Trim(),
                                            Category = reader.GetString(2).Trim()
                                        });
                                    }
                                }

                            }
                        }
                    }

                }
                await response.WriteAsync(GenerateHtmlPage(BuildHtmlTable(books), "All Users from DataBase"));
            }

            else
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Token is invalid");
    }
        }

        static string BuildHtmlTable<T>(IEnumerable<T> collection)
        {
            StringBuilder tableHtml = new StringBuilder();
            tableHtml.Append("<table class = \"table\">");

            PropertyInfo[] properties = typeof(T).GetProperties();

            tableHtml.Append("<tr>");
            foreach (PropertyInfo property in properties)
            {
                tableHtml.Append($"<th>{property.Name}</th>");
            }
            tableHtml.Append("</tr>");

            foreach (T item in collection)
            {
                tableHtml.Append("<tr>");
                foreach (PropertyInfo property in properties)
                {
                    object? value = property.GetValue(item);
                    tableHtml.Append($"<td>{value}</td>");
                }
                tableHtml.Append("</tr>");
            }

            tableHtml.Append("</table>");
            return tableHtml.ToString();
        }

        static string GenerateHtmlPage(string body, string header)
        {
            string html = $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8" />
            <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha3/dist/css/bootstrap.min.css" rel="stylesheet" 
            integrity="sha384-KK94CHFLLe+nY2dmCWGMq91rCGa5gtU4mk92HdvYe+M/SXH301p5ILy+dN9+nJOZ" crossorigin="anonymous">
            <title>{header}</title>
        </head>
        <body>
        <div class="container">
        <h2 class="d-flex justify-content-center">{header}</h2>
        <div class="mt-5"></div>
        {body}
            <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha3/dist/js/bootstrap.bundle.min.js"
            integrity="sha384-ENjdO4Dr2bkBIFxQpeoTz1HIcje39Wm4jDKdf19U8gI4ddQ3GYNS7NTKfAdVQSZe" crossorigin="anonymous"></script>
        </div>
        </body>
        </html>
        """;
            return html;
        }

    }
}
