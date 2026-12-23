using RestSharp;

namespace ConsolidatedFramework.Clients;

public static class RestApiClient
{
    public static Task<RestResponse<TResponse>> GetAsync<TResponse>(
        string baseUri,
        string endpoint)
    {
        return ExecuteAsync<TResponse>(baseUri, endpoint, Method.Get);
    }

    public static Task<RestResponse<TResponse>> PostAsync<TResponse>(
        string baseUri,
        string endpoint,
        object payload)
    {
        return ExecuteAsync<TResponse>(baseUri, endpoint, Method.Post, payload);
    }

    public static Task<RestResponse<TResponse>> PutAsync<TResponse>(
        string baseUri,
        string endpoint,
        object payload)
    {
        return ExecuteAsync<TResponse>(baseUri, endpoint, Method.Put, payload);
    }

    public static Task<RestResponse<TResponse>> PatchAsync<TResponse>(
        string baseUri,
        string endpoint,
        object payload)
    {
        return ExecuteAsync<TResponse>(baseUri, endpoint, Method.Patch, payload);
    }

    public static Task<RestResponse<TResponse>> DeleteAsync<TResponse>(
        string baseUri,
        string endpoint,
        object? payload = null)
    {
        return ExecuteAsync<TResponse>(baseUri, endpoint, Method.Delete, payload);
    }

    private static async Task<RestResponse<TResponse>> ExecuteAsync<TResponse>(
        string baseUri,
        string endpoint,
        Method method,
        object? payload = null)
    {
        using var restClient = new RestClient(baseUri);
        var request = new RestRequest(endpoint, method);

        if (payload is not null)
        {
            request.AddJsonBody(payload);
        }

        return await restClient.ExecuteAsync<TResponse>(request);
    }
}