using ControlePesssoal.Api.Model;
using ControlePesssoal.Api.Repositorio;
using ControlePesssoal.Api.Repositorio.Interface;
using ControlePesssoal.Api.Service;
using ControlePesssoal.Api.Service.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

//// CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("DefaultCors", policy =>
//    {
//        policy
//            .WithOrigins(
//                "http://localhost:4200",
//				"http://127.0.0.1:54015",			
//				"http://127.0.0.1:4200",
//				"http://192.168.15.140:8080",
//				"http://127.0.0.1:54015",
//				"http://127.0.0.1:63022",
//				"https://main.d3m4yxkvb42dif.amplifyapp.com")
//            .AllowAnyHeader()
//            .AllowAnyMethod()
//            .AllowCredentials();
//    });
//});

builder.Services.AddCors(options =>
{
	options.AddPolicy("DefaultCors", policy =>
	{
		policy
			.AllowAnyOrigin()      // Any origin
			.AllowAnyHeader()      // Any header
			.AllowAnyMethod();     // Any HTTP method
	});
});

// Configure Swagger with JWT Bearer
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ControlePessoal API", Version = "v1" });
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter 'Bearer {token}'",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

var jwt = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() 
          ?? throw new InvalidOperationException("JwtSettings missing");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<IPessoaContatoService, PessoaContatoService>();
builder.Services.AddScoped<IPessoaEnderecoService, PessoaEnderecoService>();
builder.Services.AddScoped<IPessoaCobrancaParcelamentoService, PessoaCobrancaParcelamentoService>();
builder.Services.AddScoped<IPessoaUploadService, PessoaUploadService>();
builder.Services.AddScoped<IPessoaCobrancaDetalheService, PessoaCobrancaDetalheService>();
builder.Services.AddScoped<IPessoaCobrancaService, PessoaCobrancaService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IJwtService, JwtService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
					   ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddTransient<IDbConnection>(sp => new SqlConnection(connectionString));

builder.Services.AddScoped<IRepositorioDapper<Pessoa>>(sp =>
	new RepositorioDapper<Pessoa>(() => sp.GetRequiredService<IDbConnection>(), "Pessoa", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaContato>>(sp =>
	new RepositorioDapper<PessoaContato>(() => sp.GetRequiredService<IDbConnection>(), "PessoaContato", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaEndereco>>(sp =>
	new RepositorioDapper<PessoaEndereco>(() => sp.GetRequiredService<IDbConnection>(), "PessoaEndereco", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaCobrancaParcelamento>>(sp =>
	new RepositorioDapper<PessoaCobrancaParcelamento>(() => sp.GetRequiredService<IDbConnection>(), "PessoaCobrancaParcelamento", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaUpload>>(sp =>
	new RepositorioDapper<PessoaUpload>(() => sp.GetRequiredService<IDbConnection>(), "PessoaUpload", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaCobrancaDetalhe>>(sp =>
	new RepositorioDapper<PessoaCobrancaDetalhe>(() => sp.GetRequiredService<IDbConnection>(), "PessoaCobrancaDetalhe", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaCobranca>>(sp =>
	new RepositorioDapper<PessoaCobranca>(() => sp.GetRequiredService<IDbConnection>(), "PessoaCobranca", "Codigo", true));
builder.Services.AddScoped<IRepositorioDapper<PessoaCobrancaHistorico>>(sp => 
    new RepositorioDapper<PessoaCobrancaHistorico>(() => sp.GetRequiredService<IDbConnection>(), "PessoaCobrancaHistorico", "Codigo", true));
// NOTE: if Usuario's key is 'Id', use "Id" here to avoid identity insert errors
builder.Services.AddScoped<IRepositorioDapper<Usuario>>(sp =>
	new RepositorioDapper<Usuario>(() => sp.GetRequiredService<IDbConnection>(), "Usuario", "Id", true));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// CORS must run before auth/authorization
app.UseCors("DefaultCors");

// Order matters: authenticate before authorize
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
