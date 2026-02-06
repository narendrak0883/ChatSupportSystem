using ChatSupport.Core.DTOs;
using ChatSupport.Core.Entities;
using ChatSupport.Core.Enums;
using ChatSupport.Core.Interfaces;

namespace ChatSupport.Infrastructure.Services
{
    public class ShiftService : IShiftService
    {
        private readonly IDataStore _dataStore;
        private readonly ITimeProvider _timeProvider;
        private TeamType? _previousTeamType;

        public ShiftService(IDataStore dataStore, ITimeProvider timeProvider)
        {
            _dataStore = dataStore;
            _timeProvider = timeProvider;
        }

        public TimeOnly GetCurrentTime()
        {
            return _timeProvider.GetCurrentTime();
        }

        public Team GetCurrentTeam()
        {
            var currentTime = GetCurrentTime();

            var teamA = _dataStore.GetTeam(TeamType.TeamA);
            var teamB = _dataStore.GetTeam(TeamType.TeamB);
            var teamC = _dataStore.GetTeam(TeamType.TeamC);

            if (teamA != null && teamA.IsOnShift(currentTime))
                return teamA;

            if (teamB != null && teamB.IsOnShift(currentTime))
                return teamB;

            if (teamC != null && teamC.IsOnShift(currentTime))
                return teamC;

            return teamB ?? teamA!;
        }

        public Team GetTeamByType(TeamType teamType)
        {
            return _dataStore.GetTeam(teamType)!;
        }

        public Team GetOverflowTeam()
        {
            return _dataStore.GetTeam(TeamType.Overflow)!;
        }

        public bool IsOnShift(TeamType teamType)
        {
            var team = _dataStore.GetTeam(teamType);
            if (team == null) return false;

            if (team.IsOverflowTeam) return false;

            return team.IsOnShift(GetCurrentTime());
        }

        public async Task<ShiftStatusResponse> GetShiftStatusAsync()
        {
            var currentTeam = GetCurrentTeam();
            var currentTime = GetCurrentTime();
            var nextTeam = GetNextTeam(currentTeam.TeamType);
            var timeUntilChange = CalculateTimeUntilShiftChange(currentTeam, currentTime);

            var speedLabel = _timeProvider.IsSimulatedMode
                ? $"1 min = {_timeProvider.SimulationSpeed} min (x{_timeProvider.SimulationSpeed})"
                : "Real-time";

            return await Task.FromResult(new ShiftStatusResponse
            {
                CurrentTeam = currentTeam.Name,
                ShiftStart = currentTeam.ShiftStart.ToString("HH:mm"),
                ShiftEnd = currentTeam.ShiftEnd.ToString("HH:mm"),
                CurrentTime = currentTime.ToString("HH:mm:ss"),
                NextTeam = nextTeam.Name,
                TimeUntilShiftChange = timeUntilChange,
                IsSimulatedTime = _timeProvider.IsSimulatedMode,
                SimulationSpeedLabel = speedLabel,
                RealTime = TimeOnly.FromDateTime(DateTime.Now).ToString("HH:mm:ss")
            });
        }

        public async Task HandleShiftTransitionAsync()
        {
            var currentTeam = GetCurrentTeam();

            if (_previousTeamType.HasValue && _previousTeamType.Value != currentTeam.TeamType)
            {
                var previousTeam = _dataStore.GetTeam(_previousTeamType.Value);
                if (previousTeam != null)
                {
                    ClearTeamState(previousTeam);
                }
                ClearTeamState(currentTeam);
            }

            _previousTeamType = currentTeam.TeamType;
            await Task.CompletedTask;
        }

        private void ClearTeamState(Team team)
        {
            var agentIds = team.Agents.Select(a => a.Id).ToList();

            var sessionsToComplete = _dataStore.GetAllSessions()
                .Where(s => s.AssignedAgentId.HasValue &&
                            agentIds.Contains(s.AssignedAgentId.Value) &&
                            (s.Status == SessionStatus.Active || s.Status == SessionStatus.Queued))
                .ToList();

            foreach (var session in sessionsToComplete)
            {
                session.Status = SessionStatus.Completed;
                session.AssignedAgentId = null;
                _dataStore.UpdateSession(session);
            }

            var agents = team.Agents.ToList();
            foreach (var agent in agents)
            {
                agent.CurrentChatCount = 0;
                agent.IsShiftEnding = false;
                agent.LastAssignmentOrder = 0;
                _dataStore.UpdateAgent(agent);
            }
        }

        private Team GetNextTeam(TeamType currentTeamType)
        {
            var nextType = currentTeamType switch
            {
                TeamType.TeamA => TeamType.TeamB,
                TeamType.TeamB => TeamType.TeamC,
                TeamType.TeamC => TeamType.TeamA,
                _ => TeamType.TeamA
            };

            return _dataStore.GetTeam(nextType)!;
        }

        private string CalculateTimeUntilShiftChange(Team currentTeam, TimeOnly currentTime)
        {
            TimeOnly shiftEnd = currentTeam.ShiftEnd;
            TimeSpan difference;

            if (shiftEnd <= currentTime)
            {
                var endOfDay = new TimeOnly(23, 59, 59);
                var toMidnight = endOfDay.ToTimeSpan() - currentTime.ToTimeSpan() + TimeSpan.FromSeconds(1);
                var fromMidnight = shiftEnd.ToTimeSpan();
                difference = toMidnight + fromMidnight;
            }
            else
            {
                difference = shiftEnd.ToTimeSpan() - currentTime.ToTimeSpan();
            }

            return $"{(int)difference.TotalHours}h {difference.Minutes}m {difference.Seconds}s";
        }
    }
}
