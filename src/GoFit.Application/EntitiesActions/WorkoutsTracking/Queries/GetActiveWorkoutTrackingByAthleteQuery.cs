using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces.Services;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;

public record GetActiveWorkoutTrackingByAthleteQuery
    : IRequest<Result<WorkoutTrackingDto?>>, IRequireActor
{ }

public class GetActiveWorkoutTrackingByAthleteQueryHandler : IRequestHandler<GetActiveWorkoutTrackingByAthleteQuery, Result<WorkoutTrackingDto?>>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public GetActiveWorkoutTrackingByAthleteQueryHandler(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<WorkoutTrackingDto?>> Handle(GetActiveWorkoutTrackingByAthleteQuery request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        WorkoutTracking? workoutTracking = await _workoutTrackingRepository.GetActiveByAthleteIdAsync(athleteId.Value);

        if (workoutTracking is null)
            return default;

        return WorkoutTrackingDtoMapper.ToDto(workoutTracking);
    }
}
