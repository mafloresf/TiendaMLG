using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using TiendaMLG.Data;
using TiendaMLG.Bussiness;

namespace TiendaMLG
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration) => Configuration = configuration;

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            // JWT
            var jwt = Configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwt["Key"]);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false; 
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt["Issuer"],
                    ValidAudience = jwt["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            var conn = Configuration.GetConnectionString("DefaultConnection");
            services.AddScoped(sp => new ClienteRepository(conn));
            services.AddScoped(sp => new TiendaRepository(conn));
            services.AddScoped(sp => new ArticuloRepository(conn));
            services.AddScoped(sp => new ClienteArticuloRepository(conn));
            services.AddScoped(sp => new UsuarioRepository(conn));

            services.AddScoped<ClienteService>();
            services.AddScoped<TiendaService>();
            services.AddScoped<ArticuloService>();
            services.AddScoped<ClienteArticuloService>();
            services.AddScoped<AuthService>();

            services.AddCors(options => options.AddPolicy("AllowAll", b => b.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment()) app.UseDeveloperExceptionPage();
            app.UseRouting();
            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        }
    }
}
