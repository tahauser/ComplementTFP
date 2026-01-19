using CGTSIM.Abstraite;
using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class RemoteViewAdressage:IRemoteViewAdressage
    {
        // On crée la connexion
        private SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        /*
         *  DataTable resultat = new DataTable();

            //SqlCommand sql = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc");


            using (SqlCommand cmd = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 1000;
                da.Fill(resultat);
            }
            
            return resultat;

         */

        public List<Compte> RetournerListeCompteParLot(int Id_lot)
        {
            List<Compte> resultat = new List<Compte>();
            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_ListeCompteParLot", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée

            
            sql.Parameters.AddWithValue("@Id_lot", Id_lot);
            sql.Parameters.Add(par);

            // On exécute la procédure stockée
            if (sql.Connection.State == ConnectionState.Closed) sql.Connection.Open();
            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                Compte aie = new Compte();
                aie.No_Dossier = reader["NO_DOSSIER"].ToString().Trim();
                aie.Proprio =  reader["PROPRIO"].ToString().Trim();
                aie.Coproprio = reader["COPROPRIO"].ToString().Trim();
                
                resultat.Add(aie);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;
        }


        public Dictionary<string, Generique> RetournerDicCodeVoieGenerique()
        {

            Dictionary<string, Generique> resultat = new Dictionary<string, Generique>();
            SqlCommand sql = new SqlCommand();

            sql.Connection = Connection.ConnectApplication.CreateConnection(false);
            sql.Connection.Open();

            sql.CommandText = "SELECT Code, Nom,  MamRot, Abreviation FROM Generiques ";

            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                Generique obj = new Generique();
                obj.Code = reader["Code"].ToString();
                obj.Nom = reader["Nom"].ToString();
                obj.MamRot = reader["MamRot"].ToString();
                obj.Abreviation = reader["Abreviation"].ToString();
                resultat.Add(obj.MamRot.Trim(), obj);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;

        }

        public Dictionary<string, CodeLien> RetournerDicCodeLien()
        {

            Dictionary<string, CodeLien> resultat = new Dictionary<string, CodeLien>();
            SqlCommand sql = new SqlCommand();

            sql.Connection = Connection.ConnectApplication.CreateConnection(false);
            sql.Connection.Open();

            sql.CommandText = "SELECT Code, Nom, MamRot FROM CodeLiens ";

            SqlDataReader reader = sql.ExecuteReader();
            while (reader.Read())
            {
                CodeLien obj = new CodeLien();
                obj.Code = reader["Code"].ToString();
                obj.Nom = reader["Nom"].ToString();
                obj.MamRot = reader["MamRot"].ToString();
                resultat.Add(obj.MamRot.Trim(), obj);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;

        }
        public DataTable RetournerListDossierVersementUniqueToDataTable(DataTable dtDossier, DateTime date_Fact)
        {
            DataTable resultat = null;
            // On identifie la procédure stockée
            using (SqlCommand sql = new SqlCommand("ps_SuiviRecouvFactAVersemUnique", con))
            {
                sql.CommandType = CommandType.StoredProcedure;
                sql.CommandTimeout = 1000;

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée

                sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
                sql.Parameters.AddWithValue("@DossierTable", dtDossier);

                sql.Parameters.AddWithValue("@ldDateFact", date_Fact);
                sql.Parameters.Add(par);

                // On exécute la procédure stockée
                using (SqlDataAdapter da = new SqlDataAdapter(sql))
                {
                    resultat = new DataTable();
                    da.Fill(resultat);
                }
            }

            return resultat;
        }

        public List<AdressePostaleSegmentee> RetournerListeAdrPostaleParLot(int Id_lot)
        {
            List<AdressePostaleSegmentee> resultat = new List<AdressePostaleSegmentee>();
            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_AdrPostalSegm", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée

            sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            sql.Parameters.AddWithValue("@Id_lot", Id_lot);
            sql.Parameters.Add(par);

            // On exécute la procédure stockée
            if (sql.Connection.State == ConnectionState.Closed) sql.Connection.Open();
            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                AdressePostaleSegmentee aie = new AdressePostaleSegmentee();
                aie.NO_DOSS = reader["NO_DOSS"].ToString().Trim();
                aie.NO_CIV = (String.IsNullOrEmpty(reader["NO_CIV"].ToString().Trim())) ? (int?)null : Int32.Parse(reader["NO_CIV"].ToString().Trim());
                aie.FRAC = reader["FRAC"].ToString().Trim();
                aie.CODE_TYPE_UNIT = reader["CODE_TYPE_UNIT"].ToString().Trim();
                aie.NO_UNIT = reader["NO_UNIT"].ToString();
                aie.CODE_POST = reader["CODE_POST"].ToString();//.RemoveCharacter(" ").Trim();
                aie.CODE_VOIE = ((String.IsNullOrEmpty(reader["CODE_VOIE"].ToString().Trim()) ? 0 : Int32.Parse(reader["CODE_VOIE"].ToString().Trim())));
                aie.LANG_CORR_IE = reader["LANG_CORR_IE"].ToString().Trim();
                aie.NOM_MUN_IE = reader["NOM_MUN_IE"].ToString().Trim();
                aie.NOM_VOIE_IE = reader["NOM_VOIE_IE"].ToString().Trim();
                aie.CODE_TYPE_VOIE_IE = reader["CODE_TYPE_VOIE_IE"].ToString().Trim();
                aie.CODE_TYPE_LIEN_IE = reader["CODE_TYPE_LIEN_IE"].ToString().Trim();
                aie.PAYS_IE = reader["PAYS_IE"].ToString().Trim();
                aie.LANG_CORR_CV = reader["LANG_CORR_CV"].ToString().Trim();
                aie.NOM_MUN_CV = reader["NOM_MUN_CV"].ToString().Trim();
                aie.NOM_VOIE_CV = reader["NOM_VOIE_CV"].ToString().Trim();
                aie.CODE_TYPE_VOIE_CV = reader["CODE_TYPE_VOIE_CV"].ToString().Trim();
                aie.CODE_TYPE_LIEN_CV = reader["CODE_TYPE_LIEN_CV"].ToString().Trim();
                resultat.Add(aie);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;
        }
        public List<string> RetournerListDossierVersementUnique(DataTable dtDossier, DateTime date_Fact)
        {
            List<string> resultat = new List<string>();
            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_SuiviRecouvFactAVersemUnique", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée

            sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            sql.Parameters.AddWithValue("@DossierTable", dtDossier);
           
            sql.Parameters.AddWithValue("@ldDateFact", date_Fact);
            sql.Parameters.Add(par);

            // On exécute la procédure stockée
            if (sql.Connection.State == ConnectionState.Closed) sql.Connection.Open();
            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                resultat.Add(reader["No_dossier"].ToString());
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;
        }

        public Dictionary<string, TypeUnite> RetournerTypeUniteDic()
        {
            Dictionary<string, TypeUnite> resultat = new Dictionary<string, TypeUnite>();
            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand("ps_TypeUnite", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée

            sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            // On exécute la procédure stockée
            if (sql.Connection.State == ConnectionState.Closed) sql.Connection.Open();
            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                TypeUnite obj = new TypeUnite();
                obj.Code = reader["Code"].ToString();
                obj.CF_Descr_Abreg = reader["CF_Descr_Abreg"].ToString();
                obj.US_Descr_Abreg = (String.IsNullOrWhiteSpace(reader["US_Descr_Abreg"].ToString()) ? "" : reader["US_Descr_Abreg"].ToString());
                resultat.Add(obj.Code.Trim(), obj);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;


        }




        public Dictionary<long, AdrIntExt> RetournerRvDicAdressePostale()
        {
            //var RvAdrIntExtFull = RO.ResultatRvAdrIntExtFull(lienCourant, _objData);
            // On identifie la procédure stockée
            Dictionary<long, AdrIntExt> resultat = new Dictionary<long, AdrIntExt>();
            SqlCommand sql = new SqlCommand("ps_Postale", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée

            sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            // On exécute la procédure stockée
            if (sql.Connection.State == ConnectionState.Closed) sql.Connection.Open();
            SqlDataReader reader = sql.ExecuteReader(); 
            while(reader.Read())
            {
                AdrIntExt aie = new AdrIntExt();
                aie.NO_DOSS = reader["NO_DOSS"].ToString().Trim();
                aie.NO_CIV = (String.IsNullOrEmpty(reader["NO_CIV"].ToString().Trim())) ? (int?)null : Int32.Parse(reader["NO_CIV"].ToString().Trim());
                aie.FRAC = reader["FRAC"].ToString().Trim();
                aie.CODE_TYPE_UNIT = reader["CODE_TYPE_UNIT"].ToString().Trim();
                aie.NO_UNIT = reader["no_unit"].ToString();
                aie.CODE_POST = reader["code_postal"].ToString();//.RemoveCharacter(" ").Trim();
                aie.CODE_VOIE = ((String.IsNullOrEmpty(reader["CODE_VOIE"].ToString().Trim()) ? 0 : Int32.Parse(reader["CODE_VOIE"].ToString().Trim())));
                aie.lang_corr_ie = reader["lang_corr_ie"].ToString().Trim();
                aie.nom_mun_ie = reader["nom_mun_ie"].ToString().Trim();
                aie.nom_voie_ie = reader["nom_voie_ie"].ToString().Trim();
                aie.code_type_voie_ie = reader["code_type_voie_ie"].ToString().Trim();
                aie.code_type_lien_ie = reader["code_type_lien_ie"].ToString().Trim();
                aie.pays_ie = reader["pays_ie"].ToString().Trim();
                aie.lang_corr_cv = reader["lang_corr_cv"].ToString().Trim();
                aie.nom_mun_cv = reader["nom_mun_cv"].ToString().Trim();
                aie.nom_voie_cv = reader["nom_voie_cv"].ToString().Trim();
                aie.code_type_voie_cv = reader["code_type_voie_cv"].ToString().Trim();
                aie.code_type_lien_cv = reader["code_type_lien_cv"].ToString().Trim();

                //aie.NO_INTERV_EXT = Int32.Parse(reader["NO_INTERV_EXT"].ToString().Trim());
                //aie.ORDRE = reader["ORDRE"].ToString().Trim();
                //aie.NOM = reader["NOM"].ToString().Trim();
                //aie.PRENOM = reader["PRENOM"].ToString().Trim();
                ////on parse la clé NO_PROP_SYST_EVAL du futur dictionnaire en int

                //aie.NO_CIV = (String.IsNullOrEmpty(reader["NO_CIV"].ToString().Trim())) ? (int?)null : Int32.Parse(reader["NO_CIV"].ToString().Trim());
                //  aie.NOM_MUN = reader["NOM_MUN"].ToString().Trim();
                //aie.NOM_VOIE_PUBL = reader["NOM_VOIE_PUBL"].ToString().Trim();
                //aie.NOM_TYPE_VOIE = reader["NOM_TYPE_VOIE"].ToString().Trim();
               
                
                //aie.PROVINCE = reader["PROVINCE"].ToString().Trim();
                //aie.pays_ie = reader["PAYS"].ToString().Trim();
 

                //rvAdressePostale.Add(aie);
                resultat.Add(Int64.Parse(aie.NO_DOSS), aie);
            }
            sql.Connection.Close();
            sql.Dispose();
            return resultat;
        }

        public Dictionary<long, AdrIntExt> RetournerRvDicAdresseCivique()
        {
            Dictionary<long, AdrIntExt> resultat = new Dictionary<long, AdrIntExt>();
            
            SqlCommand sql = new SqlCommand("ps_Civique", con);

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.StoredProcedure;
            sql.CommandTimeout = 1000;

            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée

            sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
            sql.Parameters.Add(par);

            // On exécute la procédure stockée
            if (sql.Connection.State == ConnectionState.Closed) sql.Connection.Open();

            //sql.Connection.Open();
            SqlDataReader reader = sql.ExecuteReader(); 
            while (reader.Read())
            {
                AdrIntExt aie = new AdrIntExt();
                aie.NO_DOSS = reader["NO_DOSS"].ToString();
                aie.NO_CIV = (String.IsNullOrEmpty(reader["NO_CIV"].ToString().Trim())) ? (int?)null : Int32.Parse(reader["NO_CIV"].ToString().Trim());
                aie.FRAC = reader["FRAC"].ToString().Trim();
                aie.NO_UNIT = reader["NO_UNIT"].ToString();
                aie.NO_CIV_FIN = (String.IsNullOrEmpty(reader["NO_CIV_FIN"].ToString().Trim())) ? (int?)null : Int32.Parse(reader["NO_CIV_FIN"].ToString().Trim());
                aie.FRAC_FIN = reader["FRAC_FIN"].ToString().Trim();
                aie.NO_UNIT_FIN = reader["NO_UNIT_FIN"].ToString();
                aie.CODE_VOIE = ((String.IsNullOrEmpty(reader["CODE_VOIE"].ToString().Trim()) ? 0 : Int32.Parse(reader["CODE_VOIE"].ToString().Trim())));
                aie.CODE_TYPE_UNIT = reader["CODE_TYPE_UNIT"].ToString().Trim();
                aie.LANG_CORR = reader["LANG_CORR"].ToString().Trim();
                aie.NOM_MUN = reader["NOM_MUN"].ToString().Trim();
                aie.NOM_VOIE_PUBL = reader["NOM_VOIE_PUBL"].ToString().Trim();
                aie.CODE_TYPE_VOIE = reader["CODE_TYPE_VOIE"].ToString().Trim();
                aie.CODE_TYPE_LIEN = reader["CODE_TYPE_LIEN"].ToString().Trim();

                resultat.Add(Int64.Parse(aie.NO_DOSS), aie);
            }
            sql.Connection.Close();
            sql.Dispose();
            return resultat;
            
        }

        public List<Analyse> RetournerListeAnalyse()
        {
            List<Analyse> resultat = new List<Analyse>();

            SqlCommand sql = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc");

            // On configure les paramètres de la commande SQL
            sql.CommandType = CommandType.Text;
            sql.CommandTimeout = 1000;

            try
            {
                sql.Connection.Open();
                SqlDataReader reader = sql.ExecuteReader();
                while (reader.Read())
                {
                    Analyse obj = new Analyse();
                    obj.Id_Lot = Int16.Parse(reader["Id_Lot"].ToString());
                    obj.Avis_Debut = DateTime.Parse(reader["Avis_Debut"].ToString());
                    obj.Avis_Fin = DateTime.Parse(reader["Avis_Fin"].ToString());
                    obj.Note = DateTime.Parse(reader["Note"].ToString());
                    obj.Statut = reader["Statut"].ToString();
                   
                    resultat.Add(obj);
                }
            }

            

            finally
            {
                sql.Connection.Close();
                sql.Dispose();
            }

            
            return resultat;

        }

        public DataTable RetournerDataTableFromListeAnalyse()
        {
            DataTable resultat = new DataTable();

            //SqlCommand sql = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc");


            using (SqlCommand cmd = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 1000;
                da.Fill(resultat);
            }
            
            return resultat;

        }

        public DataTable RetournerDataTableFromListeMandat()
        {
            DataTable resultat = new DataTable();

            //SqlCommand sql = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc");


            using (SqlCommand cmd = new SqlCommand("SELECT Id_Lot, Statut FROM Mandat ORDER BY Id_Lot Desc", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 1000;
                da.Fill(resultat);
            }

            return resultat;

        }

        public DataTable RetournerDataTableFromListeDossierById_Lot(int Id_Lot)
        {
            DataTable resultat = new DataTable();

            //SqlCommand sql = new SqlCommand("SELECT Id_Lot, Avis_Debut, Avis_Fin, Note, Statut FROM Analyse ORDER BY Id_Lot Desc");

            // On défini la commande SQL - SELECT
            string selectString = string.Format("SELECT NO_DOSSIER, Adr_civique, Proprio FROM Dossier WHERE Id_lot = {0} ORDER BY No_dossier", Id_Lot);

            using (SqlCommand cmd = new SqlCommand(selectString, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 1000;
                da.Fill(resultat);
            }

            return resultat;

        }

        public Int32 RetournerDataTableFromExtraction_Test()
        {
            DataTable resultat = new DataTable();
            SqlCommand command;
            Int32 total = 0;
            // On identifie la procédure stockée
            using (command = new SqlCommand("Extraction_Test", con))
            {

                // On configure les paramètres de la commande SQL
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée

                command.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
                command.Parameters.Add(par);

                // On exécute la procédure stockée
                if (command.Connection.State == ConnectionState.Closed) command.Connection.Open();

                total = Convert.ToInt32(command.ExecuteScalar());
                
            }
            return total;


        }

        public Int32 CreationLot_RecouvrementDossier(DataTable dtDossier,DateTime ldAvis)
        {
            SqlCommand command;
            Int32 total = 0;
            // On identifie la procédure stockée
            using (command = new SqlCommand("Extraction_Analyse", con))
            {

                // On configure les paramètres de la commande SQL
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée

                command.Parameters.AddWithValue("@DossierTable", dtDossier);
                command.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
                command.Parameters.AddWithValue("@ldAvis", ldAvis);

                command.Parameters.Add(par);

                // On exécute la procédure stockée
                if (command.Connection.State == ConnectionState.Closed) command.Connection.Open();

                total = Convert.ToInt32(command.ExecuteScalar());

            }
            return total;


        }

        // Certificats du président
        public Int32 CreationLot_MandatCompte(DataTable dtDossier)
        {
            SqlCommand command;
            Int32 total = 0;
            // On identifie la procédure stockée
            using (command = new SqlCommand("Extraction_Certificat_President", con))
            {

                // On configure les paramètres de la commande SQL
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée

                command.Parameters.AddWithValue("@DossierTable", dtDossier);
                command.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
                

                command.Parameters.Add(par);

                // On exécute la procédure stockée
                if (command.Connection.State == ConnectionState.Closed) command.Connection.Open();

                total = Convert.ToInt32(command.ExecuteScalar());

            }
            return total;


        }

        public DataTable RetournerDataTableFromRvAnalyse(string lcDossier)
        {
            //int l = 0;
            DataTable resultat = new DataTable();
            SqlCommand command;
            
            // On identifie la procédure stockée
            using (command = new SqlCommand("ps_Analyse", con))
            {

                // On configure les paramètres de la commande SQL
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée

                command.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
                command.Parameters.AddWithValue("@lcDossier", lcDossier);
                command.Parameters.Add(par);

                // On exécute la procédure stockée
                if (command.Connection.State == ConnectionState.Closed) command.Connection.Open();
                //command.Connection.Open();
                
               
            }
            using (SqlDataAdapter da = new SqlDataAdapter(command))
            {

                da.Fill(resultat);
            }



            return resultat;


        }


        public DataTable RetournerDataTable(string _procedureStoquee, int _numLot)
        {
            int numLot = _numLot;


            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand(_procedureStoquee, con);
            // On identifie le paramètre de retour
            SqlParameter par = new SqlParameter();
            par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
            sql.Parameters.AddWithValue("@Id_lot", numLot);
            sql.CommandTimeout = 1000;
            if (String.Compare(_procedureStoquee, "ps_Liste_CertificatPresident") == 0)
            {
                sql.Parameters.AddWithValue("@NomHuissier", Properties.Settings.Default.NomHuissier.Trim());
                sql.Parameters.AddWithValue("@NomProcureur", Properties.Settings.Default.NomProcureur.Trim());
          
            }
            //sql.Parameters.AddWithValue("@No_Dossier",No_Dossier);
            sql.Parameters.Add(par);

            // On remplit la "DataTable"
            DataTable dt = new DataTable();
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sql);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return dt;

        }

        public Int32 Extraction_CourrierCertifie(DataTable dtDossier, DateTime DateEnvoi, string NumeroEtape)
        {/*  Cette methode permet de remplir la table dbo.courrierCertifie à partir des numéros de dossier valides de la liste dtDossier */
            SqlCommand command;
            Int32 total = 0;
            // On identifie la procédure stockée
            using (command = new SqlCommand("Extraction_CourrierCertifie", con))
            {

                // On configure les paramètres de la commande SQL
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                // On identifie le paramètre de retour
                SqlParameter par = new SqlParameter();
                par.Direction = ParameterDirection.ReturnValue;

                // On configure les paramètres de la procédure stockée

                command.Parameters.AddWithValue("@DossierTable", dtDossier);
                command.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
                command.Parameters.AddWithValue("@DateEnvoi", DateEnvoi);
                command.Parameters.AddWithValue("@NumeroEtape", NumeroEtape);

                command.Parameters.Add(par);

                // On exécute la procédure stockée
                if(command.Connection.State == ConnectionState.Closed) command.Connection.Open();
                total = Convert.ToInt32(command.ExecuteScalar());

            }
            return total;
        }

        public DataTable RetournerDataTable(string _procedureStoquee)
        {
           


            // On identifie la procédure stockée
            SqlCommand sql = new SqlCommand(_procedureStoquee, con);
            // On identifie le paramètre de retour
           // SqlParameter par = new SqlParameter();
            //par.Direction = ParameterDirection.ReturnValue;

            // On configure les paramètres de la procédure stockée
            sql.CommandType = CommandType.StoredProcedure;
           // sql.Parameters.AddWithValue("@Id_lot", numLot);
            //sql.Parameters.AddWithValue("@No_Dossier",No_Dossier);
            //sql.Parameters.Add(par);

            // On remplit la "DataTable"
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql);
            da.Fill(dt);
            return dt;

        }
    }
}
