using System;
using System.Collections.Generic;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface ISettingsView : IHospitalView
    {
        void BindSettings(Dictionary<string, string> settings, string connectionString);
        void SetConnectionStatus(string message, bool isSuccess);
    }

    public class SettingsPresenter : IPresenter
    {
        private readonly ISettingsView _view;
        private readonly DashboardDataAccess _dashboardDA;
        private readonly UserDataAccess _userDA;

        public SettingsPresenter(ISettingsView view)
            : this(view, new DashboardDataAccess(), new UserDataAccess())
        {
        }

        public SettingsPresenter(ISettingsView view, DashboardDataAccess dashboardDA, UserDataAccess userDA)
        {
            _view = view;
            _dashboardDA = dashboardDA;
            _userDA = userDA;
        }

        public void Initialize() => LoadSettings();

        public void LoadSettings()
        {
            try
            {
                var settings = _dashboardDA.GetHospitalSettings();
                _view.BindSettings(settings, DatabaseHelper.ConnectionString);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading settings: {ex.Message}");
            }
        }

        public void SaveHospitalSettings(string name, string address, string phone, string email, string hotline)
        {
            try
            {
                _dashboardDA.SaveHospitalSetting("HospitalName", name);
                _dashboardDA.SaveHospitalSetting("HospitalAddress", address);
                _dashboardDA.SaveHospitalSetting("HospitalPhone", phone);
                _dashboardDA.SaveHospitalSetting("HospitalEmail", email);
                _dashboardDA.SaveHospitalSetting("EmergencyHotline", hotline);
                _view.ShowInfo("Hospital settings saved successfully!", "Settings Saved");
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error saving settings: {ex.Message}");
            }
        }

        public void ChangePassword(string newPassword)
        {
            if (AuthService.CurrentUser == null)
            {
                _view.ShowWarning("No active user session.");
                return;
            }

            try
            {
                if (_userDA.ChangePassword(AuthService.CurrentUser.UserID, newPassword))
                {
                    _view.ShowInfo("Your password has been updated!", "Password Changed");
                }
                else
                {
                    _view.ShowError("Failed to update password.");
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error changing password: {ex.Message}");
            }
        }

        public void TestAndSaveConnection(string connectionString)
        {
            DatabaseHelper.ConnectionString = connectionString;
            if (DatabaseHelper.TestConnection(out string error))
            {
                _view.SetConnectionStatus("Connection successful!", true);
            }
            else
            {
                _view.SetConnectionStatus($"Connection failed: {error}", false);
            }
        }

        public void SyncDoctors()
        {
            if (DoctorDataAccess.CleanDummyDoctorsAndSyncRoster())
            {
                _view.ShowInfo("Doldam medical specialists across all 3 seasons synchronized successfully!\n\n18 Doctors available with photos, specialties, and rooms.",
                    "Roster Synchronized");
            }
            else
            {
                _view.ShowError("Could not synchronize roster. Please check database connection.", "Sync Error");
            }
        }

        public void ExecuteSqlScript(string sql)
        {
            DatabaseHelper.ExecuteSqlScript(sql, out int batches, out string? err);
            if (err == null)
            {
                _view.ShowInfo($"SQL script executed successfully ({batches} statements).", "Database Initialized");
            }
            else
            {
                _view.ShowError($"Script execution failed:\n{err}", "SQL Error");
            }
        }
    }
}
