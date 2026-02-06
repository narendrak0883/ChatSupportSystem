using ChatSupport.Core.DTOs;
using ChatSupport.Core.Entities;
using ChatSupport.Core.Enums;

namespace ChatSupport.Core.Interfaces
{
    public interface IShiftService
    {
        Team GetCurrentTeam();
        Team GetTeamByType(TeamType teamType);
        Team GetOverflowTeam();
        bool IsOnShift(TeamType teamType);
        Task<ShiftStatusResponse> GetShiftStatusAsync();
        Task HandleShiftTransitionAsync();
        TimeOnly GetCurrentTime();
    }
}
