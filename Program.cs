using IdentityService.Models.Login;
using IdentityService.Models.Menus;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;



var builder = WebApplication.CreateBuilder(args);

// ---------DbContext------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------- Identity -----------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ----- Controllers---------
builder.Services.AddControllers();

// ----------------- Swagger -----------------
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "IdentityService",
//        Version = "v1"
//    });

//    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Name = "Authorization",
//        Type = SecuritySchemeType.Http,
//        Scheme = "bearer",
//        BearerFormat = "JWT",
//        In = ParameterLocation.Header,
//        Description = "Enter: Bearer {your JWT token}"
//    });

//    c.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            Array.Empty<string>()
//        }
//    });
//});


// ----------------- CORS -----------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ------- JWT Authentication----------
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            RoleClaimType = ClaimTypes.Role
        };
    });

var app = builder.Build();

////----Roles------
//using (var scope = app.Services.CreateScope())
//{
//    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

//    string[] roles = { "Admin", "Supplier", "Buyer" };

//    foreach (var role in roles)
//    {
//        if (!await roleManager.RoleExistsAsync(role))
//        {
//            await roleManager.CreateAsync(new IdentityRole(role));
//        }
//    }
//}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // 1️⃣ Seed Roles
    string[] roles = { "Admin", "Supplier", "Buyer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    if (!context.Menus.Any())
    {
        var homeMenu = new Menu
        {
            moduleName = "Home",
            isActive = "Y",
            createdBy = "System",
            createdDate = DateTime.UtcNow,
            SubMenus = new List<Submenu>()
        };

        var supplierRegMenu = new Menu
        {
            moduleName = "Supplier Registration",
            isActive = "Y",
            createdBy = "System",
            createdDate = DateTime.UtcNow,
            SubMenus = new List<Submenu>
            {
                new Submenu { submodule = "Personal Details", isActive = "Y", createdBy = "System" },
                new Submenu { submodule  = "Business Details", isActive = "Y", createdBy = "System" },
                new Submenu { submodule = "Address Details", isActive = "Y", createdBy = "System" }
            }
        };

        var advanceShipmentMenu = new Menu
        {
            moduleName = "Advance Shipment",
            isActive = "Y",
            createdBy = "System",
            createdDate = DateTime.UtcNow,
            SubMenus = new List<Submenu>()
        };

        var transactionMenu = new Menu
        {
            moduleName = "Transaction Data",
            isActive = "Y",
            createdBy = "System",
            createdDate = DateTime.UtcNow,
            SubMenus = new List<Submenu>()
        };

        var documentMenu = new Menu
        {
            moduleName = "Document",
            isActive = "Y",
            createdBy = "System",
            createdDate = DateTime.UtcNow,
            SubMenus = new List<Submenu>()
        };

        context.Menus.AddRange(homeMenu, supplierRegMenu, advanceShipmentMenu, transactionMenu, documentMenu);
        await context.SaveChangesAsync();
    }

    // Security Role-Menu mapping
    if (!context.Security.Any())
    {
        var adminRoleId = (await roleManager.FindByNameAsync("Admin")).Id;
        var supplierRoleId = (await roleManager.FindByNameAsync("Supplier")).Id;
        var buyerRoleId = (await roleManager.FindByNameAsync("Buyer")).Id;

        var menus = await context.Menus.Include(m => m.SubMenus).ToListAsync();
        var existingSecurity = await context.Security.ToListAsync();
        foreach (var sec in existingSecurity)
        {
            sec.CanView = true;
        }
        await context.SaveChangesAsync();
        var securities = new List<Security>();

        foreach (var menu in menus)
        {
            // Admin can view all menus
            securities.Add(new Security { RoleId = adminRoleId, MenuId = menu.menuId, CanView = true });

            // Supplier can see specific menus
            if (menu.moduleName == "Home" || menu.moduleName == "Supplier Registration" || menu.moduleName == "Advance Shipment" || menu.moduleName == "Transaction Data" || menu.moduleName == "Document")
            {
                securities.Add(new Security { RoleId = supplierRoleId, MenuId = menu.menuId, CanView = true });
            }

            // Buyer can only see Home and Transaction Data 
            if (menu.moduleName == "Home" || menu.moduleName == "Transaction Data")
            {
                securities.Add(new Security { RoleId = buyerRoleId, MenuId = menu.menuId, CanView = true });
            }
             
        }

        context.Security.AddRange(securities);
        await context.SaveChangesAsync();
    }
}




// ------- Middleware-------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DemoAPI v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();


