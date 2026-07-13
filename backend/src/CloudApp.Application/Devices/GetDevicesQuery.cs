using CloudApp.Domain;

namespace CloudApp.Application.Devices;

// CQRS query — in a real project this is an IRequest<T> handled by MediatR.
public record GetDevicesQuery();

public interface IGetDevicesHandler
{
    Task<IReadOnlyList<Device>> HandleAsync(GetDevicesQuery query, CancellationToken ct = default);
}
