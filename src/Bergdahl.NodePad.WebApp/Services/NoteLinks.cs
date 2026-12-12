using System.Text;
using System.Text.RegularExpressions;

namespace Bergdahl.NodePad.WebApp.Services;

/// <summary>
/// Rewrites the links in a note's Markdown after notes or folders have moved, so they keep pointing at
/// the same files. Handles inline links and images (<c>[text](dest)</c>, <c>![alt](dest)</c>, also with
/// <c>&lt;dest&gt;</c>) and reference definitions (<c>[id]: dest</c>), outside code blocks and code spans.
/// A destination is relative to the note's folder, or absolute from the Pages root as <c>/Folder/Note.md</c>
/// (notes only) or <c>/pages/Folder/file</c>, the same forms the viewer understands (resolveNoteLink in app.js).
/// External links, <c>#anchor</c>-only links and links to files that don't exist are left alone.
/// </summary>
public static class NoteLinks
{
    private static readonly Regex InlineLink = new(
        @"(?<pre>!?\[(?:[^\[\]\\]|\\.|\[(?:[^\[\]\\]|\\.)*\])*\]\(\s*)(?:<(?<angle>[^<>\n]*)>|(?<raw>(?:[^\s()<>\\]|\\.|\((?:[^\s()\\]|\\.)*\))+))",
        RegexOptions.Compiled);

    private static readonly Regex ReferenceDefinition = new(
        @"^(?<pre> {0,3}\[[^\]]+\]:[ \t]*)(?:<(?<angle>[^<>\n]*)>|(?<raw>\S+))",
        RegexOptions.Compiled);

    private static readonly Regex CodeSpan = new(@"(`+)[\s\S]*?(?<!`)\1(?!`)", RegexOptions.Compiled);
    private static readonly Regex Fence = new(@"^ {0,3}(`{3,}|~{3,})", RegexOptions.Compiled);
    private static readonly Regex Scheme = new(@"^([a-z][a-z0-9+.-]*:|//)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// The note's content with its links pointing at the moved files. Paths are relative to the Pages root
    /// with forward slashes. <paramref name="mapTarget"/> gives a file's or folder's path after the move
    /// (unchanged for those that didn't move); <paramref name="exists"/> says whether a path (after the move)
    /// is a file or folder in Pages.
    /// </summary>
    public static string Rewrite(string content, string oldNotePath, string newNotePath,
        Func<string, string> mapTarget, Func<string, bool> exists)
    {
        if (!content.Contains("](") && !content.Contains("]:")) return content;

        var oldDir = Segments(oldNotePath).SkipLast(1).ToList();
        var newDir = Segments(newNotePath).SkipLast(1).ToList();
        var noteMoved = !string.Equals(oldNotePath, newNotePath, StringComparison.OrdinalIgnoreCase);

        string? RewriteDestination(string dest, bool angle)
        {
            if (dest.Length == 0 || dest.StartsWith('#') || Scheme.IsMatch(dest)) return null;

            var cut = dest.IndexOfAny(new[] { '?', '#' });
            var target = cut < 0 ? dest : dest[..cut];
            var suffix = cut < 0 ? string.Empty : dest[cut..];
            if (target.Length == 0) return null;

            var encoded = !angle && target.Contains('%');
            var decoded = target;
            if (encoded)
            {
                try { decoded = Uri.UnescapeDataString(target); }
                catch { return null; }
            }

            // Absolute links keep their form; relative ones are worked out again from the note's new folder
            string? prefix = null;
            IEnumerable<string> parts;
            if (decoded.StartsWith('/'))
            {
                if (decoded.StartsWith("/pages/", StringComparison.OrdinalIgnoreCase))
                {
                    prefix = decoded[..7];
                    parts = Segments(decoded[7..]);
                }
                else
                {
                    if (!decoded.EndsWith(".md", StringComparison.OrdinalIgnoreCase)) return null;
                    prefix = "/";
                    parts = Segments(decoded[1..]);
                }
            }
            else
            {
                parts = oldDir.Concat(Segments(decoded));
            }

            var oldTarget = Resolve(parts);
            if (oldTarget == null) return null;
            var newTarget = mapTarget(oldTarget);
            var targetMoved = !string.Equals(oldTarget, newTarget, StringComparison.OrdinalIgnoreCase);

            string newDecoded;
            if (prefix != null)
            {
                if (!targetMoved) return null;
                newDecoded = prefix + newTarget;
            }
            else
            {
                if (!noteMoved && !targetMoved) return null;
                newDecoded = Relative(newDir, Segments(newTarget).ToList());
            }
            if (newDecoded == decoded || !exists(newTarget)) return null;

            return Format(newDecoded, angle, encoded) + suffix;
        }

        var lines = content.Split('\n');
        string? fence = null;
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var fenceMatch = Fence.Match(line);
            if (fence != null)
            {
                // A fence closes with at least as many of the same characters
                if (fenceMatch.Success && fenceMatch.Groups[1].Value[0] == fence[0] && fenceMatch.Groups[1].Value.Length >= fence.Length
                    && line.Trim().Trim(fence[0]).Length == 0)
                    fence = null;
                continue;
            }
            if (fenceMatch.Success)
            {
                fence = fenceMatch.Groups[1].Value;
                continue;
            }

            line = ReferenceDefinition.Replace(line, m => Replace(m, RewriteDestination));
            lines[i] = OutsideCodeSpans(line, part => InlineLink.Replace(part, m => Replace(m, RewriteDestination)));
        }
        return string.Join('\n', lines);
    }

