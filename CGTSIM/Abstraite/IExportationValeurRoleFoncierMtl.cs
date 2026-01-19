using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IExportationValeurRoleFoncierMtl
    {
        void WriteListRoleToCsv(List<Role> listDesRoles, string pathDirectory);
    }
}
