// Build metadata populated at compile time by windows/app/build.ps1 via BuildInfo.generated.cs.
// Falls back cleanly to "dev" when compiled without the build script.
internal static partial class BuildInfo
{
    internal static string CommitSha
    {
        get
        {
            string sha = "dev";
            GetInjectedCommitSha(ref sha);
            return sha;
        }
    }

    static partial void GetInjectedCommitSha(ref string sha);
}
