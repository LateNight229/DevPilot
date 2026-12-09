using System.Runtime.Versioning;
using System.Security.Cryptography;
using ProjectOS.Application;

namespace ProjectOS.Infrastructure;

[SupportedOSPlatform("windows")]
public sealed class WindowsSecretProtector : ISecretProtector
{
    public byte[] Protect(ReadOnlySpan<byte> secret)
    {
        var buffer = secret.ToArray();
        try
        {
            return ProtectedData.Protect(buffer, optionalEntropy: null, DataProtectionScope.CurrentUser);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(buffer);
        }
    }

    public byte[] Unprotect(ReadOnlySpan<byte> protectedSecret) =>
        ProtectedData.Unprotect(protectedSecret.ToArray(), optionalEntropy: null, DataProtectionScope.CurrentUser);
}
