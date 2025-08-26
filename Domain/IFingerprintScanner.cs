// Domain/IFingerprintScanner.cs
using System.Threading.Tasks;

namespace RoyalGym.Domain
{
    // Captures a single sample, returns a serialized "feature set" blob for verification.
    public interface IFingerprintScanner
    {
        Task<byte[]> CaptureVerificationFeaturesAsync();
    }
}