using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.IdentityModel.Tokens;

using System.Text;

using VisualSoftechApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// CORS

builder.Services.AddCors(options =>

{

    options.AddPolicy("AllowAll", policy =>

        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()

    );

});

// Custom Services

builder.Services.AddSingleton<DbHelper>();

builder.Services.AddSingleton<JwtService>();

// JWT Auth

var jwtSection = builder.Configuration.GetSection("Jwt");

var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

.AddJwtBearer(options =>

{

    options.RequireHttpsMetadata = false;

    options.TokenValidationParameters = new TokenValidationParameters

    {

        ValidateIssuer = true,

        ValidateAudience = true,

        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSection["Issuer"],

        ValidAudience = jwtSection["Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(key)

    };

});

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())

{

    app.UseSwagger();

    app.UseSwaggerUI();

}

app.UseStaticFiles(); // for uploads

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();