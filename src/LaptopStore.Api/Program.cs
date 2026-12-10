using System.Reflection;
using System.Text;
using LaptopStore.Api.Data;
using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Middlewares;
using LaptopStore.Api.Repositories.Implementations;
using LaptopStore.Api.Repositories.Interfaces;
using LaptopStore.Api.Services.Implementations;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký Entity Framework Core với SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Đăng ký Dependency Injection cho tầng Repositories, Services và Helpers
builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// 3. Đăng ký Controllers và tùy biến phản hồi lỗi Validation về đúng khung { success, message, data }
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .SelectMany(kvp => kvp.Value!.Errors.Select(e =>
                    string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? $"Giá trị tại trường '{kvp.Key}' không hợp lệ."
                        : e.ErrorMessage))
                .ToList();

            var response = ApiResponse<object>.Fail("Dữ liệu đầu vào không hợp lệ.", new { errors });
            return new BadRequestObjectResult(response);
        };
    });

// 4. Cấu hình xác thực JWT Bearer và chuẩn hóa JSON cho lỗi 401 / 403
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["Key"] ?? throw new InvalidOperationException("Thiếu cấu hình Jwt:Key");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero // Hết hạn là từ chối ngay, không trễ 5 phút mặc định
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();
            var message = context.AuthenticateFailure is SecurityTokenExpiredException
                ? "Phiên đăng nhập (Token) đã hết hạn. Vui lòng đăng nhập lại."
                : "Bạn chưa đăng nhập hoặc Token không hợp lệ.";
            await ExceptionHandlingMiddleware.WriteJsonResponseAsync(
                context.HttpContext, StatusCodes.Status401Unauthorized, message);
        },
        OnForbidden = async context =>
        {
            await ExceptionHandlingMiddleware.WriteJsonResponseAsync(
                context.HttpContext,
                StatusCodes.Status403Forbidden,
                "Bạn không có quyền truy cập chức năng này (Yêu cầu quyền ADMIN).");
        }
    };
});

builder.Services.AddAuthorization();

// 5. Cấu hình CORS cho phép Frontend MVC gọi API qua JavaScript fetch()
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
        else
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
    });
});

// 6. Cấu hình Swagger / OpenAPI tích hợp ô nhập JWT Bearer Token
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LaptopStore Web API (.NET 8)",
        Version = "v1",
        Description = "Hệ thống RESTful API Website Bán Laptop phục vụ giao diện Web và kiểm thử chất lượng phần mềm bằng Postman."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập chuỗi JWT Token vào ô bên dưới (không cần gõ chữ Bearer ở đầu)."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// 7. Kích hoạt Middleware xử lý ngoại lệ tập trung ở đầu pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Luôn bật Swagger để thuận tiện xem và thử nghiệm API
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "LaptopStore API v1");
    c.DocumentTitle = "LaptopStore API - Swagger UI";
});

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Endpoint kiểm tra trạng thái hoạt động nhanh (Health Check)
app.MapGet("/api/health", () => Results.Ok(
    ApiResponse<object>.Ok(
        new { service = "LaptopStore.Api", status = "Healthy", timestamp = DateTime.UtcNow },
        "Hệ thống API đang hoạt động bình thường.")));

// 8. Tự động áp dụng EF Core Migrations và Seed dữ liệu mẫu khi khởi động
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = services.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();
        await DbSeeder.SeedAsync(dbContext);
        logger.LogInformation("Đã khởi tạo CSDL và Seed dữ liệu mẫu thành công.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Không thể kết nối hoặc khởi tạo SQL Server khi khởi động. Vui lòng kiểm tra ConnectionStrings:DefaultConnection.");
    }
}

app.Run();
