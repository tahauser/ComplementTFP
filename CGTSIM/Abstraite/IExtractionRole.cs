using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IExtractionRole
    {
        Dictionary<string, Generique> RetournerDicCodeVoieGenerique();
        Dictionary<string, CodeLien> RetournerDicCodeLien();
        Dictionary<string, DepotRole> TraiterFichierRole(string lcRoleFile);
        System.Data.DataTable ConstruireDataTable(Dictionary<string, DepotRole> depotRoleDic, ref System.Data.DataTable dataTable);
    }
}
