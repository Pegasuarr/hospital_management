using System.Windows.Forms;
using HospitalManagementSystem.Helpers;

namespace HospitalManagementSystem.Views
{
    /// <summary>
    /// Shared base UserControl providing common MVP view feedback helpers and clinical styling.
    /// </summary>
    public class BaseHospitalView : UserControl, IHospitalView
    {
        public BaseHospitalView()
        {
            Dock = DockStyle.Fill;
            BackColor = UITheme.Background;
        }

        public virtual void ShowError(string message, string title = "Error")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public virtual void ShowInfo(string message, string title = "Information")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public virtual void ShowWarning(string message, string title = "Notice")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
