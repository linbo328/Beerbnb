namespace Beerbnb.Notification.Infrastructure.Email;

internal sealed class EmailOptions
{
    public string FromEmail { get; init; } = string.Empty;

    public string FromName { get; init; } = string.Empty;

    public SmtpOptions Smtp { get; init; } = new();

    internal sealed class SmtpOptions
    {
        public string Host { get; init; } = string.Empty;

        public int Port { get; init; }

        public bool UseSsl { get; init; }
    }
}
