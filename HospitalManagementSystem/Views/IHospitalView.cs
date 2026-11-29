namespace HospitalManagementSystem.Views
{
    public interface IHospitalView
    {
        void ShowError(string message, string title = "Error");
        void ShowInfo(string message, string title = "Information");
        void ShowWarning(string message, string title = "Notice");
    }
}
