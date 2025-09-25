
using BLayer.Infrastructure;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Model.ApiModels;
using System.Text;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using DLayer.MailModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using DLayer.DBContext;
using DLayer.Mapping;
using Microsoft.AspNetCore.SignalR;
using HELPER;

using Helper;
using DLayer.Helper;


namespace KSEEngineeringJobs
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            #region Configure Logging
            // services.AddElmah<SqlErrorLog>(options =>
            //{
            //  options.ConnectionString = Configuration.GetConnectionString("ConnectionString");

            //    options.ApplicationName = Configuration["Ksejos"];
            //});
            #endregion
            //services.ConfigureLoggerService();         
            services.AddCors(options =>
             {
                 options.AddPolicy("MyPolicy", builder => builder

                 .SetIsOriginAllowed(origin => true)
                 .AllowAnyMethod()
                 .AllowAnyHeader()
                 .AllowCredentials()
                 );
             });
            services.AddSignalR(e =>
            {
                e.MaximumReceiveMessageSize = 102400000;
            });

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddTransient<IMailService, MailService>();
            services.AddTransient<ISMS, SMS>();
      
            services.AddTransient<ISmsSenderService, SMSSenderService>();
           


            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingConfigration());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);


            services.AddSingleton<IUriService>(o =>
            {
                var accessor = o.GetRequiredService<IHttpContextAccessor>();
                var request = accessor.HttpContext.Request;
                var uri = string.Concat(request.Scheme, "://", request.Host.ToUriComponent());
                return new UriService(uri);
            });
            services.AddDbContext<AppDBContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("ConnectionString"));



            });

           

            services.AddTransient<IUnitOfWork, UnitOfWork>();
            //services.AddTransient<IUnitOfWork2, UnitOfWork2>();
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            #region Configure Session
            services.AddDistributedMemoryCache();
            services.AddMvc();
            //    .AddNewtonsoftJson(options =>
            //{
            //    options.SerializerSettings.ReferenceLoopHanDLayer.ing = ReferenceLoopHanDLayer.ing.Ignore;
            //});

            services.AddControllersWithViews().AddNewtonsoftJson(options =>
   options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
);

            services.AddMvc().AddSessionStateTempDataProvider();
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddSession(
                options =>
                {
                    options.Cookie.IsEssential = true;
                    options.Cookie.HttpOnly = true;
                    //options.IDLayer.eTimeout = TimeSpan.FromHours(10);
                }
            );
            #endregion
            #region API Token Config

            //services.Configure<TokenManagement>(Configuration.GetSection("tokenManagement"));
            //var token = Configuration.GetSection("tokenManagement").Get<TokenManagement>();
            //services.AddAuthentication(jwtBearerDefaults =>
            //{
            //    jwtBearerDefaults.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //    jwtBearerDefaults.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //}).AddJwtBearer(options =>
            //{
            //    options.RequireHttpsMetadata = false;
            //    options.SaveToken = true;
            //    options.TokenValidationParameters = new TokenValidationParameters
            //    {
            //        ValidateIssuerSigningKey = true,
            //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(token.Secret)),
            //        ValidateIssuer = false,
            //        ValidateAudience = false,
            //        ValidateLifetime = true,
            //        ClockSkew = TimeSpan.Zero,
            //        ValidIssuer = token.Issuer,
            //         ValidAudience = token.Audience,

            //    };

            //});



            #endregion
         

            services.Configure<MailSettings>(Configuration.GetSection("MailSettings"));

            services.AddControllers();

            services.AddSwaggerGen(config =>
            {
                config.SwaggerDoc("v1", new OpenApiInfo() { Title = "WebAPI", Version = "v1" });
                config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer"
                });
                config.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment() || env.IsProduction())
            {
                app.UseDeveloperExceptionPage();
                //app.UseExceptionHanDLayer.er("/api/Log/HanDLayer.eErorr");
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api v1"));
            }

            app.UseDeveloperExceptionPage();
            // app.UseElmah();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api v1"));
            //app.UseHttpsRedirection();
            //app.UseMyMidDLayer.eware();
            app.UseAuthentication();



            app.UseRouting();
            app.UseCors("MyPolicy");
            app.UseStaticFiles();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
              
                endpoints.MapControllerRoute(name: "default",
                   pattern: "{controller=Home}/{action=Index}/{id?}");

            });
        }
    }
}
