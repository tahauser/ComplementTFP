using System;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.DirectoryServices.Protocols;
using System.Net;
using System.Reflection;
using System.Windows.Forms;
using CipherEncrypting;

namespace Connection
{
    static class Authentification
    {
        // Validation de l'authentification LDAP
        internal static bool IsLDAP(string usr, string pwd)
        {
            // Aucun serveur LDAP défini
            if (string.IsNullOrEmpty(CGTSIM.Properties.Settings.Default.ServeurLDAP))
            {
                MessageBox.Show("Le serveur LDAP n'est pas défini.", Application.ProductName + " - Authentification", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return true;
            }

            bool returnedValue;

            // On inialise les variables de la connexion LDAP
            LdapConnection connection = null;
            NetworkCredential credential = null;

            try
            {
                // On tente une connexion LDAP avec le serveur
                connection = new LdapConnection(CGTSIM.Properties.Settings.Default.ServeurLDAP);
                credential = new NetworkCredential(usr, pwd);

                connection.Credential = credential;
                connection.Bind();

                returnedValue = true;
            }
            catch (LdapException lexc)
            {
                string errMsg;

                // Si ça ne fonctionne pas on identifie la raison
                if (lexc.ServerErrorMessage == null)
                    errMsg = "Le serveur LDAP n'est pas disponible.";
                else if (lexc.ServerErrorMessage.Contains("data 525") || lexc.ServerErrorMessage.Contains("data 52e"))
                    errMsg = "Votre code d'utilisateur ou votre mot de passe est invalide.";
                else if (lexc.ServerErrorMessage.Contains("data 532"))
                    errMsg = "Votre mot de passe a expiré.";
                else if (lexc.ServerErrorMessage.Contains("data 533"))
                    errMsg = "Votre compte est désactivé.";
                else if (lexc.ServerErrorMessage.Contains("data 701"))
                    errMsg = "Votre compte a expiré.";
                else if (lexc.ServerErrorMessage.Contains("data 773"))
                    errMsg = "Vous devez changer votre mot de passe.";
                else if (lexc.ServerErrorMessage.Contains("data 775"))
                    errMsg = "Votre compte est verrouillé.";
                else
                    errMsg = "Vous n'êtes pas autoriser à vous connecter à cette application.";

                MessageBox.Show(errMsg + "\r\nVeuillez contacter le soutien informatique.", Application.ProductName + " - Authentification", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                returnedValue = false;
            }
            finally
            {
                connection.Dispose();
            }

            return returnedValue;
        }
    }

    static class ConnectApplication
    {
        // On valide la connexion à partir de l'usager Windows courant
        internal static short IsValidUser()
        {
            SqlCommand sql = new SqlCommand();

            try
            {
                // On tente une connexion au serveur
                sql.Connection = Connection.ConnectApplication.CreateConnection(false);
                sql.Connection.Open();
            }
            catch
            {
                MessageBox.Show("La connexion est invalide ou le serveur n'est pas disponible.\r\nVeuillez contacter le soutien informatique.", Application.ProductName + " - Démarrage", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return 0;
            }

            // On extrait les droits d'accès de l'usager
            sql.CommandText = "SELECT Profil FROM Usager WHERE Code = @Usager";
            sql.Parameters.AddWithValue("@Usager", Environment.UserName);

            object profil = sql.ExecuteScalar();

            sql.Connection.Close();
            sql.Dispose();

            // On vérifie seulement si l'usager a accès à l'application
            // Les droits spécifiques sont gérés dans le formulaire "FormMain"
            if (profil == null || (byte)profil == 0)
            {
                MessageBox.Show("Vous n'avez pas accès à cette application ou votre compte est inactif.\r\nVeuillez contacter le soutien informatique.", Application.ProductName + " - Accès", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return 0;
            }
            else
                return Convert.ToInt16(profil);
        }

        // On trouve le code d'usager courant ou son alias
        internal static string GetCurrentUser()
        {
            SqlCommand sql = new SqlCommand();

            sql.Connection = Connection.ConnectApplication.CreateConnection(false);
            sql.Connection.Open();

            sql.CommandText = "SELECT Alias FROM Usager WHERE Code = @Usager";
            sql.Parameters.AddWithValue("@Usager", Environment.UserName);

            object alias = sql.ExecuteScalar();

            sql.Connection.Close();
            sql.Dispose();

            if (alias != null && !String.IsNullOrEmpty(alias.ToString()))
                return alias.ToString().ToUpper().TrimEnd();
            else
                return Environment.UserName.ToUpper().TrimEnd();
        }

        // On trouve le profil de l'usager courant
        internal static int GetCurrentUserProfile()
        {
            SqlCommand sql = new SqlCommand();

            sql.Connection = Connection.ConnectApplication.CreateConnection(false);
            sql.Connection.Open();

            sql.CommandText = "SELECT Profil FROM Usager WHERE Code = @Usager";
            sql.Parameters.AddWithValue("@Usager", Environment.UserName);

            object profil = sql.ExecuteScalar();

            sql.Connection.Close();
            sql.Dispose();

            return (byte)profil;
        }
        
        // On crée la connexion SQL selon la source de données choisie
        internal static SqlConnection CreateConnection(bool mars)
        {
            // On décrypte le code d'usager et le mot de passe
            string user = StringCipher.Decrypt("6FrhcXlsvt6KipduELVEsQ==", Assembly.GetExecutingAssembly().EntryPoint.DeclaringType.Namespace);
            string pass = StringCipher.Decrypt("is/Byme8cMW7BjDE+CuJmw==", Assembly.GetExecutingAssembly().EntryPoint.DeclaringType.Namespace);

            // Si la source de données courante n'est pas définie on utilise la source de données par défaut
            if (CGTSIM.Properties.Settings.Default.CurrentDataSource == string.Empty)
                Connection.ConnectDataSource.GetDefaultDataSource();

            string connection = CGTSIM.Properties.Settings.Default.ConnectionString;

            if (mars)
                connection = connection.Insert(connection.IndexOf(";User") + 1, "MultipleActiveResultSets=True;");
            
            return new SqlConnection(string.Format(connection, CGTSIM.Properties.Settings.Default.CurrentDataSource, user, pass));
        }

        // On crée le lien avec TFP selon la connexion choisie
        internal static SqlConnection CreateTfpLink(bool mars)
        {
            // On décrypte le code d'usager et le mot de passe
            string user = StringCipher.Decrypt("WzZfYWk3MbhsuowMpAIxgw==", Assembly.GetExecutingAssembly().EntryPoint.DeclaringType.Namespace);
            string pass = StringCipher.Decrypt("F+N1dxMlCnn8YFubie5+zg==", Assembly.GetExecutingAssembly().EntryPoint.DeclaringType.Namespace);

            string[] currentLink = CGTSIM.Properties.Settings.Default.LienCourant.Replace("[", "").Replace("]", "").Split('.');
            string linkString = "Data Source={0};Initial Catalog={1};Persist Security Info=True;User ID={2};Password={3}";

            if (mars)
                linkString = linkString.Insert(linkString.IndexOf(";User") + 1, "MultipleActiveResultSets=True;");

            return new SqlConnection(string.Format(linkString, currentLink[0], currentLink[1], user, pass));
        }
    }

    static class ConnectDataSource
    {
        // On identifie la source de données par défaut
        internal static void GetDefaultDataSource()
        {
            CGTSIM.Properties.Settings.Default.CurrentDataSource = CGTSIM.Properties.Settings.Default.DataSource[0];
        }

        // On ouvre la source de données
        internal static short OpenDataSource(object sender, EventArgs e)
        {
            // On récupère les sources de données saisies dans les paramètres
            StringCollection sc = CGTSIM.Properties.Settings.Default.DataSource;

            string[] dataSource = new string[sc.Count];
            sc.CopyTo(dataSource, 0);

            // On affiche un formulaire pour choisir la source de données
            CGTSIM.FormPrompt FormDialog = new CGTSIM.FormPrompt(CGTSIM.Properties.Resources.ApplicationName, "Source de données", dataSource);

            string oldDataSource = CGTSIM.Properties.Settings.Default.CurrentDataSource;

            // On vérifie si la source de données choisie est différente de la source de données courante
            if (FormDialog.ShowDialog() == DialogResult.OK && oldDataSource != FormDialog.resultString)
            {
                // On change la valeur de la connexion courante
                CGTSIM.Properties.Settings.Default.CurrentDataSource = FormDialog.resultString;

                // On vérifie si l'usager a accès à la nouvelle source de données
                short access = Connection.ConnectApplication.IsValidUser();

                // Si l'usager a accès à la source de données, on confirme la nouvelle source de données
                // Sinon, on ramène l'ancienne source de données
                if (access != 0)
                    MessageBox.Show("Nouvelle source de données :\r\n" + CGTSIM.Properties.Settings.Default.CurrentDataSource, Application.ProductName + " - Ouvrir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    CGTSIM.Properties.Settings.Default.CurrentDataSource = oldDataSource;

                return access;
            }
            else
                return 0;
        }

        internal static void GetDefaultLink()
        {
            // On récupère les liens saisies dans les paramètres
            StringCollection sc = CGTSIM.Properties.Settings.Default.LienTFP;

            string[] lienTFP = new string[sc.Count];
            sc.CopyTo(lienTFP, 0);

            CGTSIM.Properties.Settings.Default.LienCourant = sc[0];
        }

        internal static void OpenLinkSource(object sender, EventArgs e)
        {
            // On récupère les liens TFP saisies dans les paramètres
            StringCollection sc = CGTSIM.Properties.Settings.Default.LienTFP;

            string[] lienTFP = new string[sc.Count];

            for (int x = 0; x < sc.Count; x++)
                lienTFP[x] = sc[x].Split('.')[1].Replace("[", "").Replace("]", "");

            // On affiche un formulaire pour choisir le lien TFP
            CGTSIM.FormPrompt FormDialog = new CGTSIM.FormPrompt(CGTSIM.Properties.Resources.ApplicationName, "Connexion TFP", lienTFP);

            string oldLinkSource = CGTSIM.Properties.Settings.Default.LienCourant;

            // On vérifie si le lien choisi est différent du lien courant
            if (FormDialog.ShowDialog() == DialogResult.OK && !oldLinkSource.Contains(FormDialog.resultString))
            {
                // On change la valeur de la connexion courante
                for (int x = 0; x < sc.Count; x++)
                    if (sc[x].Contains(FormDialog.resultString))
                        CGTSIM.Properties.Settings.Default.LienCourant = sc[x];

                // On confirme la nouvelle connexion
                MessageBox.Show("Nouvelle connexion TFP :\r\n" + FormDialog.resultString, Application.ProductName + " - Ouvrir", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
