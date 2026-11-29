using System;
using System.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IDashboardView : IHospitalView
    {
        void DisplayStats(DashboardStats stats);
        void DisplayTodayAppointments(DataTable appointments);
    }

    public class DashboardPresenter : IPresenter
    {
        private readonly IDashboardView _view;
        private readonly DashboardDataAccess _dashboardDA;
        private readonly AppointmentDataAccess _appointmentDA;

        public DashboardPresenter(IDashboardView view)
            : this(view, new DashboardDataAccess(), new AppointmentDataAccess())
        {
        }

        public DashboardPresenter(IDashboardView view, DashboardDataAccess dashboardDA, AppointmentDataAccess appointmentDA)
        {
            _view = view;
            _dashboardDA = dashboardDA;
            _appointmentDA = appointmentDA;
        }

        public void Initialize() => LoadDashboard();

        public void LoadDashboard()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();
                var stats = _dashboardDA.GetDashboardStats();
                _view.DisplayStats(stats);

                DataTable dtToday = _appointmentDA.GetTodayAppointments();
                _view.DisplayTodayAppointments(dtToday);
            }
            catch (Exception ex)
            {
                _view.ShowWarning($"Could not load dashboard data:\n{ex.Message}", "Dashboard Notice");
            }
        }
    }
}
