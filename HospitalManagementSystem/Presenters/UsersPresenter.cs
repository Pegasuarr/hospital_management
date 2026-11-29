using System;
using System.Data;
using HospitalManagementSystem.DataAccess;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Views;

namespace HospitalManagementSystem.Presenters
{
    public interface IUsersView : IHospitalView
    {
        void BindUsers(DataTable users);
        void ClearUserForm();
    }

    public class UsersPresenter : IPresenter
    {
        private readonly IUsersView _view;
        private readonly UserDataAccess _userDA;

        public UsersPresenter(IUsersView view)
            : this(view, new UserDataAccess())
        {
        }

        public UsersPresenter(IUsersView view, UserDataAccess userDA)
        {
            _view = view;
            _userDA = userDA;
        }

        public void Initialize() => LoadUsers();

        public void LoadUsers()
        {
            try
            {
                DoctorDataAccess.EnsureDrRomanticRoster(force: true);
                _view.BindUsers(_userDA.GetAllUsers());
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading users: {ex.Message}");
            }
        }

        public void SaveUser(User user, bool isNew, bool updatePassword)
        {
            try
            {
                if (isNew)
                {
                    if (_userDA.AddUser(user))
                    {
                        _view.ShowInfo($"User '{user.Username}' created successfully!", "User Added");
                        _view.ClearUserForm();
                        LoadUsers();
                    }
                    else
                    {
                        _view.ShowError("Failed to create user. Username may already exist.");
                    }
                }
                else
                {
                    if (_userDA.UpdateUser(user, updatePassword))
                    {
                        _view.ShowInfo($"User #{user.UserID} updated successfully!", "User Updated");
                        _view.ClearUserForm();
                        LoadUsers();
                    }
                    else
                    {
                        _view.ShowError("Failed to update user.");
                    }
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Database error: {ex.Message}");
            }
        }

        public void DeleteUser(int userId)
        {
            try
            {
                if (_userDA.DeleteUser(userId))
                {
                    _view.ShowInfo("User deleted successfully.", "Deleted");
                    _view.ClearUserForm();
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error deleting user: {ex.Message}");
            }
        }
    }
}
