using System.Text;
using System.Text.Json.Serialization;
using BibliotecaAPI;
using BibliotecaAPI.Datos;
using BibliotecaAPI.EjemplosConfiguraciones;
using BibliotecaAPI.Entidades;
using BibliotecaAPI.Servicios;
using BibliotecaAPI.Servicios.V1;
using BibliotecaAPI.Swagger;
using BibliotecaAPI.Utilidades;
using BibliotecaAPI.Utilidades.V1;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
var builder = WebApplication.CreateBuilder(args);

var diccionarioConfiguraciones = new Dictionary<string, string> {
    {"quien_soy","un diccionario en memoria" }
};
builder.Configuration.AddInMemoryCollection(diccionarioConfiguraciones!);
//area de servicios
//vamos a dejar el outputcache 
builder.Services.AddOutputCache(opciones =>
{
    opciones.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(60);
});

builder.Services.AddScoped<MiFiltroDeAccion>();

//builder.Services.AddStackExchangeRedisOutputCache(opciones =>
//{
//    opciones.Configuration = builder.Configuration.GetConnectionString("redis");
//});


builder.Services.AddDataProtection();

//habiltamos cors 
var origenesPermitidos = builder.Configuration.GetSection("origenesPermitidos").Get<string[]>()!;


builder.Services.AddCors(opciones=>
{
    opciones.AddDefaultPolicy(opcionesCORS =>
    {
        opcionesCORS
        //.AllowAnyOrigin()
        .WithOrigins(origenesPermitidos)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .WithExposedHeaders("cantidad-total-registros");  
    });
});


builder.Services.AddTransient<IAlacenadorArchivos, AlacenadorArchivosLocal>();
builder.Services.AddHttpContextAccessor();  
// 1. Registrar DbContext con UseSqlServer
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registrar IdentityCore y decirle que use ese DbContext
builder.Services.AddIdentityCore<Usuario>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddTransient<IServiciosUsuario,ServiciosUsuario>();    

builder.Services.AddScoped<UserManager<Usuario>>();
builder.Services.AddScoped<SignInManager<Usuario>>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication().AddJwtBearer(opciones =>
{
    opciones.MapInboundClaims = false;
    opciones.TokenValidationParameters = new TokenValidationParameters 
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["llavejwt"]!)),
        ClockSkew = TimeSpan.Zero
    };
});


builder.Services.AddOptions<PersonaOpciones>()
    .Bind(builder.Configuration.GetSection(PersonaOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<TarifaOpciones>()
    .Bind(builder.Configuration.GetSection(TarifaOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<PagosProcesamiento>(); 

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddTransient<ServicioTransient>(); 
builder.Services.AddScoped<ServicioScoped>();
builder.Services.AddSingleton<ServicioSingleton>();

builder.Services.AddSingleton<IRepositorioValores, RepositorioValores>();
builder.Services.AddControllers().AddJsonOptions(opciones =>
    opciones.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
// automaticamente , adddbcontext lo registra automaticamente como scoped. 
builder.Services.AddDbContext<ApplicationDbContext>(opciones =>
    opciones.UseSqlServer("name=DefaultConnection"));

builder.Services.AddControllers(opciones =>
    {
        opciones.Filters.Add<FiltroTiempoEjecucion>();
        opciones.Conventions.Add(new ConvencionAgrupaPorVersion());
    }   
).AddNewtonsoftJson();
//politica de autorizacion para los admin de nuestra api 

builder.Services.AddAuthorization(opciones =>
{
    opciones.AddPolicy("esadmin", politica => politica.RequireClaim("esAdmin"));

});
//filtro para lass validaciones 
builder.Services.AddScoped<FiltroValidacionLibro>();

//añadimos servicio para no repetir codigo 
builder.Services.AddScoped<BibliotecaAPI.Servicios.V1.IServiciosAutores,
    BibliotecaAPI.Servicios.V1.ServiciosAutores>();

//para el hateoas de generador enlaces 
builder.Services.AddScoped<IGeneradorEnlaces, GeneradorEnlaces>();

builder.Services.AddScoped<HATEOASAutorAttribute>();
builder.Services.AddScoped<HATEOASAutoresAttribute>();



//para añadir servicio de hashing de contraseñas 

builder.Services.AddTransient<IServicioHash,ServicioHash>();

builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = "v1",
        Title = "Biblioteca Api",
        Description = "Este es un api para trabajar con datos de autores y libros"

    });
    opciones.SwaggerDoc("v2", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = "v2",
        Title = "Biblioteca Api",
        Description = "Este es un api para trabajar con datos de autores y libros"

    });



    opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {

        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });

    opciones.OperationFilter<FiltroAutorizacion>();
    //opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
    //{
    //    {
    //        new OpenApiSecurityScheme
    //        {
    //            Reference = new OpenApiReference
    //            {
    //                Type = ReferenceType.SecurityScheme,
    //                Id = "Bearer"
    //            }
    //        },
    //        new string[] {}
    //    } });
    });


    var app = builder.Build();


// area de middelware 

app.UseExceptionHandler(exceptionHandlerApp => exceptionHandlerApp.Run(async context =>
{
    var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
    var excepcion = exceptionHandlerFeature?.Error!;
    var error = new Error() 
    { 
        MensajeDeError = excepcion.Message,
        StrackTrace = excepcion.StackTrace,
        Fecha = DateTime.UtcNow
    };
    var dbContext = context.RequestServices.GetRequiredService<ApplicationDbContext>();
    dbContext.Add(error);
    await dbContext.SaveChangesAsync();
    await Results.InternalServerError(new
    {
        tipo = "error",
        mensaje = "Ha ocurrido un error inesperado",
        estatus = 500
    }).ExecuteAsync(context);
}));

    app.UseSwagger();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca API V1");
        opciones.SwaggerEndpoint("/swagger/v2/swagger.json", "Biblioteca API V2");

    });


    //middleware que va a logear cada peticion y respuesta.
    app.Use(async (contexto, next) =>
    {
        var logger = contexto.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogInformation($"Peticion:{contexto.Request.Method}{contexto.Request.Path}");
        //el invoke hace que se ejecute el mapcontroller, luego de que retorna se vuelve a escribir el estado de la response
        await next.Invoke();
        logger.LogInformation($"Respuesta:{contexto.Response.StatusCode}");
    });


    app.Use(async (contexto, next) =>
    {
        if (contexto.Request.Path == "/bloqueado")
        {
            contexto.Response.StatusCode = 403;
            await contexto.Response.WriteAsync("Acceso denegado");
        }
        else
        {
            await next.Invoke();
        }
    });

    app.UseStaticFiles();

    //para el cors 
    app.UseCors();

    app.UseOutputCache();


    //esto por defecto los navegadores bloequean esta info adicional de las cabeceras.
    //por eso cuando definimos en el services.addcors seteamos que sea visible esta cabecera,
    app.Use(async (contexto, next) =>
    {
        contexto.Response.Headers.Append("cantidad-total-registros", "valor");
        await next();
    });


    //middleware que permite que los controladores vean request 
    app.MapControllers();


     app.Run();
