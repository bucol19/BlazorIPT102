using System;
using BucolWPF.Services;

namespace BucolWPF.Commands
{
    public class OpenAddStaffCommand : BaseCommand
    {
        private readonly INavigationService _navigationService;

        public OpenAddStaffCommand(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public override void Execute(object? parameter)
        {
            _navigationService.Navigate();
        }
    }
}
