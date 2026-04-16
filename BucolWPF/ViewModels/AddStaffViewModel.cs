using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Domain.Commands;
using Domain.Models;
using Domain.Queries;
using BucolWPF.Commands;
using BucolWPF.Services;

namespace BucolWPF.ViewModels
{
    public class AddStaffViewModel : BaseViewModel
    {
        private readonly ICreateCommand _createStaff;
        private readonly IGetAllStaff _getAllStaff;
        private readonly IUpdateCommand _updateStaff;
        private readonly IDeleteCommand _deleteStaff;

        private string _staffName = string.Empty;
        private string _contactNumber = string.Empty;
        private string _address = string.Empty;
        private string _position = string.Empty;
        private string _searchText = string.Empty;
        private bool _isEditMode = false;
        private int _currentStaffId;
        private readonly ObservableCollection<Staff> _allStaff = new();

        public AddStaffViewModel(
            ICreateCommand createStaff,
            IGetAllStaff getAllStaff,
            IUpdateCommand updateStaff,
            IDeleteCommand deleteStaff,
            INavigationService homeNavigationService)
        {
            _createStaff = createStaff;
            _getAllStaff = getAllStaff;
            _updateStaff = updateStaff;
            _deleteStaff = deleteStaff;

            StaffList = new ObservableCollection<Staff>();

            SaveCommand = new AddStaff(this);
            UpdateCommand = new UpdateStaffCommand(this);
            DeleteCommand = new DeleteStaffCommand(this);
            EditCommand = new EditStaffCommand(this);
            CancelCommand = new OpenHomeCommand(homeNavigationService);

            _ = LoadStaffAsync();
        }

        public ObservableCollection<Staff> StaffList { get; }

        public string StaffName
        {
            get => _staffName;
            set { _staffName = value; OnPropertyChanged(nameof(StaffName)); }
        }

        public string ContactNumber
        {
            get => _contactNumber;
            set { _contactNumber = value; OnPropertyChanged(nameof(ContactNumber)); }
        }

        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }

        public string Position
        {
            get => _position;
            set { _position = value; OnPropertyChanged(nameof(Position)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); FilterStaff(); }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
                OnPropertyChanged(nameof(IsAddMode));
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public bool IsAddMode => !IsEditMode;
        public string SaveButtonText => IsEditMode ? "Update" : "Save";

        public ICommand SaveCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand CancelCommand { get; }

        public async void SaveStaff()
        {
            if (IsEditMode) { await UpdateStaff(); return; }

            if (string.IsNullOrWhiteSpace(StaffName))
            {
                System.Windows.MessageBox.Show("Staff Name is required.", "Validation",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                var staff = new Staff
                {
                    StaffName = StaffName,
                    ContactNumber = ContactNumber,
                    Address = Address,
                    Position = Position
                };

                await _createStaff.ExecuteAsync(staff);
                ClearForm();
                await LoadStaffAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async Task UpdateStaff()
        {
            if (string.IsNullOrWhiteSpace(StaffName))
            {
                System.Windows.MessageBox.Show("Staff Name is required.", "Validation",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                var staff = new Staff
                {
                    StaffId = _currentStaffId,
                    StaffName = StaffName,
                    ContactNumber = ContactNumber,
                    Address = Address,
                    Position = Position
                };

                await _updateStaff.ExecuteAsync(staff);
                ClearForm();
                IsEditMode = false;
                await LoadStaffAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async void DeleteStaff(Staff staff)
        {
            var result = System.Windows.MessageBox.Show(
                $"Are you sure you want to delete \"{staff.StaffName}\"?",
                "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result != System.Windows.MessageBoxResult.Yes) return;

            try
            {
                await _deleteStaff.ExecuteAsync(staff);
                await LoadStaffAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public void LoadStaffForEdit(Staff staff)
        {
            _currentStaffId = staff.StaffId;
            StaffName = staff.StaffName;
            ContactNumber = staff.ContactNumber;
            Address = staff.Address;
            Position = staff.Position;
            IsEditMode = true;
        }

        private void ClearForm()
        {
            StaffName = string.Empty;
            ContactNumber = string.Empty;
            Address = string.Empty;
            Position = string.Empty;
            IsEditMode = false;
            _currentStaffId = 0;
        }

        private async Task LoadStaffAsync()
        {
            var staffList = await _getAllStaff.ExecuteAsync();

            _allStaff.Clear();
            StaffList.Clear();

            if (staffList != null)
            {
                foreach (var s in staffList)
                {
                    _allStaff.Add(s);
                    StaffList.Add(s);
                }
            }
        }

        private void FilterStaff()
        {
            StaffList.Clear();

            var source = string.IsNullOrWhiteSpace(SearchText)
                ? _allStaff
                : _allStaff.Where(s =>
                    s.StaffName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.ContactNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.Position.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var s in source)
                StaffList.Add(s);
        }
    }
}
