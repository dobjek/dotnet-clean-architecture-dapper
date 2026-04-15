using Application.Common.Errors;
using NanoMediator;

namespace Application.Abstractions.Messaging;

public interface ICommand : IRequest<Result>;

public interface ICommand<T> : IRequest<Result<T>>;
