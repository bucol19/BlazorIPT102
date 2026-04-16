using Domain.Models;
namespace Domain.Queries
{
    public interface IReadStaffById
    {
        Task<Staff?> ExecuteAsync(int staffId);

    }
}
