var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
//ADD CORS POLICY
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
var app = builder.Build();
app.UseRouting();
// Configure the HTTP request pipeline.


app.UseCors("AllowAll");
//app.UseAuthorization();
app.MapControllers();
app.Run();
