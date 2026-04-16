using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models;
using Domain.Commands;
using BucolFramework.Extensions;
namespace BucolFramework.Commands
{
    public class CreateCommand : ICreateCommand
    {
            private readonly Repository _repository;

            public CreateCommand(Repository repository)
            {
                _repository = repository;
            }

            public async Task ExecuteAsync(Staff staff)
            {
                var parameters = staff.ToCreateStaffDynamicParameters();
                await _repository.SaveDataAsync("DefaultConnection", "[dbo].[CreateStaff]", parameters);
            }
        }
}
