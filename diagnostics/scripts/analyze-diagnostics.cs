#:property TargetFramework=net10.0

using System.Globalization;
using System.Text.Json;

var options = Options.Parse(args);
if (options.ShowHelp)
{
    Options.PrintUsage();
    return 0;
}

var records = await LogAnalyzer.ReadAsync(options.LogPath);
var filtered = records
    .Where(record => record.RecordedAt >= options.From && record.RecordedAt <= options.To)
    .ToList();

var related = filtered
    .Where(record =>
        record.Event is "SubagentStart" or "SubagentStop" or "PostToolUse" &&
        (string.IsNullOrWhiteSpace(options.Marker)
            || record.ContainsText(options.Marker)
            || record.AgentType == options.AgentType
            || record.AgentId == options.AgentId))
    .ToList();

if (!string.IsNullOrWhiteSpace(options.SessionId))
{
    related = related.Where(record => string.Equals(record.SessionId, options.SessionId, StringComparison.Ordinal)).ToList();
}

if (!string.IsNullOrWhiteSpace(options.AgentType))
{
    related = related.Where(record => string.Equals(record.AgentType, options.AgentType, StringComparison.Ordinal)).ToList();
}

if (!string.IsNullOrWhiteSpace(options.AgentId))
{
    related = related.Where(record => string.Equals(record.AgentId, options.AgentId, StringComparison.Ordinal)).ToList();
}

if (!string.IsNullOrWhiteSpace(options.ToolName))
{
    related = related.Where(record => string.Equals(record.ToolName, options.ToolName, StringComparison.Ordinal)).ToList();
}

var expectedModel = Expectations.ResolveExpectedModel(options.Marker, options.AgentType);
if (!string.IsNullOrWhiteSpace(options.ExpectedModel))
{
    expectedModel = options.ExpectedModel;
}
var parentModel = options.ParentModel;

Console.WriteLine("# Diagnostics Extract");
Console.WriteLine();
Console.WriteLine($"- Log: `{options.LogPath}`");
Console.WriteLine($"- From: `{options.From:O}`");
Console.WriteLine($"- To: `{options.To:O}`");
Console.WriteLine($"- Marker: `{options.Marker ?? "-"}`");
Console.WriteLine($"- Agent type filter: `{options.AgentType ?? "-"}`");
Console.WriteLine($"- Agent id filter: `{options.AgentId ?? "-"}`");
Console.WriteLine($"- Tool name filter: `{options.ToolName ?? "-"}`");
Console.WriteLine($"- Expected configured model: `{expectedModel ?? "unknown"}`");
Console.WriteLine($"- Expected parent model: `{parentModel ?? "unknown"}`");
Console.WriteLine($"- Matched records: `{related.Count}`");
Console.WriteLine();

Console.WriteLine("| Event | Recorded at | Turn id | Agent type | Agent id | Hook model | Tool name | Command preview | Duration ms | Marker preview | agent_transcript_path key | last_assistant_message key | Classification |");
Console.WriteLine("| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |");

foreach (var record in related)
{
    var classification = Classification.Classify(record.Model, expectedModel, parentModel);
    Console.WriteLine($"| {Escape(record.Event)} | {record.RecordedAt:O} | {Escape(record.TurnId)} | {Escape(record.AgentType)} | {Escape(record.AgentId)} | {Escape(record.Model)} | {Escape(record.ToolName)} | {Escape(record.CommandPreview())} | {Escape(record.DurationMs?.ToString(CultureInfo.InvariantCulture))} | {Escape(record.MarkerPreview(options.Marker))} | {YesNo(record.RawPayloadKeys.Contains("agent_transcript_path"))} | {YesNo(record.RawPayloadKeys.Contains("last_assistant_message"))} | {classification} |");
}

return 0;

static string Escape(string? value)
{
    return string.IsNullOrWhiteSpace(value) ? "-" : value.Replace("|", "\\|").Replace("\r", " ").Replace("\n", " ");
}

static string YesNo(bool value) => value ? "Yes" : "No";

