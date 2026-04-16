using System;
using BucolWPF.ViewModels;

namespace BucolWPF.Commands
{
    public class AddStaff : BaseCommand
    {
        private readonly AddStaffViewModel _viewModel;

        public AddStaff(AddStaffViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.SaveStaff();
        }
    }
}
