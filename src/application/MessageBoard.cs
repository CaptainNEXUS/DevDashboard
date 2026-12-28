namespace Application;

/// <summary>What the window has to tell: the lasting notices, then what is wrong with the last style read.</summary>
public sealed class MessageBoard
{
    private readonly List<string> notices = [];
    private IReadOnlyList<string> styleMessages = [];

    public IEnumerable<string> Messages => notices.Concat(styleMessages);

    public void AddNotice(string message) => notices.Add(message);

    public void ReplaceStyleMessages(IReadOnlyList<string> messages) => styleMessages = messages;
}
