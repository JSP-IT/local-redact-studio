namespace LocalRedactStudio.Core;

/// <summary>A problem to show to the user. The message is complete and contains no file content.</summary>
public sealed class RedactionException(Message message, Exception? innerException = null)
    : Exception(message.ToString(), innerException)
{
    /// <summary>The message with its parts, so that it can be shown in another language.</summary>
    public Message Text => message;
}
