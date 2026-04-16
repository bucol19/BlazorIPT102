using System;
using Domain.Models;
using BucolWPF.ViewModels;

namespace BucolWPF.Commands
{
    public class EditStaffCommand : BaseCommand
    {
        private readonly AddStaffViewModel _viewModel;

        public EditStaffCommand(AddStaffViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Staff staff)
            {
                _viewModel.LoadStaffForEdit(staff);
            }
        }
    }
}
