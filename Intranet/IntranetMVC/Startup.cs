using Dominio.General;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IntranetMVC
{
    public class Startup
    {
        //readonly string IntranetSpecificOrigins = "_intranetSpecificOrigins";

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddCors(options =>
            //{
            //    options.AddPolicy(IntranetSpecificOrigins,
            //        builder => builder.AllowAnyOrigin()
            //                          .AllowAnyMethod()
            //                          .AllowAnyHeader());
            //});

            services.AddControllersWithViews();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.UseCors(IntranetSpecificOrigins);

            //app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Intranet}/{action=Inicio}/{id?}");

                #region Sistemas
                endpoints.MapControllerRoute(
                    name: "SolicitudDeDesarrolloDeSoftware",
                    pattern: "Sistemas/Formularios/{controller=SolicitudDeDesarrollo}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "Test",
                    pattern: "Sistemas/{controller=Test}/{action=Index}");
                #endregion

                #region Compras
                endpoints.MapControllerRoute(
                    name: "AprobarOrdenDeCompra",
                    pattern: "Compras/OrdenesDeCompra/{controller=Aprobar}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "CerrarRequisicionDeCompra",
                    pattern: "/Compras/{controller=Requisicion}/{action=ListarRequisicionesEnProceso}/{id?}");
                #endregion

                #region Operaciones
                //endpoints.MapControllerRoute(
                //    name: "IndicadoresDeGestionDePP",
                //    pattern: "Operaciones/Polipropileno/Consultas/{controller=IndicadoresDeGestionDePP}/{action=Index}");
                #endregion
            });
        }
    }
}