namespace ChatSupport.Core.Interfaces
{
    public interface ISessionMonitorService
    {
        Task MonitorSessionsAsync();
        Task MarkSessionInactiveAsync(Guid sessionId);
        Task CloseShiftEndingSessionsAsync();
    }
}
