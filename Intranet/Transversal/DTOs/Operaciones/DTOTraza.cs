using System.Collections.Generic;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOTraza
    {
        public string Fecha { get; set; }
        public string Maquina { get; set; }
        public string Turno { get; set; }
        public string Producto { get; set; }
        public int TotalDeCajas { get; set; }
        public List<string> Operadores { get; set; } = new List<string>();
        public List<string> Empacadores { get; set; } = new List<string>();
        public List<DTOBobinaUtilizada> BobinasUtilizadas { get; set; } = new List<DTOBobinaUtilizada>();
        public DTOInsumos Insumos { get; set; } = new DTOInsumos();
        public List<DTOMateriaPrima> MateriaPrima { get; set; } = new List<DTOMateriaPrima>();
    }
}
