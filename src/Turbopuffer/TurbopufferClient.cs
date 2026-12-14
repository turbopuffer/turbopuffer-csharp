using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Turbopuffer.Core;
using Turbopuffer.Exceptions;
using Turbopuffer.Models;
using Turbopuffer.Services;

namespace Turbopuffer;

/// <inheritdoc/>
public sealed class TurbopufferClient : ITurbopufferClient
{
    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string ApiKey
    {
        get { return this._options.ApiKey; }
        init { this._options.ApiKey = value; }
    }

    /// <inheritdoc/>
    public string? Region
    {
        get { return this._options.Region; }
        init { this._options.Region = value; }
    }

    /// <inheritdoc/>
    public string? DefaultNamespace
    {
        get { return this._options.DefaultNamespace; }
        init { this._options.DefaultNamespace = value; }
    }

    /// <inheritdoc/>
    public bool Compression
    {
        get { return this._options.Compression; }
        init { this._options.Compression = value; }
    }

    /// <inheritdoc/>
    public bool? Telemetry
    {
        get { return this._options.Telemetry; }
        init { this._options.Telemetry = value; }
    }

    readonly Lazy<ITurbopufferClientWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ITurbopufferClientWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    /// <inheritdoc/>
    public ITurbopufferClient WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new TurbopufferClient(modifier(this._options));
    }

    /// <inheritdoc/>
    public INamespaceService Namespace(string @namespace)
    {
        return new NamespaceService(
            this.WithOptions(options => options with { DefaultNamespace = @namespace })
        );
    }

    /// <inheritdoc/>
    public async Task<ClientNamespacesPage> Namespaces(
        ClientNamespacesParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Namespaces1(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    public void Dispose() => this.HttpClient.Dispose();

    public TurbopufferClient()
    {
        _options = new();

        _withRawResponse = new(() => new TurbopufferClientWithRawResponse(this._options));
    }

    public TurbopufferClient(ClientOptions options)
        : this()
    {
        _options = options;
    }
}

/// <inheritdoc/>
public sealed class TurbopufferClientWithRawResponse : ITurbopufferClientWithRawResponse
{
#if NET
    static readonly Random Random = Random.Shared;
#else
    static readonly ThreadLocal<Random> _threadLocalRandom = new(() => new Random());

    static Random Random
    {
        get { return _threadLocalRandom.Value!; }
    }
#endif

    internal static HttpMethod PatchMethod = new("PATCH");

    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string ApiKey
    {
        get { return this._options.ApiKey; }
        init { this._options.ApiKey = value; }
    }

    /// <inheritdoc/>
    public string? Region
    {
        get { return this._options.Region; }
        init { this._options.Region = value; }
    }

    /// <inheritdoc/>
    public string? DefaultNamespace
    {
        get { return this._options.DefaultNamespace; }
        init { this._options.DefaultNamespace = value; }
    }

    /// <inheritdoc/>
    public bool Compression
    {
        get { return this._options.Compression; }
        init { this._options.Compression = value; }
    }

    /// <inheritdoc/>
    public bool? Telemetry
    {
        get { return this._options.Telemetry; }
        init { this._options.Telemetry = value; }
    }

    /// <inheritdoc/>
    public ITurbopufferClientWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new TurbopufferClientWithRawResponse(modifier(this._options));
    }

    /// <inheritdoc/>
    public INamespaceServiceWithRawResponse Namespace(string @namespace)
    {
        return new NamespaceServiceWithRawResponse(
            this.WithOptions(options => options with { DefaultNamespace = @namespace })
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ClientNamespacesPage>> Namespaces1(
        ClientNamespacesParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<ClientNamespacesParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<ClientNamespacesPageResponse>(token)
                    .ConfigureAwait(false);
                if (this.ResponseValidation)
                {
                    page.Validate();
                }
                return new ClientNamespacesPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Execute<T>(
        HttpRequest<T> request,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        var observation = RequestObservation.Start(
            this._options,
            request.Method,
            request.Params,
            cancellationToken
        );
        var response = this.ExecuteWithRetries(request, observation, cancellationToken);
        return observation == null ? response : observation.Track(response);
    }

    async Task<HttpResponse> ExecuteWithRetries<T>(
        HttpRequest<T> request,
        RequestObservation? observation,
        CancellationToken cancellationToken
    )
        where T : ParamsBase
    {
        var maxRetries = this.MaxRetries ?? ClientOptions.DefaultMaxRetries;
        var retries = 0;
        while (true)
        {
            HttpResponse? response = null;
            try
            {
                response = await ExecuteOnce(request, retries, observation, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                observation?.AttemptFailed(e);
                if (++retries > maxRetries || !ShouldRetry(e, cancellationToken))
                {
                    throw;
                }
            }

            if (response != null && (++retries > maxRetries || !ShouldRetry(response)))
            {
                response = await RespondAsync
                    .MaybePoll(response, request.Params.Url(this._options), this, cancellationToken)
                    .ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                try
                {
                    throw TurbopufferExceptionFactory.CreateApiException(
                        response.StatusCode,
                        await response.ReadAsString(cancellationToken).ConfigureAwait(false)
                    );
                }
                catch (HttpRequestException e)
                {
                    throw new TurbopufferIOException("I/O Exception", e);
                }
                finally
                {
                    response.Dispose();
                }
            }

            var backoff = ComputeRetryBackoff(retries, response);
            response?.Dispose();
            await Task.Delay(backoff, cancellationToken).ConfigureAwait(false);
        }
    }

    async Task<HttpResponse> ExecuteOnce<T>(
        HttpRequest<T> request,
        int retryCount,
        RequestObservation? observation,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        observation?.StartAttempt(retryCount);
        using HttpRequestMessage requestMessage = new(
            request.Method,
            request.Params.Url(this._options)
        )
        {
            Content = RequestObservation.Serialize(observation, request.Params),
        };
        request.Params.AddHeadersToRequest(requestMessage, this._options);
        RespondAsync.PrepareRequest(requestMessage);
        if (!requestMessage.Headers.Contains("x-stainless-retry-count"))
        {
            requestMessage.Headers.Add("x-stainless-retry-count", retryCount.ToString());
        }
        // Telemetry reports compression between these marks, which are equal without it.
        var compressBegin = Timings.Now();
        var compressEnd = compressBegin;
        if (this._options.Compression)
        {
            // Gzip-compress the request body so it is uploaded compressed.
            if (requestMessage.Content != null)
            {
                requestMessage.Content = await GzipContent
                    .Compress(requestMessage.Content)
                    .ConfigureAwait(false);
                compressEnd = Timings.Now();
            }
        }
        else if (!requestMessage.Headers.Contains("Accept-Encoding"))
        {
            // When compression is disabled, set Accept-Encoding to identity to prevent
            // the server from returning compressed responses.
            requestMessage.Headers.Add("Accept-Encoding", "identity");
        }
        if (observation != null)
        {
            observation.Timings.Extra["compress_begin"] = compressBegin;
            observation.Timings.Extra["compress_end"] = compressEnd;
        }
        using CancellationTokenSource timeoutCts = new(
            this.Timeout ?? ClientOptions.DefaultTimeout
        );
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            timeoutCts.Token,
            cancellationToken
        );
        observation?.BeforeSend(requestMessage);
        HttpResponseMessage responseMessage;
        try
        {
            responseMessage = await this
                .HttpClient.SendAsync(
                    requestMessage,
                    HttpCompletionOption.ResponseHeadersRead,
                    cts.Token
                )
                .ConfigureAwait(false);
        }
        catch (HttpRequestException e)
        {
            throw new TurbopufferIOException("I/O exception", e);
        }
        observation?.Responded(responseMessage);
        return new()
        {
            RawMessage = responseMessage,
            CancellationToken = cts.Token,
            Observation = observation,
        };
    }

    static TimeSpan ComputeRetryBackoff(int retries, HttpResponse? response)
    {
        TimeSpan? apiBackoff = ParseRetryAfterMsHeader(response) ?? ParseRetryAfterHeader(response);
        if (
            apiBackoff != null
            && apiBackoff > TimeSpan.Zero
            && apiBackoff < TimeSpan.FromMinutes(1)
        )
        {
            // If the API asks us to wait a certain amount of time (and it's a reasonable amount), then just
            // do what it says.
            return (TimeSpan)apiBackoff;
        }

        // Apply exponential backoff, but not more than the max.
        var backoffSeconds = Math.Min(0.25 * Math.Pow(2.0, retries - 1), 8.0);
        var jitter = 1.0 - 0.25 * Random.NextDouble();
        return TimeSpan.FromSeconds(backoffSeconds * jitter);
    }

    static TimeSpan? ParseRetryAfterMsHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After-Ms", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (float.TryParse(headerValue, out var retryAfterMs))
        {
            return TimeSpan.FromMilliseconds(retryAfterMs);
        }

        return null;
    }

    static TimeSpan? ParseRetryAfterHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (float.TryParse(headerValue, out var retryAfterSeconds))
        {
            return TimeSpan.FromSeconds(retryAfterSeconds);
        }
        else if (DateTimeOffset.TryParse(headerValue, out var retryAfterDate))
        {
            return retryAfterDate - DateTimeOffset.Now;
        }

        return null;
    }

    static bool ShouldRetry(HttpResponse response)
    {
        if (
            response.TryGetHeaderValues("X-Should-Retry", out var headerValues)
            && bool.TryParse(Enumerable.FirstOrDefault(headerValues), out var shouldRetry)
        )
        {
            // If the server explicitly says whether to retry, then we obey.
            return shouldRetry;
        }

        return (int)response.StatusCode switch
        {
            // Retry on request timeouts
            408
            or
            // Retry on lock timeouts
            409
            or
            // Retry on rate limits
            429
            or
            // Retry internal errors
            >= 500 => true,
            _ => false,
        };
    }

    static bool ShouldRetry(Exception e, CancellationToken cancellationToken)
    {
        if (e is OperationCanceledException)
        {
            // A request that hits the client's timeout is cancelled through its own token source.
            // Retry it like other SDKs retry timeouts, but not when the caller cancelled.
            return !cancellationToken.IsCancellationRequested;
        }

        return e is IOException || e is TurbopufferIOException;
    }

    public void Dispose() => this.HttpClient.Dispose();

    public TurbopufferClientWithRawResponse()
    {
        _options = new();
    }

    public TurbopufferClientWithRawResponse(ClientOptions options)
        : this()
    {
        _options = ClientTelemetry.Install(options);
    }
}
