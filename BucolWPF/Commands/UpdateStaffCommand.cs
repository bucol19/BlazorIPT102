using System;
using BucolWPF.ViewModels;

namespace BucolWPF.Commands
{
    public class UpdateStaffCommand : BaseCommand
    {
        private readonly AddStaffViewModel _viewModel;

        public UpdateStaffCommand(AddStaffViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _ = _viewModel.UpdateStaff();
        }
    }
}
