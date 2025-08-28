using Ecommerse.App;
using Ecommerse.App.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<EcommerseContext>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "Ecommerse.App.Session";
});

builder.Services.AddRazorPages().AddRazorPagesOptions(options =>
{
    options.Conventions.AddPageRoute("/Error403", "/Error/403");
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();


app.UseRouting();
CultureInfo.CurrentCulture= new CultureInfo("en-US");
app.UseAuthentication();
app.UseAuthorization();

app.UseSession();
app.MapRazorPages();



using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<EcommerseContext>();
        context.Database.EnsureCreated();


        var admin = new User { Username = "admin", Password = "admin", Role = "Admin" };
        var user1 = new User { Username = "user", Password = "user", Role = "User" };
        context.Users.Add(admin);
        context.Users.Add(user1);

        for (int i = 1; i <= 6; i++)
        {
            var category = new Category { Name = $"Category {i}" };
            for (int j = 1; j <= 6; j++)
            {
                context.Products.Add(new Product { Name = $"Product {i}-{j}", Price=(21.37m * i), Category = category, CategoryID = category.Id });
            }
            context.Categories.Add(category);
        }
        var cat = new Category { Name = $"Category" };
        var prod = new Product { Name = "test", Price = (21.37m), Category = cat, CategoryID = cat.Id };
        var user = new User { Username = "admin", Password = "admin", Role = "Admin" };
        context.CartItems.Add(new CartItem { Product = prod, UserID = user.Id, Quantity = 1});
        context.SaveChanges();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}


app.Run();