internal sealed record Options(
    string LogPath,
    DateTimeOffset From,
    DateTimeOffset To,
    string? Marker,
    string? AgentType,
    string? AgentId,
    string? SessionId,
    string? ToolName,
    string? ExpectedModel,
    string? ParentModel,
    bool ShowHelp)
{
    public static Options Parse(string[] args)
    {
        string? logPath = null;
        DateTimeOffset? from = null;
        DateTimeOffset? to = null;
        string? marker = null;
        string? agentType = null;
        string? agentId = null;
        string? sessionId = null;
        string? toolName = null;
        string? expectedModel = null;
        string? parentModel = null;
        var showHelp = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--help":
                case "-h":
                    showHelp = true;
                    break;
                case "--log":
                    logPath = RequireValue(args, ref i, "--log");
                    break;
                case "--from":
                    from = DateTimeOffset.Parse(RequireValue(args, ref i, "--from"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
                    break;
                case "--to":
                    to = DateTimeOffset.Parse(RequireValue(args, ref i, "--to"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
                    break;
                case "--marker":
                    marker = RequireValue(args, ref i, "--marker");
                    break;
                case "--agent-type":
                    agentType = RequireValue(args, ref i, "--agent-type");
                    break;
                case "--agent-id":
                    agentId = RequireValue(args, ref i, "--agent-id");
                    break;
                case "--session-id":
                    sessionId = RequireValue(args, ref i, "--session-id");
                    break;
                case "--tool-name":
                    toolName = RequireValue(args, ref i, "--tool-name");
                    break;
                case "--expected-model":
                    expectedModel = RequireValue(args, ref i, "--expected-model");
                    break;
                case "--parent-model":
                    parentModel = RequireValue(args, ref i, "--parent-model");
                    break;
                default:
                    throw new ArgumentException($"Unknown option: {args[i]}");
            }
        }

        if (showHelp)
        {
            return new Options("", DateTimeOffset.MinValue, DateTimeOffset.MaxValue, null, null, null, null, null, null, null, true);
        }

        if (string.IsNullOrWhiteSpace(logPath))
        {
            logPath = ResolveDefaultLogPath();
        }

        return new Options(
            logPath,
            from ?? DateTimeOffset.MinValue,
            to ?? DateTimeOffset.MaxValue,
            marker,
            agentType,
            agentId,
            sessionId,
            toolName,
            expectedModel,
            parentModel,
            false);
    }

    public static void PrintUsage()
    {
        Console.WriteLine("""
Usage:
  dotnet run --file diagnostics/scripts/analyze-diagnostics.cs -- --log <path> --from <datetime> --to <datetime> --marker <text>

Options:
  --log <path>         Input JSONL log path. Omit to resolve today's dated log.
  --from <datetime>    Inclusive start time in ISO-8601.
  --to <datetime>      Inclusive end time in ISO-8601.
  --marker <text>      Marker text to search in previews.
  --agent-type <name>  Optional agent type filter.
  --agent-id <id>      Optional agent id filter.
  --session-id <id>    Optional session id filter.
  --tool-name <name>   Optional tool name filter.
  --expected-model <id>
                       Override expected configured model for classification.
  --parent-model <id>  Optional expected parent model for classification.
""");
    }

    private static string RequireValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"Missing value for {option}");
        }

        return args[++index];
    }

    private static string ResolveDefaultLogPath()
    {
        var codexHome = Environment.GetEnvironmentVariable("CODEX_HOME");
        if (string.IsNullOrWhiteSpace(codexHome))
        {
            codexHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".codex");
        }

        var logsDir = Path.Combine(codexHome, "logs");
        var todayName = $"agent-usage-{DateTimeOffset.Now:yyyy-MM-dd}.jsonl";
        var todayPath = Path.Combine(logsDir, todayName);
        if (File.Exists(todayPath))
        {
            return todayPath;
        }

        var latest = Directory
            .EnumerateFiles(logsDir, "agent-usage-*.jsonl")
            .OrderByDescending(path => path, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();

        if (latest is null)
        {
            throw new FileNotFoundException("No dated agent usage log was found.", logsDir);
        }

        return latest;
    }
}

internal sealed class LogRecord
{
    public required DateTimeOffset RecordedAt { get; init; }
    public required string Event { get; init; }
    public string? SessionId { get; init; }
    public string? TurnId { get; init; }
    public string? AgentId { get; init; }
    public string? AgentType { get; init; }
    public string? Model { get; init; }
    public long? DurationMs { get; init; }
    public string? ToolName { get; init; }
    public string? Command { get; init; }
    public string? ToolResponsePreview { get; init; }
    public IReadOnlyList<string> RawPayloadKeys { get; init; } = [];

