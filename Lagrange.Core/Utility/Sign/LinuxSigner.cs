namespace Lagrange.Core.Utility.Sign;

internal class LinuxSigner : UrlSigner
{
    // sign.lagrangecore.org returns 404 since the public service was retired
    // alongside the project termination (2025-10-10). Bump the default to the
    // 3.2.27-47354 path so consumers self-host (e.g. with
    // https://github.com/Micuks/ntqq-sign-server pure_sign_server) at the
    // matching protocol and override via SignServerUrl in appsettings.json.
    public LinuxSigner() : base("https://sign.lagrangecore.org/api/sign/47354") { }
}