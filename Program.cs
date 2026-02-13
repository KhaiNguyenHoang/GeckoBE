using GeckoBE.Data;
using GeckoBE.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<MyDbContext>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Run();

