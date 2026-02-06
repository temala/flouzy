using MediatR;

namespace ERP.Application.Clients.Commands.DeleteClient;

public record DeleteClientCommand(int Id) : IRequest;