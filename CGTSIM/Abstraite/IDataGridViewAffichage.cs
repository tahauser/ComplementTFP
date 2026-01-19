using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace CGTSIM.Abstraite
{
    public interface IDataGridViewAffichage
    {
        void AffecterVisibiliteDgv(int i, bool value, DataGridView _dgv);
        void ChangerDisplayIndexDgv(int i, int value, DataGridView _dgv);
        void ChangerHeaderTextDgv(int i, string value, DataGridView _dgv);
        void ChangerLectureColumnDgv(int i, bool value, DataGridView _dgv);
        void ChangerWithColumnDgv(int i, int value, DataGridView _dgv);
        void SetDgv(DataGridView _dgv, List<Object> value);
    }
}
