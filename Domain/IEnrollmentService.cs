// Domain/IEnrollmentService.cs
using System.Threading.Tasks;

namespace RoyalGym.Domain
{
    // Collects several samples and returns a DP template as bytes.
    public interface IEnrollmentService
    {
        Task<byte[]> EnrollAsync();
    }
}