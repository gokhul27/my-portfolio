namespace Portfolio.Application.Common.Messaging;

public interface IRequest<TResponse>;

public interface IRequest : IRequest<Unit>;
