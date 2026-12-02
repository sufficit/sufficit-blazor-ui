namespace Sufficit.Blazor.UI.Services;

/// <summary>
/// The texts the library writes on its own, with no parameter in between:
/// close buttons, the confirmation dialog and the clipboard messages.
/// </summary>
/// <remarks>
/// The defaults are Brazilian Portuguese, the language the library has always
/// shipped. An application in another language registers its own instance
/// through <c>AddSufficitUI(options =&gt; options.Texts = SUITexts.English)</c>
/// or a copy with individual texts changed. Texts that already have a
/// parameter on their component keep that parameter as the override.
/// </remarks>
public sealed record SUITexts
{
    /// <summary>Accessible name of a close or dismiss button.</summary>
    public string Close { get; init; } = "Fechar";

    /// <summary>Negative action of the confirmation dialog.</summary>
    public string Cancel { get; init; } = "Cancelar";

    /// <summary>Affirmative action of the confirmation dialog.</summary>
    public string Confirm { get; init; } = "Confirmar";

    /// <summary>Message shown after an unnamed value was copied.</summary>
    public string Copied { get; init; } = "Copiado para a área de transferência.";

    /// <summary>Message shown after a named value was copied; <c>{0}</c> is the name.</summary>
    public string CopiedNamed { get; init; } = "{0} copiado para a área de transferência.";

    /// <summary>Prefix of the message shown when copying failed.</summary>
    public string CopyFailed { get; init; } = "Erro ao copiar";

    /// <summary>Reason shown when a failure carries no message.</summary>
    public string UnknownFailure { get; init; } = "falha desconhecida";

    /// <summary>Brazilian Portuguese, the default.</summary>
    public static SUITexts Portuguese { get; } = new();

    /// <summary>English.</summary>
    public static SUITexts English { get; } = new()
    {
        Close = "Close",
        Cancel = "Cancel",
        Confirm = "Confirm",
        Copied = "Copied to the clipboard.",
        CopiedNamed = "{0} copied to the clipboard.",
        CopyFailed = "Could not copy",
        UnknownFailure = "unknown failure",
    };
}
