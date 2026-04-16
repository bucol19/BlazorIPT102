using Dapper;
using Domain.Models;

namespace BucolFramework.Extensions
{
    public static class StaffExtensions
    {
        public static DynamicParameters ToCreateStaffDynamicParameters(this Staff staff)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@StaffName", staff.StaffName);
            parameters.Add("@ContactNumber", staff.ContactNumber);
            parameters.Add("@Address", staff.Address);
            parameters.Add("@Position", staff.Position);

            return parameters;
        }

        public static DynamicParameters ToStaffDynamicParameters(this Staff staff)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", staff.StaffId);
            parameters.Add("@StaffName", staff.StaffName);
            parameters.Add("@ContactNumber", staff.ContactNumber);
            parameters.Add("@Address", staff.Address);
            parameters.Add("@Position", staff.Position);

            return parameters;
        }

        public static DynamicParameters ToDeleteStaffDynamicParameters(this Staff staff)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", staff.StaffId);

            return parameters;
        }
    }
}
