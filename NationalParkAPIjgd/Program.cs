using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NationalParkAPIjgd;
using NationalParkAPIjgd.Data;
using NationalParkAPIjgd.DTOMapping;
using NationalParkAPIjgd.Repository;
using NationalParkAPIjgd.Repository.IRepository;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using YourProjectName.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string cs = builder.Configuration.GetConnectionString("conStr");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(cs));

builder.Services.AddControllers();
// Register Swagger
builder.Services.AddEndpointsApiExplorer(); // this line add
builder.Services.AddSwaggerGen();           // this line add


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi



// Enable Swagger (usually only in development)
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<INationalParkRepository, NationalParkRepository>();
builder.Services.AddScoped<ITrailRepository, TrailRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
builder.Services.AddScoped<IUserRepository,UserRepository >();

//JWT Authentication
var appSettingsSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);

var appSetting = appSettingsSection.Get<AppSettings>();
var key = Encoding.ASCII.GetBytes(appSetting.Secret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
builder.Services.AddTransient
    <IConfigureOptions<SwaggerGenOptions>,
    ConfigureSwaggerOptions>();

var app = builder.Build();

// Enable Swagger 

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI();
   // app.MapOpenApi();// comment this
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


