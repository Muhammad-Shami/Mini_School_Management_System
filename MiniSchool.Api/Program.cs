var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Middleware lines (checkpoints)

app.UseHttpsRedirection();  // come from secure path

app.UseAuthorization();   //checks whether the request sender is allowed to send this request?

app.MapControllers();  //connects URLs to controllers

app.Run();  //starts the web server and switches the app on
