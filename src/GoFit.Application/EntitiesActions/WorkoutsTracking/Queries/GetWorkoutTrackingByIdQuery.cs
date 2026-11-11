using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.Interfaces.Services;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using MediatR;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;

public record GetWorkoutTrackingByIdQuery(Guid Id)
    : IRequest<Result<WorkoutTrackingDto?>>, IRequireActor
{ }

public class GetWorkoutTrackingByIdQueryHandler : IRequestHandler<GetWorkoutTrackingByIdQuery, Result<WorkoutTrackingDto?>>
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public GetWorkoutTrackingByIdQueryHandler(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<WorkoutTrackingDto?>> Handle(GetWorkoutTrackingByIdQuery request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        WorkoutTracking? workoutTracking = await _workoutTrackingRepository.GetWithSetsAsync(request.Id);

        if (workoutTracking is null)
            return default;

        if (workoutTracking.AthleteId != athleteId)
            return default;

        return WorkoutTrackingDtoMapper.ToDto(workoutTracking);
    }
}
