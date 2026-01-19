using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IAffichageRapport
    {
        void AfficherRapportAdresse(int numLot);
        void AfficherRapportAnalyseAvecRegroupement(int numLot);
        void AfficherRapportAnalyseAvecRegroupementEtNotes(int numLot);

        void AfficherRapportCertificatsGroupesWithSubReport(int numLot);
        void AfficherRapportCertificatEndos(int numLot);
        void AfficherRapportListeTaxes(int numLot);
        void AfficherRapportListeFraisJudiciaires(int numLot);
        void AfficherRapportSommaireRole(List<SommaireRole> _listSomRole);
        void AfficherRapportListeHuissiers(int numLot);
        
    }
}