    private static string Replace(Match m, Func<string, bool, string?> rewrite)
    {
        var angle = m.Groups["angle"].Success;
        var dest = angle ? m.Groups["angle"].Value : m.Groups["raw"].Value;
        var rewritten = rewrite(dest, angle);
        if (rewritten == null) return m.Value;
        // The rewritten destination brings its own <...> when it needs them
        return m.Groups["pre"].Value + rewritten;
    }

    private static string OutsideCodeSpans(string line, Func<string, string> change)
    {
        if (!line.Contains('`')) return change(line);
        var result = new StringBuilder();
        var last = 0;
        foreach (Match span in CodeSpan.Matches(line))
        {
            result.Append(change(line[last..span.Index])).Append(span.Value);
            last = span.Index + span.Length;
        }
        return result.Append(change(line[last..])).ToString();
    }

    private static IEnumerable<string> Segments(string path) =>
        path.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>The path with . and .. worked out, or null when it leaves the Pages root.</summary>
    private static string? Resolve(IEnumerable<string> parts)
    {
        var stack = new List<string>();
        foreach (var part in parts)
        {
            if (part == ".") continue;
            if (part == "..")
            {
                if (stack.Count == 0) return null;
                stack.RemoveAt(stack.Count - 1);
            }
            else stack.Add(part);
        }
        return stack.Count == 0 ? null : string.Join('/', stack);
    }

    /// <summary>Path from a folder to a file or folder, such as Note.md or ../Other/Note.md.</summary>
    private static string Relative(List<string> fromDir, List<string> target)
    {
        var common = 0;
        while (common < fromDir.Count && common < target.Count - 1
               && string.Equals(fromDir[common], target[common], StringComparison.OrdinalIgnoreCase))
            common++;
        return string.Join('/', Enumerable.Repeat("..", fromDir.Count - common).Concat(target.Skip(common)));
    }

    /// <summary>
    /// Writes a destination the way the original was written: in &lt;...&gt;, percent-encoded (%20 for spaces),
    /// or plain. A plain destination that now needs escaping gets &lt;...&gt;, like the editor's Insert link.
    /// </summary>
    private static string Format(string path, bool angle, bool encoded)
    {
        if (angle) return $"<{path}>";
        var needsEscaping = path.IndexOfAny(new[] { ' ', '(', ')', '<', '>' }) >= 0;
        if (!encoded && !needsEscaping) return path;
        if (!encoded && path.IndexOfAny(new[] { '<', '>' }) < 0) return $"<{path}>";

        var result = new StringBuilder();
        foreach (var ch in path)
        {
            result.Append(ch switch
            {
                ' ' => "%20",
                '(' => "%28",
                ')' => "%29",
                '<' => "%3C",
                '>' => "%3E",
                '%' when encoded => "%25",
                '#' when encoded => "%23",
                '?' when encoded => "%3F",
                _ => ch.ToString(),
            });
        }
        return result.ToString();
    }
}
