using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Cuentia.API;
using Cuentia.API.Middlewares;
using Cuentia.Application.Interfaces;
using Cuentia.Application.MappingProfiles;
using Cuentia.Application.Services;
using Cuentia.Domain.Constants;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.User;
using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          SERVICES
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
var builder = WebApplication.CreateBuilder(args);

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          OPENAPI
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
builder.Services.AddSwaggerGen(options =>
{
    //permite indicar el token JWT desde el boton "Authorize" de Swagger
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});
/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          CONTROLLERS
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
builder.Services.AddControllers(options => options.ModelMetadataDetailsProviders.Add(new TextsValidationMetadataProvider()))
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
    {
        var problem = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>()
            .CreateValidationProblemDetails(context.HttpContext, context.ModelState, StatusCodes.Status400BadRequest, Texts.InvalidData);
        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    });

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          LOCALIZATION
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
//el idioma llega en Accept-Language. Solo cambia los textos: los números y las fechas viajan en JSON
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(CultureInfo.CurrentCulture, CultureInfo.GetCultureInfo("es"));
    options.AddSupportedUICultures("es", "en", "ca");
});

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          DB
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
var cn = builder.Configuration.GetConnectionString("SQL_SERVER_DB");
//sin cadena de conexión la aplicación no puede funcionar, se detiene el arranque con un mensaje claro
if (string.IsNullOrWhiteSpace(cn))
    throw new InvalidOperationException("Connection string 'SQL_SERVER_DB' is not configured.");

builder.Services.AddDbContext<CuentiaDbContext>(options =>
{
    options.UseSqlServer(cn);
});


/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          AUTO MAPPER
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<CategoryProfile>();
    cfg.AddProfile<CurrencyProfile>();
    cfg.AddProfile<PaymentMethodProfile>();
    cfg.AddProfile<AccountProfile>();
    cfg.AddProfile<ExpenseProfile>();
    cfg.AddProfile<TransferProfile>();
    cfg.AddProfile<PlannedExpenseProfile>();
    cfg.AddProfile<ExpensesGroupProfile>();
    cfg.AddProfile<SettlementProfile>();
    cfg.AddProfile<UserProfile>();
    cfg.AddProfile<LanguageProfile>();
});

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          DI
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
//auth services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UserManager<User>>();
builder.Services.AddScoped<SignInManager<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

//app services
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
builder.Services.AddScoped<IMovementValidator, MovementValidator>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IExpensesGroupService, ExpensesGroupService>();
builder.Services.AddScoped<IPlannedExpenseService, PlannedExpenseService>();
builder.Services.AddScoped<ISettlementService, SettlementService>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodService>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<IUserService, UserService>();

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          AUTH CONFIG
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
var jwtSecret = builder.Configuration["JWT_SECRET"];
//HMAC-SHA256 necesita una clave de al menos 256 bits
if (string.IsNullOrWhiteSpace(jwtSecret) || Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    throw new InvalidOperationException("'JWT_SECRET' is not configured or is shorter than 32 bytes.");

builder.Services.AddIdentityCore<User>(options => options.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<CuentiaDbContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager();

builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = "role"
    };

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var jwt = context.SecurityToken as JwtSecurityToken;
            var sub = jwt?.Payload["sub"]?.ToString();
            if (string.IsNullOrWhiteSpace(sub) || !int.TryParse(sub, out var userID))
                return;

            using var scope = context.HttpContext.RequestServices.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var user = await userManager.FindByIdAsync(userID.ToString());

            if (user == null)
            {
                context.Fail("The user has been deleted.");
                return;
            }

            var roles = await userManager.GetRolesAsync(user);
            var claims = context.Principal!.Claims.Where(c => c.Type != "role")
                .Concat(roles.Select(r => new Claim("role", r)));
            var identity = new ClaimsIdentity(claims, "Bearer");
            context.Principal = new ClaimsPrincipal(identity);
        }
    };
});

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          CORS
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(cfg => cfg.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 */

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          APP
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
var app = builder.Build();

//ADMIN_EMAIL recibe el rol de administrador. Si no está registrado y hay ADMIN_PASSWORD, se crea antes
var adminEmail = app.Configuration["ADMIN_EMAIL"];
if (!string.IsNullOrWhiteSpace(adminEmail))
{
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var admin = await userManager.FindByEmailAsync(adminEmail);

    //si ya existe, su contraseña no se toca: pudo cambiarla
    var adminPassword = app.Configuration["ADMIN_PASSWORD"];
    if (admin is null && !string.IsNullOrWhiteSpace(adminPassword))
    {
        try
        {
            await scope.ServiceProvider.GetRequiredService<IUserService>()
                .Create(new UserCreateDto { UserName = "admin", Email = adminEmail, Password = adminPassword });
            admin = await userManager.FindByEmailAsync(adminEmail);
        }
        catch (BadRequestException ex)
        {
            //contraseña débil o nombre ocupado: se avisa, pero la aplicación arranca igual
            app.Logger.LogError("The admin user could not be created: {Message}", ex.Message);
        }
    }

    if (admin is null)
        app.Logger.LogWarning("ADMIN_EMAIL is not registered. Set a valid ADMIN_PASSWORD to create it on startup.");
    else if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        await userManager.AddToRoleAsync(admin, AppRoles.Admin);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/**
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * *
 |                                          MIDDLEWARES
 | * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
 */
//antes que los errores: su mensaje también va en el idioma de la petición
app.UseRequestLocalization();
app.UseMiddleware<CatchExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
