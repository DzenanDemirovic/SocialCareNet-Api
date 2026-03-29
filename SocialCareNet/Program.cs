using Persistence;
using Services;
using Presentation;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Persistence.Repositories;
using Service.Abstractions;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);

ConfigureServices(builder.Services);
ConfigureDatabase(builder.Services, builder.Configuration);
ConfigureJwtAuthentication(builder.Services, builder.Configuration);
ConfigureCors(builder.Services);

var app = builder.Build();

ConfigureApp(app, builder.Environment);

app.Run();

void ConfigureServices(IServiceCollection services)
{
    services.AddControllers().AddApplicationPart(typeof(Presentation.AssemblyReference).Assembly);
    services.AddEndpointsApiExplorer();

    services.AddSwaggerGen();

    services.AddScoped<IServiceManager, ServiceManager>();
    services.AddScoped<IRepositoryManager, RepositoryManager>();
    services.AddScoped<ITokenService, TokenService>();

    services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
    services.AddTransient<IMailService, MailService>();

    services.AddIdentity<Account, AccountRole>(opt =>
    {
        opt.Password.RequiredLength = 7;
        opt.Password.RequireDigit = true;
        opt.Password.RequireUppercase = true;
        opt.SignIn.RequireConfirmedEmail = true;
    })
        .AddEntityFrameworkStores<DataContext>()
        .AddDefaultTokenProviders();
}

void ConfigureDatabase(IServiceCollection services, IConfiguration configuration)
{
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 26));
    services.AddDbContextPool<DataContext>(options =>
    {
        options.UseMySql(configuration.GetConnectionString("MySqlConnection"), serverVersion,
            mysqlOptions => { mysqlOptions.EnableRetryOnFailure(1, TimeSpan.FromSeconds(5), null); });
    });
}

void ConfigureJwtAuthentication(IServiceCollection services, IConfiguration configuration)
{
    var jwtSettings = configuration.GetSection("JwtSettings");

    services.AddAuthentication(opt =>
    {
        opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["validIssuer"],
            ValidAudience = jwtSettings["validAudience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["securityKey"]))
        };
    });
}

void ConfigureCors(IServiceCollection services)
{
    services.AddCors(options =>
    {
        options.AddPolicy("SocialCareNet", builder =>
        {
            builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });
}

static void ApplyMigrations(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();

    // Ensure the database is created
    dbContext.Database.EnsureCreated();

    // Apply pending migrations if any
    dbContext.Database.Migrate();
}

void ConfigureApp(WebApplication app, IHostEnvironment environment)
{
    app.UseCors("SocialCareNet");

    if (environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        // ApplyMigrations(app.Services);
    }

    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
}