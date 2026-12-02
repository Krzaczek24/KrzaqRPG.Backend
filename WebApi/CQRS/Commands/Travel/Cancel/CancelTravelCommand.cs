using Krzaq.MediatR.Interfaces;

namespace KrzaqRPG.Backend.WebApi.CQRS.Commands.Travel.Cancel;

public record class CancelTravelCommand : IRequest
{
    public required int TravelId { get; init; }
}
