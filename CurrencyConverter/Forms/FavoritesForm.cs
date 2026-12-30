using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm : ChildFormBase
    {
        private readonly FavoritesManager _favorites;

        public FavoritesForm(FavoritesManager favorites)
        {
            InitializeComponent();
            _favorites = favorites;
        }

        public event EventHandler<PairChosenEventArgs> PairChosen;

        public override void RefreshData()
        {
            dgvFavorites.Rows.Clear();
            foreach (Tuple<string, string> pair in _favorites.Pairs)
            {
                int index = dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
                dgvFavorites.Rows[index].Tag = pair;
            }
        }

        private Tuple<string, string> SelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                ShowWarning("حدد زوجاً من الجدول أولاً.");
                return null;
            }

            return (Tuple<string, string>)dgvFavorites.SelectedRows[0].Tag;
        }

        private void UsePair(Tuple<string, string> pair)
        {
            if (pair != null && PairChosen != null)
                PairChosen(this, new PairChosenEventArgs(pair.Item1, pair.Item2));
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            UsePair(SelectedPair());
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // تجاهل النقر على رؤوس الأعمدة
            if (e.RowIndex < 0)
                return;

            UsePair((Tuple<string, string>)dgvFavorites.Rows[e.RowIndex].Tag);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = SelectedPair();
            if (pair == null)
                return;

            _favorites.Remove(pair);
            RefreshData();
        }
    }
}
