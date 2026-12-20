var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Registers Swagger


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    
    app.UseSwagger();     // Generates the Swagger JSON
    app.UseSwaggerUI();   // Generates the web interface
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
