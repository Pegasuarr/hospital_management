using System;
using System.Collections.Generic;
using System.Data;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IPatientsView : IHospitalView
    {
        void BindPatients(List<Patient> activePatients, DataTable allPatients, DataTable rooms, Dictionary<string, bool> docAvailability);
        void BindSearchResults(DataTable results);
        void LogOperation(string message);
    }

    public class PatientsPresenter : IPresenter
    {
        private readonly IPatientsView _view;
        private readonly PatientDataAccess _patientDA;

        public PatientsPresenter(IPatientsView view)
            : this(view, new PatientDataAccess())
        {
        }

        public PatientsPresenter(IPatientsView view, PatientDataAccess patientDA)
        {
            _view = view;
            _patientDA = patientDA;
        }

        public void Initialize() => RefreshAll();

        public void RefreshAll()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();
                PatientDataAccess.EnsureRoomsSeeded();

                var active = _patientDA.GetActivePatientsList();
                var all = _patientDA.GetAllPatientsInfo();
                var rooms = _patientDA.GetRoomStatuses();
                var docAvail = _patientDA.GetDoctorSpecialtyAvailability();

                _view.BindPatients(active, all, rooms, docAvail);
            }
            catch (Exception ex)
            {
                _view.LogOperation($"Error refreshing monitors: {ex.Message}");
            }
        }

        public void SyncDoctors()
        {
            DoctorDataAccess.CleanDummyDoctorsAndSyncRoster();
            RefreshAll();
            _view.LogOperation("Doctor roster synchronized with Doldam specialists.");
        }

        public void Search(string keyword, string status)
        {
            try
            {
                _view.BindSearchResults(_patientDA.SearchPatients(keyword, status));
            }
            catch (Exception ex)
            {
                _view.LogOperation($"Search error: {ex.Message}");
            }
        }

        public bool RegisterPatient(int? customId, string name, int age, string disease, out int finalId, out string error)
            => _patientDA.RegisterPatient(customId, name, age, disease, out finalId, out error);

        public bool AssignDoctor(int patientId, string specialty, out string doctorName, out string? photoPath, out string message)
            => _patientDA.AssignDoctor(patientId, specialty, out doctorName, out photoPath, out message);

        public DataTable GetTopDoctorForSpecialty(string specialty)
        {
            string queryDoc = DatabaseHelper.IsPostgreSql
                ? "SELECT FullName, Specialization, RoomNumber, Season, PhotoPath FROM Doctors WHERE LOWER(Specialization) = @Spec AND IsAvailable = TRUE AND IsActive = TRUE ORDER BY DoctorID ASC LIMIT 1"
                : "SELECT TOP 1 FullName, Specialization, RoomNumber, Season, PhotoPath FROM Doctors WHERE LOWER(Specialization) = @Spec AND IsAvailable = 1 AND IsActive = 1 ORDER BY DoctorID ASC";

            return DatabaseHelper.ExecuteQuery(queryDoc, new[] { new Microsoft.Data.SqlClient.SqlParameter("@Spec", specialty.ToLowerInvariant()) });
        }

        public bool CheckInRoom(int patientId, int roomNumber, out string message)
            => _patientDA.CheckInRoom(patientId, roomNumber, out message);

        public bool CalculateBill(int patientId, out double totalBill, out string invoice, out string error)
            => _patientDA.CalculateBill(patientId, out totalBill, out invoice, out error);

        public bool DischargePatient(int patientId, out List<string> steps, out string message)
            => _patientDA.DischargePatient(patientId, out steps, out message);
    }
}
