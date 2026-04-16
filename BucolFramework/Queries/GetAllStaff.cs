using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Domain.Models;
using Domain.Queries;
namespace BucolFramework.Queries
{
    public class GetAllStaff : IGetAllStaff
    {
        private readonly Repository _repository;

        public GetAllStaff(Repository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Staff>?> ExecuteAsync()
        {
            return await _repository.GetDataAsync<Staff>("DefaultConnection", "[dbo].[GetAllStaff]", null);
        }
    }
}
