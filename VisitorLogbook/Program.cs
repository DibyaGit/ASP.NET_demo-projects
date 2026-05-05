var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

// --- OUR CUSTOM MIDDLEWARE STARTS HERE ---
app.Use(async (context, next) =>
{
    // 1. This happens as the request comes IN
    Console.WriteLine($"Greeting Middleware: Someone is visiting {context.Request.Path} at {DateTime.Now}");

    // 2. Pass the request to the next step in the pipeline
    await next.Invoke(); 

    // 3. This happens as the response goes OUT
    Console.WriteLine($"Greeting Middleware: We finished loading {context.Request.Path}");
});
// --- OUR CUSTOM MIDDLEWARE ENDS HERE ---

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();