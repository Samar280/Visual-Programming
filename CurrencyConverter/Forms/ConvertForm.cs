using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class ConvertForm : ChildFormBase
    {
        private readonly AppServices _services;
        private ExchangeRateSnapshot _latest;
        private bool _loading;

        public ConvertForm(AppServices services)
        {
            InitializeComponent();
            _services = services;
        }

        public override void RefreshData()
        {
            _latest = _services.Archive.Latest;
            btnConvert.Enabled = btnSwap.Enabled = btnAddFavorite.Enabled = _latest != null;
            if (_latest == null)
            {
                lblMessage.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة أسعار العملات.";
                return;
            }

            lblLatest.Text = "أحدث تاريخ للأسعار: \u200E" +
                             _latest.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            _loading = true;
            List<string> codes = _latest.Codes.ToList();
            cboFrom.Items.Clear();
            cboTo.Items.Clear();
            cboFrom.Items.AddRange(codes.ToArray());
            cboTo.Items.AddRange(codes.ToArray());
            cboFrom.SelectedItem = "USD";
            cboTo.SelectedItem = codes.Contains("ILS") ? "ILS" : "USD";
            txtAmount.Text = "100";
            _loading = false;
            Calculate();
        }

        /// <summary>تُستخدم من شاشة المفضلة لتحديد الزوج.</summary>
        public void SelectPair(string from, string to)
        {
            if (!cboFrom.Items.Contains(from) || !cboTo.Items.Contains(to))
            {
                ShowWarning("إحدى عملتي الزوج غير متوفرة في أحدث ملف أسعار.");
                return;
            }

            cboFrom.SelectedItem = from;
            cboTo.SelectedItem = to;
        }

        private void InputChanged(object sender, EventArgs e)
        {
            if (!_loading)
                Calculate();
        }

        /// <summary>يتحقق من المدخلات ويعرض الناتج. يعيد رسالة الخطأ أو null.</summary>
        private string Calculate()
        {
            txtResult.Clear();
            lblRate.Text = "";
            lblMessage.Text = "";

            string from = cboFrom.SelectedItem as string;
            string to = cboTo.SelectedItem as string;
            if (_latest == null || from == null || to == null)
                return lblMessage.Text = "اختر العملتين.";

            try
            {
                decimal unit = _services.Converter.Convert(1m, from, to, _latest);
                lblRate.Text = "1 " + from + " = " + unit.ToString("0.000000", CultureInfo.InvariantCulture) + " " + to;

                decimal amount;
                if (!decimal.TryParse(txtAmount.Text,
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
                        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
                        CultureInfo.InvariantCulture, out amount))
                    return lblMessage.Text = "أدخل مبلغاً رقمياً صحيحاً.";

                if (amount < 0m)
                    return lblMessage.Text = "المبلغ يجب ألا يكون سالباً.";

                decimal result = _services.Converter.Convert(amount, from, to, _latest);
                txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture) + " " + to;
                return null;
            }
            catch (OverflowException)
            {
                return lblMessage.Text = "المبلغ كبير جداً.";
            }
            catch (Exception ex)
            {
                return lblMessage.Text = ex.Message;
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            string error = Calculate();
            if (error != null)
                ShowWarning(error);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object from = cboFrom.SelectedItem;
            _loading = true;
            cboFrom.SelectedItem = cboTo.SelectedItem;
            cboTo.SelectedItem = from;
            _loading = false;
            Calculate();
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cboFrom.SelectedItem as string;
            string to = cboTo.SelectedItem as string;
            if (from == null || to == null)
            {
                ShowWarning("اختر العملتين.");
                return;
            }

            if (_services.Favorites.Add(from, to))
                ShowInfo("تمت إضافة الزوج إلى المفضلة.");
            else
                ShowInfo("الزوج موجود في المفضلة مسبقاً.");
        }
    }
}
