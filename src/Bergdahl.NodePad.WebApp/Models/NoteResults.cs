using System.Text.Json.Serialization;

namespace Bergdahl.NodePad.WebApp.Models;

public record Breadcrumb(string Name, string Path);

public record SearchHighlight(int Start, int Length);

public record SearchHit(string Path, string Title, string Snippet, int Score, IReadOnlyList<SearchHighlight> Highlights);

public record RecentNote(string Path, string Title, DateTime LastModifiedUtc);

public record NoteSummary(string Path, string Title);

public record PageInfo(string Title, string[] Tags, DateTime LastModifiedUtc, long SizeBytes);

/// <summary>
/// A move or rename. UpdatedNotes are the notes whose links were changed to follow it, and
/// UpdatedTodoItems the number of to do items whose note paths were changed.
/// </summary>
public record MoveResult(string OldPath, string Path, string Type)
{
    public IReadOnlyList<string> UpdatedNotes { get; init; } = Array.Empty<string>();
    public int UpdatedTodoItems { get; init; }

    /// <summary>Every note that moved, with its old and new path. Not sent to clients.</summary>
    [JsonIgnore]
    public IReadOnlyList<MovedNote> MovedNotes { get; init; } = Array.Empty<MovedNote>();
}

public record MovedNote(string OldPath, string Path);

public record TagCount(string Tag, int Count);

public record NameValidation(
    bool Valid,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Message = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? SuggestedName = null);

public record TodoItem(
    int Index,
    string Text,
    bool Done,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? DoneDate = null);

public record TodoList(string Name, IReadOnlyList<TodoItem> Items, int HiddenDoneCount);
