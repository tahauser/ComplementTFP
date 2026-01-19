using CGTSIM.Abstraite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM.Concrete
{
    public class DataGridViewAffichage : IDataGridViewAffichage
    {
        public void ChangerDisplayIndexDgv(int i, int value, DataGridView _dgv)
        {
            if (_dgv.InvokeRequired)
            {
                _dgv.Invoke(new Action(() =>
                {
                    _dgv.Columns[i].DisplayIndex = value;

                }));
            }
            else _dgv.Columns[i].DisplayIndex = value;

        }

        public void ChangerHeaderTextDgv(int i, string value, DataGridView _dgv)
        {
            if (_dgv.InvokeRequired)
            {
                _dgv.Invoke(new Action(() =>
                {
                    _dgv.Columns[i].HeaderText = value;

                }));
            }
            else _dgv.Columns[i].HeaderText = value;

        }

        public void ChangerWithColumnDgv(int i, int value, DataGridView _dgv)
        {
            if (_dgv.InvokeRequired)
            {
                _dgv.Invoke(new Action(() =>
                {
                    _dgv.Columns[i].Width = value;

                }));
            }
            else _dgv.Columns[i].Width = value;

        }

        public void ChangerLectureColumnDgv(int i, bool value, DataGridView _dgv)
        {
            if (_dgv.InvokeRequired)
            {
                _dgv.Invoke(new Action(() =>
                {
                    _dgv.Columns[i].ReadOnly = value;

                }));
            }
            else _dgv.Columns[i].ReadOnly = value;

        }

        public void AffecterVisibiliteDgv(int i, bool value, DataGridView _dgv)
        {
            if (_dgv.InvokeRequired)
            {
                _dgv.Invoke(new Action(() =>
                {
                    _dgv.Columns[i].Visible = value;

                }));
            }
            else _dgv.Columns[i].Visible = value;
        }


        public void SetDgv(DataGridView _dgv, List<Object> value)
        {

            if (_dgv.InvokeRequired)
            {
                _dgv.Invoke(new Action(() =>
                {
                    _dgv.DataSource = value;
                }));
            }
            else _dgv.DataSource = value;

        }


        //public void InitialiserDgv(DataGridView dgv)
        //{
        //    for (int i = 0; i < dgv.ColumnCount - 1; i++)
        //    {
        //        AffecterVisibiliteDgv(i, false, dgv);
        //        //dgv.Columns[i].ReadOnly = true;

        //    }
        //    if (dgv != null & dgv.ColumnCount > 0)
        //    {
        //        AffecterVisibiliteDgv(0, true, dgv);//groupId
        //        AffecterVisibiliteDgv(3, true, dgv);//CheminsurDisque
        //        AffecterVisibiliteDgv(5, true, dgv);//RefGroupImportFtp
        //        AffecterVisibiliteDgv(16, true, dgv);//nbFiles
        //        AffecterVisibiliteDgv(19, true, dgv);//DateFusionBD
        //        AffecterVisibiliteDgv(4, true, dgv);//DateImportation
        //        ChangerHeaderTextDgv(0, "ID", dgv);
        //        ChangerHeaderTextDgv(3, "Chemin sur disque", dgv);
        //        ChangerHeaderTextDgv(5, "Reference", dgv);
        //        ChangerHeaderTextDgv(16, "# fichiers", dgv);
        //        ChangerHeaderTextDgv(19, "Date integration", dgv);
        //        ChangerHeaderTextDgv(4, "Date telechargement", dgv);

        //    }
        //}
    }
}
