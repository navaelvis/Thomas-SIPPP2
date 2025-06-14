using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modelo.Sistemas;
using Dominio.Compras;

namespace MVCDemo.Models
{
    public class MVCDemoContext : DbContext
    {
        public MVCDemoContext (DbContextOptions<MVCDemoContext> options)
            : base(options)
        {
        }

        public DbSet<Modelo.Sistemas.sisSolicitudViewModel> sisSolicitudViewModel { get; set; }

        public DbSet<Dominio.Compras.comOrdenCompra> comOrdenCompra { get; set; }
    }
}
