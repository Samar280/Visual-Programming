using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private const int ExpandedWidth = 180;
        private const int CollapsedWidth = 50;

        private readonly AppServices _services;
        private ChildFormBase _current;

        public MainForm(AppServices services)
        {
            InitializeComponent();
            _services = services;
            ShowHome();
        }

        public bool LoggedOut { get; private set; }

        private void ShowChild(ChildFormBase form, Button navButton)
        {
            if (_current != null)
            {
                pnlContent.Controls.Remove(_current);
                _current.Dispose();
            }

            _current = form;
            form.PrepareForHosting();
            pnlContent.Controls.Add(form);
            form.Show();
            form.RefreshData();
            Highlight(navButton);
        }

        private void Highlight(Button selected)
        {
            foreach (Control control in pnlSidebar.Controls)
                control.BackColor = pnlSidebar.BackColor;
            selected.BackColor = Color.FromArgb(46, 125, 50);
        }

        private void ShowHome()
        {
            ShowChild(new HomeForm(), btnHome);
        }

        private ConvertForm ShowConvert()
        {
            ConvertForm form = new ConvertForm(_services);
            ShowChild(form, btnConvert);
            return form;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            bool collapse = pnlSidebar.Width == ExpandedWidth;
            pnlSidebar.Width = collapse ? CollapsedWidth : ExpandedWidth;
            btnMenu.Text = collapse ? "☰" : "القائمة";

            foreach (Control control in pnlSidebar.Controls)
            {
                control.Width = pnlSidebar.Width;
                if (control != btnMenu)
                    control.Visible = !collapse;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            ShowChild(new RatesForm(_services), btnRates);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            ShowConvert();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesForm form = new FavoritesForm(_services.Favorites);
            form.PairChosen += FavoritePairChosen;
            ShowChild(form, btnFavorites);
        }

        private void FavoritePairChosen(object sender, PairChosenEventArgs e)
        {
            // التأجيل حتى ينتهي حدث الجدول قبل التخلص من شاشة المفضلة
            BeginInvoke((MethodInvoker)delegate { ShowConvert().SelectPair(e.From, e.To); });
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowChild(new HistoryForm(_services), btnHistory);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _services.Favorites.Clear();
            LoggedOut = true;
            Close();
        }
    }
}
