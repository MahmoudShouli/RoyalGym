// Domain/IFingerprintMatcher.cs
namespace RoyalGym.Domain
{
    public interface IFingerprintMatcher
    {
        bool Verify(byte[] capturedFeatures, byte[] storedTemplateBytes, out int far);
    }
}