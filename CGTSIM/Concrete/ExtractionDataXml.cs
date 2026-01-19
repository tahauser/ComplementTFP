using CGTSIM.Abstraite;
using CGTSIM.Entite;
using CGTSIM.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CGTSIM.Concrete
{
    public class ExtractionDataXml: IExtractionDataXml
    {
        public List<SommaireRole> RemplirDataXml(XDocument doc, string villeTrouve)
        {
            List<SommaireRole> listSommaireRole = new List<SommaireRole>();
            
            var codeGeogXE = doc.Descendants().Where(x => x.Name == "SR0101A").First();//.TryGetElementValue("SR0101A");
            string codeGeog = (codeGeogXE != null ? codeGeogXE.Value.Trim() : "");

            string ville = String.IsNullOrEmpty(villeTrouve) ? codeGeog : villeTrouve;

            XElement exerFinancXE = doc.Descendants().Where(x => x.Name == "SR0102A").First();
            string exerFinanc = (exerFinancXE != null ? exerFinancXE.Value.Trim() : "");

            XElement dateRoleXE = doc.Descendants().Where(x => x.Name == "SR0103A").First();
            string dateRole = (dateRoleXE != null ? dateRoleXE.Value.Trim() : "");

            XElement nomXE = doc.Descendants().Where(x => x.Name == "SR0109A").First();
            string nom = (nomXE != null ? nomXE.Value.Trim() : "");

            XElement prenomXE = doc.Descendants().Where(x => x.Name == "SR0109B").First();
            string prenom = (prenomXE != null ? prenomXE.Value.Trim() : "");

            string evaluateur = (new StringBuilder(prenom).Append(" ").Append(nom)).ToString().Trim();

            XElement adresseXE = doc.Descendants().Where(x => x.Name == "SR0109C").First();
            string adresse = (adresseXE != null ? adresseXE.Value.Trim() : "");

            XElement mandataireXE = doc.Descendants().Where(x => x.Name == "SR0110A").First();
            string mandataire = (mandataireXE != null ? mandataireXE.Value.Trim() : "");

            var blocValeur = doc.Descendants().Where(x => x.Name == "SR0201x").ToList();

            SommaireRole sr = new SommaireRole()
            {
                Ville = ville,
                Exe_financ_SR0102A = exerFinanc,
                Date_role_SR0103A = dateRole,
                Evaluateur_SR0109B_SR0109A = evaluateur,
                Adresse_SR0109C = adresse,
                Mandataire_SR0110A = mandataire
            };
            foreach (var objVal in blocValeur)
            {
                string cleObj = objVal.TryGetElementValue("SR0201Ax");


                switch (cleObj)
                {
                    case "200014":
                        sr.Val_imp_terrain_200001 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200015":
                        sr.Val_imp_bat_200004 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200016":
                        sr.Val_imp_imm_200007 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200017":
                        sr.Val_non_imp_terrain_200002 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200018":
                        sr.Val_non_imp_bat_200005 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200019":
                        sr.Val_non_imp_imm_200008 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200011":
                        sr.Val_tot_terrain_200003 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200012":
                        sr.Val_tot_bat_200006 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200013":
                        sr.Val_tot_imm_200009 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200026":
                        sr.Nb_tot_ue_200010 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200002":
                        sr.Nb_tot_log_200011 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200003":
                        sr.Nb_tot_uv_200012 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    case "200004":
                        sr.Nb_tot_autre_200013 = (!String.IsNullOrEmpty(objVal.TryGetElementValue("SR0201Bx")) ? String.Format("{0:N0}", Decimal.Parse(objVal.TryGetElementValue("SR0201Bx"))) : "");
                        break;
                    default:
                        break;
                }
            }


            //Régimes fiscaux particuliers
            var blocRegimesFiscPartic = doc.Descendants().Where(x => x.Name == "SR0401x").ToList();
            foreach (var objRfp in blocRegimesFiscPartic)
            {
                string cleObj = objRfp.TryGetElementValue("SR0401Ax");
                switch (cleObj)
                {
                    case "402001": 
                    case "400044":
                        sr.Nb_eae_402001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "402002":
                    case "400045":
                        sr.Mt_imp_eae_402002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "402003":
                        sr.Mt_non_imp_eae_402003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "402004":
                    case "400046":
                        sr.Sup_eae_402004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "403001":
                    case "400047":
                        sr.Nb_partie_ent_inclus_eae_403001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "403002":
                    case "400048":
                        sr.Mt_imp_partie_ent_inclus_eae_403002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "403003":
                    case "400049":
                        sr.Mt_non_imp_partie_ent_inclus_eae_403003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "0");
                        break;
                    case "403004":
                    case "400050":
                        sr.Sup_partie_ent_inclus_eae_403004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "404001":
                    case "400051":
                        sr.Nb_partie_partiel_inclus_eae_404001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "404002":
                    case "400052":
                        sr.Mt_imp_partie_partiel_inclus_eae_404002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "404003":
                    case "400053":
                        sr.Mt_non_imp_partie_partiel_inclus_eae_404003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "0");
                        break;
                    case "404004":
                    case "400054":
                        sr.Sup_partie_partiel_inclus_eae_404004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "405001":
                        sr.Nb_partie_exclues_eae_405001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "405002":
                    case "400056":
                        sr.Mt_imp_partie_exclues_eae_405002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "405003":
                        sr.Mt_non_imp_partie_exclues_eae_405003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "0");
                        break;
                    case "405004":
                        sr.Sup_partie_exclues_eae_405004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "406001":
                    case "400057":
                        sr.Nb_patie_voc_non_agric_406001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "406002":
                    case "400058":
                        sr.Mt_imp_patie_voc_non_agric_406002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "406003":
                        sr.Mt_non_imp_patie_voc_non_agric_406003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "406004":
                        sr.Sup_patie_voc_non_agric_406004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "407001":
                        sr.Nb_presbyt_407001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "407002":
                        sr.Mt_imp_presbyt_407002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "407003":
                        sr.Mt_non_imp_presbyt_407003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "407004":
                        sr.Sup_presbyt_407004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "409001":
                        sr.Nb_autres_regimes_409001 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "409002":
                        sr.Mt_imp_autres_regimes_409002 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "409003":
                        sr.Mt_non_imp_autres_regimes_409003 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    case "409004":
                        sr.Sup_autres_regimes_409004 = (!String.IsNullOrEmpty(objRfp.TryGetElementValue("SR0401Bx")) ? String.Format("{0:N0}", Decimal.Parse(objRfp.TryGetElementValue("SR0401Bx"))) : "");
                        break;
                    default:
                        break;
                }
                //var tot = sr.Tot_non_imp;
            }
            listSommaireRole.Add(sr);
            return listSommaireRole;
        }

        public IEnumerable<XElement> RetournerListeRole(XDocument doc)
        {
            IEnumerable<XElement> ListeRole = doc.Descendants().Where(x => x.Name == "RLUEx").ToList();
            return ListeRole;
        }

        public IEnumerable<XElement> ExtraireBlocParNomPourUnRole(XElement role, XName nomElement)
        {
            IEnumerable<XElement> partieXml = role.Descendants().Where(x => x.Name == nomElement);
            return partieXml;
        }
    }
}