    public bool ContainsText(string marker)
    {
        return (!string.IsNullOrWhiteSpace(ToolResponsePreview) && ToolResponsePreview.Contains(marker, StringComparison.Ordinal))
            || (!string.IsNullOrWhiteSpace(AgentType) && AgentType.Contains(marker, StringComparison.Ordinal))
            || (!string.IsNullOrWhiteSpace(AgentId) && AgentId.Contains(marker, StringComparison.Ordinal));
    }

    public string CommandPreview()
    {
        if (string.IsNullOrWhiteSpace(Command))
        {
            return "-";
        }

        return Command.Length <= 80 ? Command : Command[..80];
    }

    public string MarkerPreview(string? marker)
    {
        if (string.IsNullOrWhiteSpace(ToolResponsePreview))
        {
            return "-";
        }

        if (string.IsNullOrWhiteSpace(marker))
        {
            return ToolResponsePreview.Length <= 80 ? ToolResponsePreview : ToolResponsePreview[..80];
        }

        var index = ToolResponsePreview.IndexOf(marker, StringComparison.Ordinal);
        if (index < 0)
        {
            return "-";
        }

        var start = Math.Max(0, index - 20);
        var length = Math.Min(120, ToolResponsePreview.Length - start);
        return ToolResponsePreview.Substring(start, length);
    }
}

internal static class LogAnalyzer
{
    public static async Task<List<LogRecord>> ReadAsync(string path)
    {
        var result = new List<LogRecord>();
        using var reader = new StreamReader(path);
        while (await reader.ReadLineAsync() is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            using var document = JsonDocument.Parse(line);
            var root = document.RootElement;
            result.Add(new LogRecord
            {
                RecordedAt = DateTimeOffset.Parse(root.GetProperty("recorded_at").GetString()!, CultureInfo.InvariantCulture),
                Event = root.GetProperty("event").GetString() ?? "Unknown",
                SessionId = GetOptionalString(root, "session_id"),
                TurnId = GetOptionalString(root, "turn_id"),
                AgentId = GetOptionalString(root, "agent_id"),
                AgentType = GetOptionalString(root, "agent_type"),
                Model = GetOptionalString(root, "model"),
                DurationMs = GetOptionalInt64(root, "duration_ms"),
                ToolName = GetOptionalString(root, "tool_name"),
                Command = GetOptionalString(root, "command"),
                ToolResponsePreview = GetOptionalString(root, "tool_response_preview"),
                RawPayloadKeys = GetStringArray(root, "raw_payload_keys")
            });
        }

        return result;
    }

    private static string? GetOptionalString(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static long? GetOptionalInt64(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt64() : null;

    private static IReadOnlyList<string> GetStringArray(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return value.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString() ?? string.Empty)
            .ToList();
    }
}

internal static class Expectations
{
    public static string? ResolveExpectedModel(string? marker, string? agentType)
    {
        if (!string.IsNullOrWhiteSpace(marker))
        {
            if (marker.Contains("MINI", StringComparison.Ordinal))
            {
                return "gpt-5.4-mini";
            }

            if (marker.Contains("STANDARD", StringComparison.Ordinal))
            {
                return "gpt-5.4";
            }

            if (marker.Contains("PARENT", StringComparison.Ordinal))
            {
                return "gpt-5.5";
            }
        }

        return agentType switch
        {
            "slice-prep" => "gpt-5.4",
            "slice-impl" => "gpt-5.4",
            _ => null
        };
    }
}

internal static class Classification
{
    public static string Classify(string? hookModel, string? expectedModel, string? parentModel)
    {
        if (!string.IsNullOrWhiteSpace(hookModel) && !string.IsNullOrWhiteSpace(expectedModel) && string.Equals(hookModel, expectedModel, StringComparison.Ordinal))
        {
            return "hook_model_matches_expected";
        }

        if (!string.IsNullOrWhiteSpace(hookModel) && !string.IsNullOrWhiteSpace(parentModel) && string.Equals(hookModel, parentModel, StringComparison.Ordinal))
        {
            return "hook_model_matches_parent";
        }

        return "unknown";
    }
}
