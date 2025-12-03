using BeEspectro.Data;
using Microsoft.EntityFrameworkCore;
using System.IO;
using BeEspectro.Services;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.FileProviders;
using QuestPDF.Infrastructure;
using static System.Net.Mime.MediaTypeNames;
using System.Text; 
using System.Text.Json; // ler o JSON 
using System.Linq;
using BeEspectro.Models;

// ================== BUILDER ==========
var builder = WebApplication.CreateBuilder(args);

// ----------------- SQLITE -----------------
var dbPath = Path.Combine(AppContext.BaseDirectory, "Database", "espectro.db");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// ----------------- SMTP -----------------
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEmailService, EmailService>();

// ----------------- TWILIO / PROVEDORES SOS -----------------
builder.Services.Configure<BeEspectro.Services.TwilioSettings>(
    builder.Configuration.GetSection("Twilio")
);

// Decida provedores por configuração (Providers:Sms / Providers:WhatsApp / Providers:Voice)
// Valores aceitos: "Twilio" ou "None" (padrão: None)
var smsProvider = builder.Configuration["Providers:Sms"] ?? "None";
var waProvider = builder.Configuration["Providers:WhatsApp"] ?? "None";
var vcProvider = builder.Configuration["Providers:Voice"] ?? "None";

// SMS
if (smsProvider.Equals("Twilio", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddSingleton<ISmsService, TwilioSmsService>();
else
    builder.Services.AddSingleton<ISmsService, NoopSmsService>();

// WhatsApp
if (waProvider.Equals("Twilio", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddSingleton<IWhatsAppService, TwilioWhatsAppService>();
else
    builder.Services.AddSingleton<IWhatsAppService, NoopWhatsAppService>();

// Voice (ligação com TTS)
if (vcProvider.Equals("Twilio", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddSingleton<IVoiceService, TwilioVoiceService>();
else
    builder.Services.AddSingleton<IVoiceService, NoopVoiceService>();


// ----------------- CACHE -----------------
builder.Services.AddMemoryCache();

// ----------------- CORS -----------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ----------------- AUTENTICAÇÃO JWT -----------------
var jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.Zero, 
            //  adiciona suporte aos claims que vêm no token
            NameClaimType = "nameid",
            RoleClaimType = "TypeOfUser"
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Qualquer usuário logado 
    options.AddPolicy("UserOnly", policy => policy.RequireAuthenticatedUser());

    // Somente administradores (TypeOfUser = 1) 
    options.AddPolicy("AdminOnly", policy => policy.RequireClaim("TypeOfUser", "1"));
});

// ----------------- CONTROLLERS E SWAGGER -----------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BeEspectro API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Insira o token JWT assim: Bearer {seu_token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

// ----------------- QUESTPDF LICENSE -----------------
QuestPDF.Settings.License = LicenseType.Community; // 👈 Adicionado aqui


var app = builder.Build();

// ----------------- MIGRATIONS -----------------
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// ----------------- SEED M-CHAT-R/F ----------------- 
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Garante wwwroot/data 
    if (string.IsNullOrWhiteSpace(app.Environment.WebRootPath))
        app.Environment.WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");

    Directory.CreateDirectory(app.Environment.WebRootPath);
    var dataDir = Path.Combine(app.Environment.WebRootPath, "data");
    Directory.CreateDirectory(dataDir);

    var jsonPath = Path.Combine(dataDir, "mchat-rf_pt-BR.json");

    try
    {
        if (File.Exists(jsonPath))
        {
            var json = File.ReadAllText(jsonPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            JsonElement questionsElement;
            if (root.ValueKind == JsonValueKind.Array)
            {
                questionsElement = root;
            }
            else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("questions", out var qEl) && qEl.ValueKind == JsonValueKind.Array)
            {
                questionsElement = qEl;
                if (root.TryGetProperty("copyright", out var cEl) && cEl.ValueKind == JsonValueKind.String)
                {
                    var cp = cEl.GetString();
                    if (!string.IsNullOrWhiteSpace(cp))
                        Console.WriteLine($"🄫 M-CHAT-R/F: {cp}");
                }
            }
            else
            {
                Console.WriteLine("⚠ Formato do mchat - rf_pt - BR.json inválido.Esperado array ou objeto com 'questions'.");
                questionsElement = default;
            }

            if (questionsElement.ValueKind == JsonValueKind.Array)
            {
                var existingCount = db.PreDiagnosisQuestions.Where(q => q.FormKey == "mchat-rf" && q.Locale == "pt-BR").Count();

                if (existingCount == 0)
                {
                    var items = JsonSerializer.Deserialize<List<BeEspectro.Models.PreDiagnosisQuestion>>(questionsElement.GetRawText());
                    if (items != null && items.Count > 0)
                    {
                        db.PreDiagnosisQuestions.AddRange(items);
                        db.SaveChanges();
                        Console.WriteLine($"✅ Seed M - CHAT - R / F inserido com {items.Count} perguntas.");
                    }
                    else
                    {
                        Console.WriteLine("⚠ Nenhuma pergunta válida encontrada no arquivo de seed.");
                    }
                }
                else
                {
                    Console.WriteLine($" ℹ Seed M - CHAT - R / F ignorado — {existingCount} perguntas já existentes.");
                }
            }
        }
        else
        {
            Console.WriteLine(" ⚠ Arquivo mchat - rf_pt - BR.json não encontrado em wwwroot / data.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erro ao carregar seed N - CHAT - R / F: {ex.Message}");
    }
}

// ----------------- MIDDLEWARE -----------------
if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseCors("AllowAll");
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();

    // ----------------- STATIC FILES -----------------
    if
    (string.IsNullOrWhiteSpace(builder.Environment.WebRootPath))
    {
        builder.Environment.WebRootPath =
    Path.Combine(AppContext.BaseDirectory, "wwwroot");
    }
    Directory.CreateDirectory(builder.Environment.WebRootPath
     );
    var uploadsPath =
    Path.Combine(builder.Environment.WebRootPath,
    "uploads");
    Directory.CreateDirectory(uploadsPath);

    app.UseStaticFiles(); // expõe wwwroot 

    // ----------------- MAP CONTROLLERS -----------------
    app.MapControllers();

    app.Run();
