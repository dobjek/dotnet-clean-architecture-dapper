using Application.Common.Errors;
using NanoMediator;

namespace Application.Abstractions.Messaging;

public interface IQuery<T> : IRequest<Result<T>>;
