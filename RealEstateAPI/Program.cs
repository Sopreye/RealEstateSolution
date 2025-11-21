using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RealEstate.Application.Interfaces;
using RealEstate.Application.Interfaces.PropertyRepoType;
using RealEstate.Application.Interfaces.PropertyServiceType;
using RealEstate.Application.Mapping;
using RealEstate.Application.Services;
using RealEstate.Application.Services.PropertyType;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Data;
using RealEstate.Infrastructure.Repositories;
using RealEstate.Infrastructure.Repositories.Property;
using RealEstate.Infrastructure.Services;
using Swashbuckle.AspNetCore.Filters;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "RealEstate API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Standard Authorization header using the Bearer scheme. Example: \"bearer {token}\"",
        Scheme = "Bearer",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });

    //c.OperationFilter<SecurityRequirementsOperationFilter>();
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] {}
        }
    });
});

builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();



builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<RealEstateDbContext>()
.AddDefaultTokenProviders();

// Authentication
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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),

        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",
        NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
    };
});

// Authorization
builder.Services.AddAuthorization();
// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(opt => opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();

// Database connection
builder.Services.AddDbContext<RealEstateDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));

builder.Services.Configure<OpenAISettings>(
    builder.Configuration.GetSection("OpenAISettings"));

builder.Services.AddSingleton<OpenAI.OpenAIClient>(sp =>
{
    var settings = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<OpenAISettings>>().Value;
    return new OpenAI.OpenAIClient(settings.ApiKey);
});

//var smtpSection = builder.Configuration.GetSection("SmtpSettings").Get<SmtpSettings>();

//Console.WriteLine("SMTP Loaded:");
//Console.WriteLine($"Host: {smtpSection?.Host}");
//Console.WriteLine($"Port: {smtpSection?.Port}");
//Console.WriteLine($"Username: {smtpSection?.Username}");
//Console.WriteLine($"SenderEmail: {smtpSection?.SenderEmail}");

// Repositories (DI)
builder.Services.AddScoped<ISpecialUsePropertyRepository, SpecialUsePropertyRepository>();
builder.Services.AddScoped<ILandIndustrialPropertyRepository, LandIndustrialPropertyRepository>();
builder.Services.AddScoped<ICommercialPropertyRepository, CommercialPropertyRepository>();
builder.Services.AddScoped<IResidentialPropertyRepository, ResidentialPropertyRepository>();
builder.Services.AddScoped<IPropertyMediaRepository, PropertyMediaRepository>();
builder.Services.AddScoped<IPropertyDocumentRepository, PropertyDocumentRepository>();

// Services (DI)
builder.Services.AddScoped<IResidentialPropertyService, ResidentialPropertyService>();
builder.Services.AddScoped<ICommercialPropertyService, CommercialPropertyService>();
builder.Services.AddScoped<ILandIndustrialPropertyService, LandIndustrialPropertyService>();
builder.Services.AddScoped<ISpecialUsePropertyService, SpecialUsePropertyService>();
builder.Services.AddScoped<IPropertyMediaService, PropertyMediaService>();
builder.Services.AddScoped<IPropertyDocumentService, PropertyDocumentService>();

builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.AddScoped<IChatService, ChatService>();


builder.Services.AddAutoMapper(cfg => { }, typeof(PropertyProfile).Assembly);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:8080", "http://localhost:8081")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

var app = builder.Build();

app.UseStaticFiles();


app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads")),
    RequestPath = "/uploads"
});

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
