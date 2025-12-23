using Microsoft.OpenApi.Models;
using Infrastructure;
using Autofac;
using Core.Authorization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Backend.Filters;
//using DinkToPdf;
//using DinkToPdf.Contracts;
//using Infrastructure.Options;
using Core.BaseInterfaces;
//using Infrastructure.Documents;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Infrastructure.Options;
using Core.ServiceInterfaces;
using Infrastructure.Services.SchoolServices;
using Infrastructure.Services.BookServices;
using Infrastructure.Services.PostServices;
using Infrastructure.Services.IContactServices;

namespace Backend;

public class Startup
{
    private readonly IWebHostEnvironment _env;
    private const string AllowLocalOrigin = "_allowLocalOrigin";
    public Startup(IConfiguration configuration, IWebHostEnvironment env)
    {
        Configuration = configuration;
        _env = env;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        //Enable Cors
        services.AddCors(options =>
        {
            options.AddPolicy(AllowLocalOrigin,
            builder =>
            {
                builder.WithOrigins("http://localhost:44346", "https://localhost:44346")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
            });
        });

        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        var connectionString = Configuration.GetConnectionString("PostgreSQLConnectionKidory");

        //services.Configure<MailingServiceConfiguration>(Configuration.GetSection(nameof(MailingServiceConfiguration)));
        //services.Configure<FileStorageConfiguration>(Configuration.GetSection(nameof(FileStorageConfiguration)));
        //services.Configure<SignatureConfiguration>(Configuration.GetSection(nameof(SignatureConfiguration)));
        //services.Configure<ApplicationConfiguration>(Configuration.GetSection(nameof(ApplicationConfiguration)));
        //services.Configure<PushNotificationsConfiguration>(Configuration.GetSection(nameof(PushNotificationsConfiguration)));
        services.Configure<JwtConfiguration>(Configuration.GetSection("Jwt"));

        services.AddDbContext(connectionString);
        //services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));
        //services.AddScoped<IDocxGenerator, DocxGenerator>();

        services.AddScoped<ISchoolService, SchoolService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IContactService, ContactService>();
        var securityScheme = new OpenApiSecurityScheme
        {
            BearerFormat = "JWT",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = JwtBearerDefaults.AuthenticationScheme,
            Reference = new()
            {
                Id = JwtBearerDefaults.AuthenticationScheme,
                Type = ReferenceType.SecurityScheme
            }
        };

        services.AddSwaggerGen(c =>
        {
            c.SupportNonNullableReferenceTypes();
            c.SchemaFilter<RequireNonNullablePropertiesSchemaFilter>();
            c.SwaggerDoc("v1", new() { Title = "Backend", Version = "v1" });
            // To Enable authorization using Swagger (JWT)
            c.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
            c.AddSecurityRequirement(new()
                {
                    {
                        securityScheme,
                        Array.Empty<string>()
                    }
                });
        });

        services.ConfigureAuthentication(Configuration);

        //services.AddHostedService<NotificationService>();
        //services.AddHostedService<NewsletterEmailSenderService>();
    }

    public void ConfigureContainer(ContainerBuilder builder)
    {
        builder.RegisterModule(new DefaultInfrastructureModule(_env.IsDevelopment()));
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Backend v1"));
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseCors(AllowLocalOrigin);

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}