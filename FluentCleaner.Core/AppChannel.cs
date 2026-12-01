namespace FluentCleaner;

// One switch for both editions. true = Insider build: Insider badge in the app, and every feature
// gated with AppChannel.IsInsider turns on. Remove a feature's check to ship it to everyone.
public static class AppChannel
{
    public const bool IsInsider = false;
}
