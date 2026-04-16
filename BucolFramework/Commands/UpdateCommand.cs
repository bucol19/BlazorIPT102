using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models;
using Domain.Commands;  
using BucolFramework.Extensions;
namespace BucolFramework.Commands
{
        public class UpdateCommand : IUpdateCommand
        {
            private readonly Repository _repository;

            public UpdateCommand(Repository repository)
            {
                _repository = repository;
            }

            public async Task ExecuteAsync(Staff model)
            {
                var parameters = model.ToStaffDynamicParameters();
                await _repository.SaveDataAsync("DefaultConnection", "[dbo].[UpdateStaff]", parameters);
            }
        }
}
