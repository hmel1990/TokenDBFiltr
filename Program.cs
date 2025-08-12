using System.Reflection;
using System.Text;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseMiddleware<TokenDBFiltr.Middleware.MyLoggerMiddleware>();

app.UseMiddleware<TokenDBFiltr.Middleware.BookMiddleware>();

app.Run();

