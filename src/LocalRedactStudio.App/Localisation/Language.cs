using System.Runtime.InteropServices;

namespace LocalRedactStudio.App.Localisation;

public enum Language
{
    English,
    Finnish,
}

/// <summary>
/// Reads the language of the system. .NET cannot tell it here, because the application runs without culture data
/// (InvariantGlobalization).
/// </summary>
internal static class SystemLanguage
{
    private const int FinnishLanguageId = 0x0B;

    public static Language Detect() =>
        OperatingSystem.IsWindows() ? FromWindows(GetUserDefaultUILanguage()) : FromEnvironment(Environment.GetEnvironmentVariable);

    /// <summary>The lowest ten bits are the language, the rest the region.</summary>
    internal static Language FromWindows(ushort languageId) =>
        (languageId & 0x3FF) == FinnishLanguageId ? Language.Finnish : Language.English;

    /// <summary>
    /// Follows gettext: the first of LC_ALL, LC_MESSAGES and LANG that is set decides, and LANGUAGE is a list of wishes
    /// that goes before it, unless the locale is C.
    /// </summary>
    internal static Language FromEnvironment(Func<string, string?> read)
    {
        var locale = Array.Find([read("LC_ALL"), read("LC_MESSAGES"), read("LANG")], v => !string.IsNullOrEmpty(v)) ?? "C";
        if (LanguageOf(locale) is "c" or "posix")
        {
            return Language.English;
        }

        var wishes = (read("LANGUAGE") ?? "").Split(':', StringSplitOptions.RemoveEmptyEntries).Append(locale).Select(LanguageOf);
        return wishes.FirstOrDefault(l => l is "fi" or "en") == "fi" ? Language.Finnish : Language.English;
    }

    /// <summary>"fi_FI.UTF-8" becomes "fi".</summary>
    private static string LanguageOf(string locale) => locale.Split('_', '-', '.', '@')[0].ToLowerInvariant();

    [DllImport("kernel32.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern ushort GetUserDefaultUILanguage();
}
