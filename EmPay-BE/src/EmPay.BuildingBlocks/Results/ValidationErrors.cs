namespace EmPay.BuildingBlocks.Results;

public sealed class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = new(StringComparer.OrdinalIgnoreCase);

    public bool Any => _errors.Count > 0;

    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var messages))
        {
            messages = [];
            _errors[field] = messages;
        }

        messages.Add(message);
    }

    public Error? ToError() =>
        Any ? Error.Validation(_errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray())) : null;
}
