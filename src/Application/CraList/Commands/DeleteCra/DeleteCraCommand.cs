using MediatR;

namespace ERP.Application.CraList.Commands.DeleteCra;

public record DeleteCraCommand(int Id) : IRequest;