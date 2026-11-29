using System;
using System.Collections.Generic;
using System.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IDoctorsView : IHospitalView
    {
        void BindDoctors(DataTable doctors);
        void BindSpecializations(List<string> specializations);
        void ClearDoctorForm();
    }

    public class DoctorsPresenter : IPresenter
    {
        private readonly IDoctorsView _view;
        private readonly DoctorDataAccess _doctorDA;

        public DoctorsPresenter(IDoctorsView view)
            : this(view, new DoctorDataAccess())
        {
        }

        public DoctorsPresenter(IDoctorsView view, DoctorDataAccess doctorDA)
        {
            _view = view;
            _doctorDA = doctorDA;
        }

        public void Initialize() => LoadDoctors();

        public void LoadDoctors()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster();
                _view.BindDoctors(_doctorDA.GetAllDoctors());
                _view.BindSpecializations(_doctorDA.GetSpecializations());
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading doctors: {ex.Message}");
            }
        }

        public void Search(string keyword, string specialization, string status)
        {
            try
            {
                _view.BindDoctors(_doctorDA.SearchDoctors(keyword, specialization, status));
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error searching doctors: {ex.Message}");
            }
        }

        public void SaveDoctor(Doctor doctor, bool isNew)
        {
            try
            {
                if (isNew)
                {
                    int id = _doctorDA.AddDoctor(doctor);
                    if (id > 0)
                    {
                        _view.ShowInfo("Doctor added successfully!", "Success");
                        _view.ClearDoctorForm();
                        LoadDoctors();
                    }
                    else
                    {
                        _view.ShowError("Failed to add doctor.");
                    }
                }
                else
                {
                    if (_doctorDA.UpdateDoctor(doctor))
                    {
                        _view.ShowInfo("Doctor updated successfully!", "Success");
                        _view.ClearDoctorForm();
                        LoadDoctors();
                    }
                    else
                    {
                        _view.ShowError("Failed to update doctor.");
                    }
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error saving doctor: {ex.Message}");
            }
        }

        public void DeleteDoctor(int doctorId)
        {
            try
            {
                if (_doctorDA.DeleteDoctor(doctorId))
                {
                    _view.ShowInfo("Doctor deleted successfully.", "Deleted");
                    _view.ClearDoctorForm();
                    LoadDoctors();
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error deleting doctor: {ex.Message}");
            }
        }

        public bool SyncRoster()
        {
            bool success = DoctorDataAccess.CleanDummyDoctorsAndSyncRoster();
            if (success)
            {
                LoadDoctors();
                _view.ShowInfo("Doldam Hospital Roster (18 doctors across Seasons 1-3) synchronized successfully!", "Roster Synchronized");
            }
            else
            {
                _view.ShowError("Could not synchronize roster. Please check database connection.", "Sync Error");
            }
            return success;
        }
    }
}
