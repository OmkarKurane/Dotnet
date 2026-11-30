using MiddlewareDemo.Demo;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
app.Use(async (context,next)=>
{
    Console.WriteLine("Midlleware 1 - Before");
    await next();
    Console.WriteLine("Midllware 1 - After");
});

app.Use(async (context,next)=>
{
    Console.WriteLine("Midlleware 2 - Before");
    await next();
    Console.WriteLine("Midllware 2 - After");
});

app.Use(async (context,next)=>

{
    Console.WriteLine("Midlleware 3 - Before");
    await next();
    Console.WriteLine("Midllware 3 - After");
});

app.MapGet("/products",()=>
{
    return new[]
    {
        new{Id=1,Name="Laptop"},
        new{Id=2,Name="Keyboard"}
    };
});

app.Run();


