using FluentValidation;
using MediatR;

namespace TalentoPlus.Application.Behaviors;

// Temporarily disabled - causing compatibility issues with MediatR 11.1.0
// TODO: Re-enable validation in future version
//public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
//    where TRequest : IRequest<TResponse>
//{
//    public Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
//    {
//        return next();
//    }
//}