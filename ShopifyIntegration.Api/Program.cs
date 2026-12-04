using Marten;
using System.Text;
using Weasel.Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ShopifyIntegration.Core.Services;
using ShopifyIntegration.Core;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;
using ShopifyIntegration.Core.Data;
using Microsoft.EntityFrameworkCore;
using ShopifyIntegration.Core.Managers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddHttpClient();

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // To preserve the default behaviour, capture the original delegate to call later.
    var builtInFactory = options.InvalidModelStateResponseFactory;
    options.InvalidModelStateResponseFactory = context =>
    {
        // Invoke the default behaviour, which produces a ValidationProblemDetails
        // response.
        // To produce a custom response, return a different implementation of 
        // IActionResult instead.
        return builtInFactory(context);
    };
}).AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString); ;

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.Configure<ApplicationSettings>(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

var section = builder.Configuration.GetSection("ConnectionString");
var connectionString = $"host={section["Host"]};port={section["Port"]};database={section["Database"]};username={section["Username"]};password={section["Password"]};";

builder.Services.AddMarten(options =>
{
    // Establish the connection string to your Marten database
   
    options.Connection(connectionString);
    options.AutoCreateSchemaObjects = AutoCreate.CreateOrUpdate;
});

builder.Services.AddDbContext<ShopifyIntegrationContext>(
    optionsBuilder => optionsBuilder.UseNpgsql(connectionString)
);

// Add Scoped Services
builder.Services.AddScoped(typeof(ILoggerService), typeof(LoggerService));
builder.Services.AddScoped(typeof(IEventService), typeof(EventService));
builder.Services.AddScoped(typeof(IAccountRepository), typeof(AccountRepository));
builder.Services.AddScoped(typeof(IAccountService), typeof(AccountService));
builder.Services.AddScoped(typeof(IShopifyProvider), typeof(ShopifyProvider));
builder.Services.AddScoped(typeof(IAccountManager), typeof(AccountManager)); 

// Adding Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
// Adding Jwt Bearer
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = true;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidAudience = builder.Configuration.GetSection("JWT")["ValidAudience"],
        ValidIssuer = builder.Configuration.GetSection("JWT")["ValidIssuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("JWT")["Key"]))
    };
});
// Cors
builder.Services.AddCors(policyBuilder =>
    policyBuilder.AddDefaultPolicy(policy =>
        policy.WithOrigins(builder.Configuration.GetValue<string>("AllowedHosts")).AllowAnyHeader().AllowAnyHeader().AllowAnyMethod())
);

var app = builder.Build();

app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();


