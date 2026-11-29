using System;
using System.Threading.Tasks;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Presenters
{
    public interface ILoginView
    {
        string SelectedRole { get; }
        string Password { get; }
        void SetStatus(string message, bool isError, bool isConnecting = false);
        void NavigateToDashboard();
        void PromptDatabaseSettings(string error);
    }

    public class LoginPresenter : IPresenter
    {
        private readonly ILoginView _view;

        public LoginPresenter(ILoginView view)
        {
            _view = view;
        }

        public void Initialize()
        {
            Task.Run(() => DoctorDataAccess.EnsureDrRomanticRoster());
        }

        public void AttemptLogin()
        {
            _view.SetStatus("Connecting to database...", isError: false, isConnecting: true);

            string role = _view.SelectedRole;
            string password = _view.Password;

            if (AuthService.LoginByRole(role, password, out string error))
            {
                _view.SetStatus("Login successful!", isError: false);
                _view.NavigateToDashboard();
            }
            else
            {
                _view.SetStatus(error, isError: true);

                if (IsConnectionError(error))
                {
                    _view.PromptDatabaseSettings(error);
                }
            }
        }

        private static bool IsConnectionError(string error)
        {
            return error.IndexOf("network-related", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   error.IndexOf("connection", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   error.IndexOf("instance-specific", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   error.IndexOf("failed to connect", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   error.IndexOf("refused", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   error.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
