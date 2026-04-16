using Dapper;
using Domain.Models;
using Domain.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BucolFramework.Queries
{
    public class ReadStaffById : IReadStaffById
    {
        private readonly Repository _repository;

        public ReadStaffById(Repository repository)
        {
            _repository = repository;
        }

        public async Task<Staff?> ExecuteAsync(int staffId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", staffId);

            var result = await _repository.GetDataAsync<Staff>("DefaultConnection", "[dbo].[ReadStaffById]", parameters);
            return result.FirstOrDefault();
        }
    }
}
