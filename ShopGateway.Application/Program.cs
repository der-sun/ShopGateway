WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo{
        Title = "Gateway for shop",
        Version = "v1",
        Description = "idk for which shop, can be used for autodetails?",
        Contact = new Microsoft.OpenApi.OpenApiContact
        {
            Email = "der_sun@bk.ru", Name = "Alex"
        }
    });
});

WebApplication app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/test", () => "Hello World!");

app.Run();
