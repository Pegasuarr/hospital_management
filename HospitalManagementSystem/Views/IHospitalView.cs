namespace HospitalManagementSystem.Views
{
    /// <summary>
    /// Base view contract shared by all WinForms views in the MVP architecture.
    /// </summary>
    public interface IHospitalView
    {
        void ShowError(string message, string title = "Error");
        void ShowInfo(string message, string title = "Information");
        void ShowWarning(string message, string title = "Notice");
    }
}
