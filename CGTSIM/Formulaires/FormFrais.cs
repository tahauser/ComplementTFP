using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM
{
    public partial class FormFrais : FormDialog
    {
        // On crée la connexion
        SqlConnection con = Connection.ConnectApplication.CreateConnection(false);

        public FormFrais()
        {
            InitializeComponent();

            // On ajoute la référence du "tracking" sur les contrôles personnalisés
            AddTracking(this);
        }

        private void FormParametre_Load(object sender, EventArgs e)
        {
            // On récupère les coûts
            SqlCommand sql = new SqlCommand("SELECT Certificat, Physique, Morale FROM Frais", con);

            try
            {
                sql.Connection.Open();

                SqlDataReader reader = sql.ExecuteReader();

                // On vérifie si la requête a retourné quelque chose
                if (reader.Read())
                {
                    ntbFrais.Value = (decimal)reader[0];        // Frais de certificat
                    ntbPhysique.Value = (decimal)reader[1];     // Personne physique
                    ntbMorale.Value = (decimal)reader[2];       // Personne morale
                }

                reader.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(string.Format("{0}\r\nLa lecture des données est annulée.", ex.Message), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            
            finally
            {
                sql.Connection.Close();
                sql.Dispose();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // On enregistre les coûts
            SqlCommand sql = new SqlCommand(string.Format("UPDATE Frais SET Certificat = {0}, Physique = {1}, Morale = {2}", ntbFrais.Text.Replace(",", "."), ntbPhysique.Text.Replace(",", "."), ntbMorale.Text.Replace(",", ".")), con);

            try
            {
                sql.Connection.Open();
                sql.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                MessageBox.Show(string.Format("{0}\r\nLa mise à jour est annulée.", ex.Message), Application.ProductName + " - Erreur", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                sql.Connection.Close();
                sql.Dispose();

                this.Close();
            }

        }

    }
}
