using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses types are marked experimental by the SDK.

/// <summary>
/// Token usage and estimated USD cost for one response, using standard OpenAI rates.
/// Excludes Batch/Flex/Fast pricing, regional premiums, tools, storage, and taxes.
/// Missing cache-write lifetime details use the default 30-minute request setting.
/// Targets the OpenAI .NET SDK 2.14.0 API and .NET 8 or later.
/// </summary>
public sealed class Tokens {
    public int InputTokens { get; init; }       // Includes cached reads and cache writes.
    public int CachedTokens { get; init; }      // Input read from the cache.
    public int CacheWriteTokens { get; init; }  // Input newly written to the cache.
    public int OutputTokens { get; init; }      // Includes reasoning.
    public int ReasoningTokens { get; init; }   // A subset of OutputTokens.
    public decimal TotalCostUsd { get; init; }

    // Restore saved counts and cost when reading existing JSON logs.
    public Tokens() { }

    public Tokens(ResponseResult responseResult) {
        ArgumentNullException.ThrowIfNull(responseResult);

        var usage = responseResult.Usage
            ?? throw new ArgumentException("The response has no usage data.", nameof(responseResult));
        var inputDetails = usage.InputTokenDetails
            ?? throw new ArgumentException("The response has no input usage details.", nameof(responseResult));

        // A missing tier is treated as standard; other explicit tiers need their own prices.
        if (responseResult.ServiceTier is { } tier && tier != ResponseServiceTier.Default)
            throw new NotSupportedException($"Pricing for service tier '{tier}' is not configured.");

        InputTokens = usage.InputTokenCount;
        CachedTokens = inputDetails.CachedTokenCount;
        CacheWriteTokens = inputDetails.CacheWriteTokenCount;
        OutputTokens = usage.OutputTokenCount;
        ReasoningTokens = usage.OutputTokenDetails?.ReasoningTokenCount ?? 0;

        if (InputTokens < 0 || CachedTokens < 0 || CacheWriteTokens < 0 ||
            OutputTokens < 0 || ReasoningTokens < 0 || ReasoningTokens > OutputTokens ||
            (long)CachedTokens + CacheWriteTokens > InputTokens)
            throw new ArgumentException("The response contains inconsistent token counts.", nameof(responseResult));

        var prices = GetPrices(responseResult.Model);
        var (writes30m, writes12h) = GetCacheWrites(inputDetails);

        if (prices.LongContextThreshold is int threshold && InputTokens > threshold) {
            prices.Input *= 2m;
            prices.Cached *= 2m;
            prices.Output *= 1.5m;
        }

        int ordinaryInputTokens = InputTokens - CachedTokens - CacheWriteTokens;

        decimal inputCost = ordinaryInputTokens * prices.Input;
        decimal cachedCost = CachedTokens * prices.Cached;
        decimal cacheWriteCost = (writes30m * 1.25m + writes12h * 2.5m) * prices.Input;
        decimal outputCost = OutputTokens * prices.Output;

        // Rates are per million tokens. Reasoning is already included in outputCost.
        TotalCostUsd = (inputCost + cachedCost + cacheWriteCost + outputCost) / 1_000_000m;
    }

    private static (int Writes30m, int Writes12h) GetCacheWrites(ResponseInputTokenUsageDetails details) {
        if (details.CacheWriteTokenCount == 0)
            return (0, 0);

        // Read the lifetime breakdown when the response includes it.
        using var json = JsonDocument.Parse(ModelReaderWriter.Write(details).ToMemory());

        // VocabularyDesk's requests use the default 30-minute cache lifetime.
        // If requests later specify 12h or mixed lifetimes, this fallback must use that configuration.
        if (!json.RootElement.TryGetProperty("cache_write_tokens_details", out var writes)
            || writes.ValueKind == JsonValueKind.Null)
            return (details.CacheWriteTokenCount, 0);

        int writes30m = writes.GetProperty("ttl_30m_tokens").GetInt32();
        int writes12h = writes.GetProperty("ttl_12h_tokens").GetInt32();

        if (writes30m < 0 || writes12h < 0 || (long)writes30m + writes12h != details.CacheWriteTokenCount)
            throw new ArgumentException("Cache-write details do not match the reported total.");

        return (writes30m, writes12h);
    }

    // USD per 1,000,000 tokens, checked 2026-10-28. Update prices and model IDs here.
    // Sources: https://developers.openai.com/api/docs/pricing
    //          https://developers.openai.com/api/docs/models/<model-id>
    // Cache-write rules: https://developers.openai.com/api/docs/guides/prompt-caching
    // null means no long-context surcharge for that model.
    private static (decimal Input, decimal Cached, decimal Output, int? LongContextThreshold)
        GetPrices(string model) => model switch {
            // Model                                              Input    Cached    Output   Threshold
            "gpt-6-astra"                                     => (10.00m,  1.00m,   50.00m,  272_000),
            "gpt-6.1-sol"                                     => ( 2.00m,  0.10m,   10.00m,  272_000),
            "gpt-6.1-terra"                                   => ( 1.00m,  0.05m,    5.00m,  272_000),
            "gpt-6-luna"                                      => ( 0.10m,  0.01m,    0.50m,  272_000),
            "gpt-5.4" or "gpt-5.4-2026-03-05"                  => ( 2.50m,  0.25m,   15.00m,  272_000),
            "gpt-5.4-mini" or "gpt-5.4-mini-2026-03-17"        => ( 0.75m,  0.075m,   4.50m,  null),
            "gpt-5.4-nano" or "gpt-5.4-nano-2026-03-17"        => ( 0.20m,  0.02m,    1.25m,  null),
            "gpt-5-mini" or "gpt-5-mini-2025-08-07"            => ( 0.25m,  0.025m,   2.00m,  null),
            "gpt-5-nano" or "gpt-5-nano-2025-08-07"            => ( 0.05m,  0.005m,   0.40m,  null),
            _ => throw new NotSupportedException($"No token prices configured for model '{model}'.")
        };
}

#pragma warning restore OPENAI001
