using System.Collections.Generic;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOInsumos
    {
        public List<DTOBobinaDeEmpaqueCarton> BobinasDeEmpaque { get; set; } = new List<DTOBobinaDeEmpaqueCarton>();
        public List<DTOBobinaDeEmpaqueCarton> Cartones { get; set; } = new List<DTOBobinaDeEmpaqueCarton>();
    }
}