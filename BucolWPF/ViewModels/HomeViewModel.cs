using System.Windows.Input;
using BucolWPF.Commands;
using BucolWPF.Services;

namespace BucolWPF.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand NavigateAddStaffCommand { get; }

        public HomeViewModel(INavigationService addStaffNavigationService)
        {
            NavigateAddStaffCommand = new OpenAddStaffCommand(addStaffNavigationService);
        }
    }
}
