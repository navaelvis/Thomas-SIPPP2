using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Ventas
{
    public partial class DTOCajasPorCategoria
    {
        public List<Categoria> Categorias { get; set; }
        public List<Estado> Estados { get; set; }
    }

    public class Categoria
    {
        public string Canal { get; set; }
        public int Cajas { get; set; }
        public decimal PorcentajeDeCajas { get; set; }
        public int Clientes { get; set; }
        public int Activacion { get; set; }
        public decimal PorcentajeDeActivacion { get; set; }
    }

    public class Estado
    {
        public string Canal { get; set; }
        public int Cajas { get; set; }
        public decimal PorcentajeDeCajas { get; set; }
    }
}
