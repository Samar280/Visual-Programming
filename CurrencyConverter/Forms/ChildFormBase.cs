using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    /// <summary>
    /// الأساس المشترك للنوافذ الفرعية المعروضة داخل Panel.
    /// كل شاشة تعيد تعريف RefreshData بطريقتها (تعدد الأشكال).
    /// </summary>
    public class ChildFormBase : Form
    {
        /// <summary>يجهز النافذة للعرض داخل Panel.</summary>
        public void PrepareForHosting()
        {
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
        }

        public virtual void RefreshData()
        {
        }

        protected void ShowWarning(string message)
        {
            MessageBox.Show(this, message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }

        protected void ShowInfo(string message)
        {
            MessageBox.Show(this, message, "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
