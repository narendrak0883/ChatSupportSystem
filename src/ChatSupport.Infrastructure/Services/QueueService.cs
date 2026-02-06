using ChatSupport.Core.DTOs;
using ChatSupport.Core.Entities;
using ChatSupport.Core.Enums;
using ChatSupport.Core.Interfaces;

namespace ChatSupport.Infrastructure.Services
{
    public class QueueService : IQueueService
    {
        private readonly IDataStore _dataStore;
        private readonly IShiftService _shiftService;
        private readonly IAgentCoordinatorService _agentCoordinator;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public QueueService(
            IDataStore dataStore,
            IShiftService shiftService,
            IAgentCoordinatorService agentCoordinator)
        {
            _dataStore = dataStore;
            _shiftService = shiftService;
            _agentCoordinator = agentCoordinator;
        }

        public async Task<CreateSessionResponse> CreateSessionAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var currentTeam = _shiftService.GetCurrentTeam();
                var mainQueueLength = _dataStore.GetQueueLength(false);
                var overflowQueueLength = _dataStore.GetQueueLength(true);

                bool useOverflow = false;

                if (mainQueueLength >= currentTeam.MaxQueueLength)
                {
                    if (!_agentCoordinator.IsOverflowActive)
                    {
                        await _agentCoordinator.ActivateOverflowAsync();
                    }

                    if (_agentCoordinator.IsOverflowActive)
                    {
                        var overflowTeam = _shiftService.GetOverflowTeam();
                        if (overflowQueueLength >= overflowTeam.MaxQueueLength)
                        {
                            return new CreateSessionResponse
                            {
                                Success = false,
                                Message = "Queue is full. Both main and overflow queues are at capacity. Please try again later.",
                                SessionId = null,
                                QueuePosition = -1
                            };
                        }
                        useOverflow = true;
                    }
                    else
                    {
                        return new CreateSessionResponse
                        {
                            Success = false,
                            Message = "Queue is full. Please try again later.",
                            SessionId = null,
                            QueuePosition = -1
                        };
                    }
                }

                var session = new ChatSession
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    LastPollAt = DateTime.UtcNow,
                    Status = SessionStatus.Queued,
                    PollCount = 0,
                    MissedPollCount = 0,
                    IsFromOverflow = useOverflow
                };

                _dataStore.AddSession(session);
                _dataStore.EnqueueSession(session.Id, useOverflow);

                var queuePosition = _dataStore.GetQueuePosition(session.Id, useOverflow);

                return new CreateSessionResponse
                {
                    Success = true,
                    SessionId = session.Id,
                    Message = useOverflow ? "Session created and queued (overflow)." : "Session created and queued.",
                    QueuePosition = queuePosition
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<PollResponse?> PollSessionAsync(Guid sessionId)
        {
            var session = _dataStore.GetSession(sessionId);
            if (session == null)
            {
                return null;
            }

            session.LastPollAt = DateTime.UtcNow;
            session.PollCount++;
            session.MissedPollCount = 0;
            _dataStore.UpdateSession(session);

            var queuePosition = session.Status == SessionStatus.Queued
                ? _dataStore.GetQueuePosition(sessionId, session.IsFromOverflow)
                : 0;

            return await Task.FromResult(new PollResponse
            {
                SessionId = session.Id,
                Status = session.Status,
                AssignedAgentId = session.AssignedAgentId,
                QueuePosition = queuePosition
            });
        }

        public async Task<bool> EndSessionAsync(Guid sessionId)
        {
            await _semaphore.WaitAsync();
            try
            {
                var session = _dataStore.GetSession(sessionId);
                if (session == null)
                {
                    return false;
                }

                if (session.AssignedAgentId.HasValue)
                {
                    await _agentCoordinator.ReleaseAgentSlotAsync(session.AssignedAgentId.Value);
                }

                if (session.Status == SessionStatus.Queued)
                {
                    _dataStore.RemoveFromQueue(sessionId, session.IsFromOverflow);
                }

                session.Status = SessionStatus.Completed;
                _dataStore.UpdateSession(session);

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<QueueStatusResponse> GetQueueStatusAsync()
        {
            var currentTeam = _shiftService.GetCurrentTeam();
            var overflowTeam = _shiftService.GetOverflowTeam();

            var mainQueueLength = _dataStore.GetQueueLength(false);
            var overflowQueueLength = _dataStore.GetQueueLength(true);

            var totalCapacity = currentTeam.Capacity;
            var usedCapacity = currentTeam.CurrentLoad;

            if (_agentCoordinator.IsOverflowActive)
            {
                totalCapacity += overflowTeam.Capacity;
                usedCapacity += overflowTeam.CurrentLoad;
            }

            return await Task.FromResult(new QueueStatusResponse
            {
                CurrentQueueLength = mainQueueLength,
                MaxQueueLength = currentTeam.MaxQueueLength,
                ActiveTeam = currentTeam.Name,
                IsOverflowActive = _agentCoordinator.IsOverflowActive,
                TotalCapacity = totalCapacity,
                UsedCapacity = usedCapacity,
                AvailableCapacity = totalCapacity - usedCapacity,
                OverflowQueueLength = overflowQueueLength,
                OverflowMaxQueueLength = overflowTeam.MaxQueueLength
            });
        }

        public async Task<ChatSession?> GetSessionAsync(Guid sessionId)
        {
            return await Task.FromResult(_dataStore.GetSession(sessionId));
        }

        public async Task<int> GetQueuePositionAsync(Guid sessionId)
        {
            var session = _dataStore.GetSession(sessionId);
            if (session == null) return -1;

            return await Task.FromResult(_dataStore.GetQueuePosition(sessionId, session.IsFromOverflow));
        }

        public async Task<List<ChatSession>> GetQueuedSessionsAsync()
        {
            return await Task.FromResult(_dataStore.GetQueuedSessions().ToList());
        }

        public async Task<bool> DequeueSessionAsync(Guid sessionId)
        {
            var session = _dataStore.GetSession(sessionId);
            if (session == null) return false;

            return await Task.FromResult(_dataStore.RemoveFromQueue(sessionId, session.IsFromOverflow));
        }
    }
}
