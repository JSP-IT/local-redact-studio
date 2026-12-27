using System.Globalization;

namespace LocalRedactStudio.Core;

/// <summary>
/// A sentence for the user, in English. The application finds the translation by <see cref="Format"/>, so the format
/// must be one of the constants in <see cref="Messages"/> or a text of a <see cref="Text.DetectionRule"/>.
/// </summary>
public sealed class Message(string format, params object[] arguments)
{
    public string Format => format;

    public IReadOnlyList<object> Arguments => arguments;

    public static implicit operator Message(string format) => new(format);

    public override string ToString() => string.Format(CultureInfo.InvariantCulture, format, arguments);
}
