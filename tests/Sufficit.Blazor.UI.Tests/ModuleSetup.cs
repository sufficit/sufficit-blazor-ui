using Bunit;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Sets up a colocated SUI browser module in bUnit by its path, whatever
/// version the import address carries (the library appends its version as a
/// query string, and that changes with every Release build).
/// </summary>
internal static class ModuleSetup
{
    public static BunitJSModuleInterop SetupSuiModule(this BunitJSInterop interop, string path)
        => interop.SetupModule(invocation => invocation.Identifier == "import"
            && invocation.Arguments.Count == 1
            && invocation.Arguments[0] is string address
            && address.StartsWith("./_content/Sufficit.Blazor.UI/" + path + "?v=", StringComparison.Ordinal));
}
