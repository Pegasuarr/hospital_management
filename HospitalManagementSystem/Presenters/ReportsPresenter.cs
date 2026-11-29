using System;
using System.Data;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IReportsView : IHospitalView
    {
        void BindReport(DataTable table, string summaryText);
    }

    public class ReportsPresenter : IPresenter
    {
        private readonly IReportsView _view;

        public ReportsPresenter(IReportsView view)
        {
            _view = view;
        }

        public void Initialize()
        {
        }

        public void RunReport(string query, string reportTitle)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                _view.BindReport(dt, $"{reportTitle}: {dt.Rows.Count} rows");
            }
            catch (Exception ex)
            {
                _view.ShowError($"Failed to generate report: {ex.Message}", "Report Error");
            }
        }
    }
}
