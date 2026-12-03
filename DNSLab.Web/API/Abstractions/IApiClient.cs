using DNSLab.Web.API.Common.Result;

namespace DNSLab.Web.API.Abstractions;

public interface IApiClient
{
    Task<Result<TResponse>> GetAsync<TRequest, TResponse>(
       string endpoint,
       TRequest? request = default,
       ApiRequestOptions? options = null,
       CancellationToken cancellationToken = default);

    Task<Result<TResponse>> GetAsync<TResponse>(
        string endpoint,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result> GetAsync<TRequest>(
        string endpoint,
        TRequest? request = default,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result> GetAsync(
        string endpoint,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);


    Task<Result<TResponse>> PostAsync<TRequest, TResponse>(
        string endpoint,
        TRequest request,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result> PostAsync<TRequest>(
        string endpoint,
        TRequest request,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result<TResponse>> PutAsync<TRequest, TResponse>(
        string endpoint,
        TRequest request,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result> PutAsync<TRequest>(
        string endpoint,
        TRequest request,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result<TResponse>> PutAsync<TResponse>(
        string endpoint,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync<TRequest>(
        string endpoint,
        TRequest? request = default,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(
        string endpoint,
        ApiRequestOptions? options = null,
        CancellationToken cancellationToken = default);
}