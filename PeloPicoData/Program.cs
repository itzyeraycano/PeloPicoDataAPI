using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Logic.Services;
using PeloPicoData.Persistence.Interfaces;
using PeloPicoData.Persistence.Repositories;
using PeloPicoData.Persistencia.Context;
using PeloPicoData.Persistencia.Interfaces;
using PeloPicoData.Persistencia.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8080");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173", "https://pelopicodata.netlify.app")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "PeloPicoDataAPI",
            ValidAudience = builder.Configuration["JwtSettings:Audience"] ?? "PeloPicoDataFrontend",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? "TuSuperClaveSecretaSuperLargaYSegura123!"))
        };
    });

builder.Services.AddRazorPages();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IFarmRepository, FarmRepository>();
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IClinicAppointmentRepository, ClinicAppointmentRepository>();
builder.Services.AddScoped<IPetVaccineRepository, PetVaccineRepository>();
builder.Services.AddScoped<IClinicTreatmentRepository, ClinicTreatmentRepository>();
builder.Services.AddScoped<IFarmVisitRepository, FarmVisitRepository>();
builder.Services.AddScoped<ISanitationCampaignRepository, SanitationCampaignRepository>();
builder.Services.AddScoped<IFarmTreatmentRepository, FarmTreatmentRepository>();

builder.Services.AddScoped<IFarmService, FarmService>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IClinicAppointmentService, ClinicAppointmentService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFarmVisitService, FarmVisitService>();
builder.Services.AddScoped<ISanitationCampaignService, SanitationCampaignService>();
builder.Services.AddScoped<IFarmTreatmentService, FarmTreatmentService>();

var app = builder.Build();

app.UseCors("AllowFrontend");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.Run();