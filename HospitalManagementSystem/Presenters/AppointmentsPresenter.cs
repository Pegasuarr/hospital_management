using System;
using System.Collections.Generic;
using System.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IAppointmentsView : IHospitalView
    {
        void BindLookups(List<Patient> patients, List<Doctor> doctors);
        void BindAppointments(DataTable appointments);
        void ClearAppointmentForm();
    }

    public class AppointmentsPresenter : IPresenter
    {
        private readonly IAppointmentsView _view;
        private readonly AppointmentDataAccess _appointmentDA;
        private readonly PatientDataAccess _patientDA;
        private readonly DoctorDataAccess _doctorDA;

        public AppointmentsPresenter(IAppointmentsView view)
            : this(view, new AppointmentDataAccess(), new PatientDataAccess(), new DoctorDataAccess())
        {
        }

        public AppointmentsPresenter(IAppointmentsView view, AppointmentDataAccess appointmentDA, PatientDataAccess patientDA, DoctorDataAccess doctorDA)
        {
            _view = view;
            _appointmentDA = appointmentDA;
            _patientDA = patientDA;
            _doctorDA = doctorDA;
        }

        public void Initialize() => LoadData();

        public void LoadData()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();
                var patients = _patientDA.GetPatientsList();
                var doctors = _doctorDA.GetActiveDoctors();
                _view.BindLookups(patients, doctors);
                _view.BindAppointments(_appointmentDA.GetAllAppointments());
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading appointments: {ex.Message}");
            }
        }

        public void Search(string keyword, string status, DateTime? date)
        {
            try
            {
                _view.BindAppointments(_appointmentDA.SearchAppointments(keyword, status, date));
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error searching appointments: {ex.Message}");
            }
        }

        public bool HasConflict(int doctorId, DateTime apptTime, int? currentApptId, out string conflictDetails)
            => _appointmentDA.HasConflict(doctorId, apptTime, currentApptId, out conflictDetails);

        public void SaveAppointment(Appointment appt, bool isNew)
        {
            try
            {
                if (isNew)
                {
                    int id = _appointmentDA.BookAppointment(appt);
                    if (id > 0)
                    {
                        _view.ShowInfo("Appointment booked successfully!", "Booked");
                        _view.ClearAppointmentForm();
                        LoadData();
                    }
                }
                else
                {
                    if (_appointmentDA.UpdateAppointment(appt))
                    {
                        _view.ShowInfo("Appointment updated!", "Updated");
                        _view.ClearAppointmentForm();
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error saving appointment: {ex.Message}");
            }
        }

        public void UpdateStatus(int appointmentId, string newStatus)
        {
            try
            {
                if (_appointmentDA.UpdateStatus(appointmentId, newStatus))
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error updating status: {ex.Message}");
            }
        }

        public void SyncRoster()
        {
            DoctorDataAccess.CleanDummyDoctorsAndSyncRoster();
            LoadData();
            _view.ShowInfo("Doldam Hospital Doctor Roster synchronized!", "Sync Complete");
        }
    }
}
