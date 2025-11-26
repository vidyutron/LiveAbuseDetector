namespace LiveAbuseDetector.Domain
{
    public interface IAbuseFilter
    {
        string Filter(string message);
    }
}
