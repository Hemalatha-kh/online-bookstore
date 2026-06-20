using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OnlineBookStore.Data;
using OnlineBookStore.Interfaces;
using OnlineBookStore.Repositories;
using OnlineBookStore.Services;

var builder = WebApplication.CreateBuilder(args);

/* ---------------- CONTROLLERS ---------------- */
builder.Services.AddControllers();

/* ---------------- CORS (IMPORTANT for login.html) ---------------- */
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

/* ---------------- DATABASE (MySQL) ---------------- */
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))
    ));

/* ---------------- DEPENDENCY INJECTION ---------------- */
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

/* ---------------- JWT AUTHENTICATION ---------------- */
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("THIS_IS_SUPER_SECRET_KEY_123"))
    };
});

/* ---------------- AUTHORIZATION ---------------- */
builder.Services.AddAuthorization();

/* ---------------- SWAGGER ---------------- */
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

/* ---------------- DATABASE CONNECTION TEST ---------------- */
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (db.Database.CanConnect())
    {
        Console.WriteLine("✅ Database Connected Successfully");
    }
    else
    {
        Console.WriteLine("❌ Database Connection Failed");
    }
}

/* ---------------- MIDDLEWARE PIPELINE ---------------- */
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

/* IMPORTANT ORDER */
app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

/* custom middleware */
app.UseDeveloperExceptionPage();
// app.UseMiddleware<OnlineBookStore.Middleware.ExceptionMiddleware>();

app.MapControllers();

app.Run();