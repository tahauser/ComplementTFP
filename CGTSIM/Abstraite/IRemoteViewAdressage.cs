using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IRemoteViewAdressage
    {
        //Dictionary<string, TypeUnite> GetTypeUniteDic();
        Dictionary<long, AdrIntExt> RetournerRvDicAdressePostale();
        Dictionary<long, AdrIntExt> RetournerRvDicAdresseCivique();
        List<Analyse> RetournerListeAnalyse();
        DataTable RetournerDataTableFromListeAnalyse();
        DataTable RetournerDataTableFromListeDossierById_Lot(int Id_Lot);
        Dictionary<string, TypeUnite> RetournerTypeUniteDic();
        Int32 RetournerDataTableFromExtraction_Test();
        DataTable RetournerDataTableFromRvAnalyse(string lcDossier);
        Int32 CreationLot_RecouvrementDossier(DataTable dtDossier,DateTime ldAvis);
        Int32 CreationLot_MandatCompte(DataTable dtDossier);
        DataTable RetournerDataTableFromListeMandat();
        DataTable RetournerDataTable(string _procedureStoquee, int _numLot);
        Int32 Extraction_CourrierCertifie(DataTable dtDossier, DateTime DateEnvoi, string NumeroEtape);
        DataTable RetournerDataTable(string _procedureStoquee);
        List<string> RetournerListDossierVersementUnique(DataTable dtDossier, DateTime date_Fact);
        DataTable RetournerListDossierVersementUniqueToDataTable(DataTable dtDossier, DateTime date_Fact);
        Dictionary<string, Generique> RetournerDicCodeVoieGenerique();
        Dictionary<string, CodeLien> RetournerDicCodeLien();
        List<AdressePostaleSegmentee> RetournerListeAdrPostaleParLot(int Id_lot);
        List<Compte> RetournerListeCompteParLot(int Id_lot);


    }
}
