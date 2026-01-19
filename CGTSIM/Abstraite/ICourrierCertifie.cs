
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface ICourrierCertifie
    {
        DataTable CreerDataTableApartirFichierTxt(HashSet<string> _numerosDossiers);
        List<string> TransformerDataTableEnListeGenerique(DataTable dtListeCourrierCertifie);
        void CopierListDossierSurDisque(List<string> listdossier, string pathDirectory, string fileName);
    }
}
