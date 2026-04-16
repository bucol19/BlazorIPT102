using System;
using System.Collections.Generic;
using System.Text;
using BucolFramework.Extensions;
using Domain.Models;
using Domain.Commands;
namespace BucolFramework.Commands
{
    public class DeleteCommand : IDeleteCommand
    {
        private readonly Repository _repository;

        public DeleteCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Staff model)
        {
            var parameters = model.ToDeleteStaffDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[DeleteStaff]", parameters);
        }
    }
}
