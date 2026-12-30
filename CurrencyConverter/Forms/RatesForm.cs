using System;
using System.Collections.Generic;
using System.Globalization;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : ChildFormBase
    {
        private readonly AppServices _services;

        public RatesForm(AppServices services)
        {
            InitializeComponent();
            _services = services;
        }

        public override void RefreshData()
        {
            FillDates(null);
            if (_services.LoadErrors.Count > 0)
                lblMessage.Text = "تعذرت قراءة بعض الملفات: " + string.Join(" | ", _services.LoadErrors);
        }

        private void FillDates(DateTime? preferred)
        {
            cboDate.Items.Clear();
            foreach (DateTime date in _services.Archive.Dates)
                cboDate.Items.Add(date);

            if (cboDate.Items.Count == 0)
            {
                ShowRates(null);
                lblMessage.Text = "لا توجد أسعار. استخدم زر استيراد JSON.";
                return;
            }

            if (preferred.HasValue && cboDate.Items.Contains(preferred.Value))
                cboDate.SelectedItem = preferred.Value;
            else
                cboDate.SelectedIndex = cboDate.Items.Count - 1;
        }

        private void cboDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDate.SelectedItem != null)
                ShowRates(_services.Archive.Get((DateTime)cboDate.SelectedItem));
        }

        private void ShowRates(ExchangeRateSnapshot snapshot)
        {
            dgvRates.Rows.Clear();
            if (snapshot != null)
            {
                foreach (string code in snapshot.Codes)
                {
                    dgvRates.Rows.Add(code, CurrencyInfo.GetArabicName(code),
                        snapshot.GetRate(code).ToString("0.0000", CultureInfo.InvariantCulture));
                }
            }

            lblCount.Text = "عدد العملات: " + dgvRates.Rows.Count;
            // \u200E تمنع انعكاس ترتيب أجزاء التاريخ داخل النص العربي
            lblDataDate.Text = snapshot == null ? "" :
                "تاريخ البيانات: \u200E" + snapshot.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (dlgImport.ShowDialog(this) != DialogResult.OK)
                return;

            List<string> errors = _services.Archive.Import(dlgImport.FileNames);
            int imported = dlgImport.FileNames.Length - errors.Count;

            DateTime? selected = cboDate.SelectedItem as DateTime?;
            FillDates(selected);
            lblMessage.Text = "";

            if (errors.Count > 0)
                ShowWarning("تم استيراد " + imported + " ملف. تعذر استيراد:\n" + string.Join("\n", errors));
            else
                ShowInfo("تم استيراد " + imported + " ملف بنجاح.");
        }
    }
}
