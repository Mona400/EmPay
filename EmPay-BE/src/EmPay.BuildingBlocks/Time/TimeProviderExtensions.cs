namespace EmPay.BuildingBlocks.Time;

public static class TimeProviderExtensions
{
    public static DateOnly Today(this TimeProvider time) =>
        DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
}
