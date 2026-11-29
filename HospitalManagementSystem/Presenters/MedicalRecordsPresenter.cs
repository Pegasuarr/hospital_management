using System;
using System.Collections.Generic;
using System.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IMedicalRecordsView : IHospitalView
    {
        void BindLookups(List<Patient> patients, List<Doctor> doctors);
        void BindRecords(DataTable records);
        void ClearRecordForm();
    }

    public class MedicalRecordsPresenter : IPresenter
    {
        private readonly IMedicalRecordsView _view;
        private readonly MedicalRecordDataAccess _recordDA;
        private readonly PatientDataAccess _patientDA;
        private readonly DoctorDataAccess _doctorDA;

        public MedicalRecordsPresenter(IMedicalRecordsView view)
            : this(view, new MedicalRecordDataAccess(), new PatientDataAccess(), new DoctorDataAccess())
        {
        }

        public MedicalRecordsPresenter(IMedicalRecordsView view, MedicalRecordDataAccess recordDA, PatientDataAccess patientDA, DoctorDataAccess doctorDA)
        {
            _view = view;
            _recordDA = recordDA;
            _patientDA = patientDA;
            _doctorDA = doctorDA;
        }

        public void Initialize() => LoadData();

        public void LoadData()
        {
            try
            {
                var patients = _patientDA.GetPatientsList();
                var doctors = _doctorDA.GetActiveDoctors();
                _view.BindLookups(patients, doctors);
                _view.BindRecords(_recordDA.GetAllRecords());
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading medical records: {ex.Message}");
            }
        }

        public void Search(string keyword)
        {
            try
            {
                _view.BindRecords(_recordDA.SearchRecords(keyword));
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error searching records: {ex.Message}");
            }
        }

        public void FilterByPatient(int patientId)
        {
            try
            {
                _view.BindRecords(_recordDA.GetRecordsByPatient(patientId));
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error filtering records: {ex.Message}");
            }
        }

        public void SaveRecord(MedicalRecord rec, bool isNew)
        {
            try
            {
                if (isNew)
                {
                    int id = _recordDA.AddRecord(rec);
                    if (id > 0)
                    {
                        _view.ShowInfo("Medical record saved!", "Saved");
                        _view.ClearRecordForm();
                        LoadData();
                    }
                }
                else
                {
                    if (_recordDA.UpdateRecord(rec))
                    {
                        _view.ShowInfo("Medical record updated!", "Updated");
                        _view.ClearRecordForm();
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error saving medical record: {ex.Message}");
            }
        }

        public MedicalRecord? GetRecordById(int recordId) => _recordDA.GetRecordById(recordId);
    }
}
