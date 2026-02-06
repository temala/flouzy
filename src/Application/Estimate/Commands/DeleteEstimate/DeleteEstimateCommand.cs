using MediatR;

namespace ERP.Application.Estimate.Commands.DeleteEstimate;
public record DeleteEstimateCommand(int Id) : IRequest;