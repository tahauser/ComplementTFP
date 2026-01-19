using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class SommaireRole
    {
        /* Intervenants */
        public string Ville { get; set; }
        public string Exe_financ_SR0102A { get; set; }
        public string Date_role_SR0103A { get; set; }
        public string Evaluateur_SR0109B_SR0109A { get; set; }
        public string Adresse_SR0109C { get; set; }
        public string Mandataire_SR0110A { get; set; }
        /* Faits saillants */
        public string Val_imp_terrain_200001 { get; set; }
        public string Val_imp_bat_200004 { get; set; }
        public string Val_imp_imm_200007 { get; set; }
        public string Val_non_imp_terrain_200002 { get; set; }
        public string Val_non_imp_bat_200005 { get; set; }
        public string Val_non_imp_imm_200008 { get; set; }
        public string Val_tot_terrain_200003 { get; set; }
        public string Val_tot_bat_200006 { get; set; }
        public string Val_tot_imm_200009 { get; set; }
        public string Nb_tot_ue_200010 { get; set; }
        public string Nb_tot_uv_200012 { get; set; }
        public string Nb_tot_log_200011 { get; set; }
        public string Nb_tot_autre_200013 { get; set; }
        public string Nb_eae_402001 { get; set; }
        public string Mt_imp_eae_402002 { get; set; }
        public string Mt_non_imp_eae_402003 { get; set; }
        public string Sup_eae_402004 { get; set; }
        public string Nb_partie_ent_inclus_eae_403001 { get; set; }
        public string Mt_imp_partie_ent_inclus_eae_403002 { get; set; }
        public string Mt_non_imp_partie_ent_inclus_eae_403003 { get; set; } = "0";
        public string Sup_partie_ent_inclus_eae_403004 { get; set; }

        public string Nb_partie_partiel_inclus_eae_404001 { get; set; }
        public string Mt_imp_partie_partiel_inclus_eae_404002 { get; set; }
        public string Mt_non_imp_partie_partiel_inclus_eae_404003 { get; set; } = "0";
        public string Sup_partie_partiel_inclus_eae_404004 { get; set; }

        public string Nb_partie_exclues_eae_405001 { get; set; }
        public string Mt_imp_partie_exclues_eae_405002 { get; set; }
        public string Mt_non_imp_partie_exclues_eae_405003 { get; set; } = "0";
        public string Sup_partie_exclues_eae_405004 { get; set; }

        public string Tot_non_imp 
        { get { return String.Format("{0:N0}",
                                                                Decimal.Parse(Mt_non_imp_partie_ent_inclus_eae_403003.Trim())+
                                                                Decimal.Parse(Mt_non_imp_partie_partiel_inclus_eae_404003.Trim()) +
                                                                Decimal.Parse(Mt_non_imp_partie_exclues_eae_405003.Trim())) ; 
                 }
                                                
        } 

        
        public string Nb_patie_voc_non_agric_406001 { get; set; }
        public string Mt_imp_patie_voc_non_agric_406002 { get; set; }
        public string Mt_non_imp_patie_voc_non_agric_406003 { get; set; }
        public string Sup_patie_voc_non_agric_406004 { get; set; }
        
        public string Nb_presbyt_407001 { get; set; }
        public string Mt_imp_presbyt_407002 { get; set; }
        public string Mt_non_imp_presbyt_407003 { get; set; }
        public string Sup_presbyt_407004 { get; set; }

        public string Nb_autres_regimes_409001 { get; set; }
        public string Mt_imp_autres_regimes_409002 { get; set; }
        public string Mt_non_imp_autres_regimes_409003 { get; set; }
        public string Sup_autres_regimes_409004 { get; set; }
        
    }
}
