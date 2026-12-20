using MeetingRoomBooking.API.Constants;
using MeetingRoomBooking.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddApplicationDependencies(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync();

app.UseExceptionHandler();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(ApiConstants.OpenApiDocumentRoute, ApiConstants.OpenApiTitle);
});

if (!app.Environment.IsDevelopment() &&
    !string.IsNullOrWhiteSpace(app.Configuration["ASPNETCORE_HTTPS_PORT"]))
{
    app.UseHttpsRedirection();
}

app.UseCors(ApiConstants.AllowAngularClientPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
