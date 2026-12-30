using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class HistoryForm : ChildFormBase
    {
        private readonly AppServices _services;

        public HistoryForm(AppServices services)
        {
            InitializeComponent();
            _services = services;
        }

        public override void RefreshData()
        {
            IList<DateTime> dates = _services.Archive.Dates;
            if (dates.Count == 0)
            {
                lblMessage.Text = "لا توجد بيانات.";
                return;
            }

            dtpFrom.Value = dates[0];
            dtpTo.Value = dates[dates.Count - 1];

            cboCurrency.Items.Clear();
            cboCurrency.Items.AddRange(_services.Archive.AllCodes().Where(c => c != "USD").ToArray());
            if (cboCurrency.Items.Count > 0)
                cboCurrency.SelectedIndex = 0;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            chartRates.SetPoints(new List<RatePoint>());
            lblStats.Text = "";
            lblMessage.Text = "";

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                ShowWarning("تاريخ البداية يجب ألا يكون بعد تاريخ النهاية.");
                return;
            }

            string code = cboCurrency.SelectedItem as string;
            if (code == null)
            {
                ShowWarning("اختر العملة.");
                return;
            }

            List<RatePoint> points = _services.History.GetPoints(code, dtpFrom.Value, dtpTo.Value);
            if (points.Count == 0)
            {
                lblMessage.Text = "لا توجد بيانات لهذه العملة في الفترة المحددة.";
                return;
            }

            chartRates.SetPoints(points);
            RateStatistics stats = _services.History.Calculate(points);

            lblStats.Text = string.Format(CultureInfo.InvariantCulture,
                "عدد الأيام: {0}   |   أدنى: {1:0.0000}   |   أعلى: {2:0.0000}   |   المتوسط: {3:0.0000}",
                stats.Days, stats.Minimum, stats.Maximum, stats.Average);
        }
    }
}
