using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Bergdahl.NodePad.WebApp.Services;
using Xunit;

namespace Bergdahl.NodePad.WebApp.Tests
{
    /// <summary>
    /// Links follow notes and folders when they move or are renamed: <see cref="NoteLinks"/> on its own,
    /// then moves and renames over REST, including note paths in to do items.
    /// </summary>
    public class NoteLinksTests : IDisposable
    {
        private readonly TestApp _app = new();

        public void Dispose() => _app.Dispose();

        // ------------------------------------------------------------------
        // NoteLinks.Rewrite
        // ------------------------------------------------------------------

        private static readonly HashSet<string> Files = new(StringComparer.OrdinalIgnoreCase)
        {
            "Projects/Apps/NodePad.md", "Projects/Apps/logo.png", "Projects/Apps", "Projects",
            "Archive/Old.md", "Archive", "index.md", "My Folder/Some note.md", "My Folder",
        };

        // Moving Inbox/Idea.md to Projects/Apps/NodePad.md stands in for any move of one note
        private static string MoveNote(string content, string notePath = "Docs/Readme.md") =>
            NoteLinks.Rewrite(content, notePath, notePath,
                p => p.Equals("Inbox/Idea.md", StringComparison.OrdinalIgnoreCase) ? "Projects/Apps/NodePad.md" : p,
                Files.Contains);

        [Theory]
        [InlineData("[x](../Inbox/Idea.md)", "[x](../Projects/Apps/NodePad.md)")]
        [InlineData("[x](../Inbox/Idea.md#usage)", "[x](../Projects/Apps/NodePad.md#usage)")]
        [InlineData("[x](../Inbox/Idea.md \"Title\")", "[x](../Projects/Apps/NodePad.md \"Title\")")]
        [InlineData("[x](<../Inbox/Idea.md>)", "[x](<../Projects/Apps/NodePad.md>)")]
        [InlineData("[x](/Inbox/Idea.md)", "[x](/Projects/Apps/NodePad.md)")]
        [InlineData("[x](/pages/Inbox/Idea.md)", "[x](/pages/Projects/Apps/NodePad.md)")]
        [InlineData("[ref]: ../Inbox/Idea.md", "[ref]: ../Projects/Apps/NodePad.md")]
        [InlineData("See [a](../Inbox/Idea.md) and [b](../Inbox/Idea.md).", "See [a](../Projects/Apps/NodePad.md) and [b](../Projects/Apps/NodePad.md).")]
        public void Links_Into_A_Moved_Note_Follow_It(string before, string after)
        {
            Assert.Equal(after, MoveNote(before));
        }

        [Theory]
        [InlineData("[x](https://example.com/Inbox/Idea.md)")]
        [InlineData("[x](#heading)")]
        [InlineData("[x](../Archive/Old.md)")]
        [InlineData("`[x](../Inbox/Idea.md)`")]
        [InlineData("```\n[x](../Inbox/Idea.md)\n```")]
        [InlineData("[x](../../../Inbox/Idea.md)")]
        public void Other_Links_Are_Left_Alone(string content)
        {
            Assert.Equal(content, MoveNote(content));
        }

        [Fact]
        public void Links_Out_Of_A_Moved_Note_Are_Worked_Out_From_Its_New_Folder()
        {
            var content = "[old](../../Archive/Old.md) [logo](logo.png) [abs](/pages/Archive/Old.md) [missing](Nope.md)";
            var result = NoteLinks.Rewrite(content, "Projects/Apps/Idea.md", "Idea.md", p => p, Files.Contains);
            Assert.Equal("[old](Archive/Old.md) [logo](Projects/Apps/logo.png) [abs](/pages/Archive/Old.md) [missing](Nope.md)", result);
        }

        [Fact]
        public void Links_Inside_A_Moved_Folder_Stay_As_They_Are()
        {
            static string Map(string p) => p.StartsWith("Projects/", StringComparison.OrdinalIgnoreCase) ? "Archive/" + p : p;
            static bool Exists(string p) => Files.Contains(p.StartsWith("Archive/Projects/") ? p["Archive/".Length..] : p);
            var content = "[a](NodePad.md) [b](../../index.md)";
            var result = NoteLinks.Rewrite(content, "Projects/Apps/Other.md", "Archive/Projects/Apps/Other.md", Map, Exists);
            Assert.Equal("[a](NodePad.md) [b](../../../index.md)", result);
        }

        [Fact]
        public void Encoding_Follows_The_Original_Link()
        {
            string Rename(string content) => NoteLinks.Rewrite(content, "index.md", "index.md",
                p => p == "Archive/Old.md" ? "My Folder/Some note.md" : p, Files.Contains);

            Assert.Equal("[x](My%20Folder/Some%20note.md)", Rename("[x](Archive/Ol%64.md)"));
            Assert.Equal("[x](<My Folder/Some note.md>)", Rename("[x](<Archive/Old.md>)"));
            // A plain link that now needs escaping gets <...>, like the editor's Insert link
            Assert.Equal("[x](<My Folder/Some note.md>)", Rename("[x](Archive/Old.md)"));
        }

        // ------------------------------------------------------------------
        // Moves and renames over REST
        // ------------------------------------------------------------------

        private async Task<HttpClient> SignedInClient()
        {
            var client = _app.CreateClient();
            var setup = await client.PostAsJsonAsync("/api/auth/setup", new { username = "jonny", password = "s3cret-password" });
            setup.EnsureSuccessStatusCode();
            return client;
        }

        private void Write(string path, string content)
        {
            var full = Path.Combine(_app.PagesPath, path);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, content);
        }

        private string Read(string path) => File.ReadAllText(Path.Combine(_app.PagesPath, path));

        private static async Task<JsonElement> Json(HttpResponseMessage response)
        {
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        }

        private static string[] UpdatedNotes(JsonElement result) =>
            result.GetProperty("updatedNotes").EnumerateArray().Select(e => e.GetString()!).OrderBy(p => p).ToArray();

        [Fact]
        public async Task Moving_A_Note_Updates_Links_Both_Ways_And_To_Do_Items()
        {
            Write("Inbox/Idea.md", "# Idea\n\nSee [home](../index.md) and [self](Idea.md#top).\n");
            Write("index.md", "# Home\n\n[Idea](Inbox/Idea.md)\n");
            Write("Other.md", "# Other\n\nNo links.\n");
            Write("_ToDo/Work.md", "# Work\n\n- [ ] Finish it; see Inbox/Idea.md\n- [x] Done, see inbox/idea.md ✅ 2026-10-17\n- [ ] Not Inbox/Idea.mdx\n");
            var client = await SignedInClient();
            Directory.CreateDirectory(Path.Combine(_app.PagesPath, "Projects"));

            var result = await Json(await client.PostAsync("/api/pages/move?source=Inbox/Idea.md&destination=Projects", null));

            // The moved note's own links still work from its new folder, so only index.md changes
            Assert.Equal(new[] { "index.md" }, UpdatedNotes(result));
            Assert.Equal(2, result.GetProperty("updatedTodoItems").GetInt32());
            Assert.Equal("# Idea\n\nSee [home](../index.md) and [self](Idea.md#top).\n", Read("Projects/Idea.md"));
            Assert.Equal("# Home\n\n[Idea](Projects/Idea.md)\n", Read("index.md"));
            Assert.Equal("# Other\n\nNo links.\n", Read("Other.md"));
            Assert.Equal("# Work\n\n- [ ] Finish it; see Projects/Idea.md\n- [x] Done, see Projects/Idea.md ✅ 2026-10-17\n- [ ] Not Inbox/Idea.mdx\n",
                Read("_ToDo/Work.md"));
        }

        [Fact]
        public async Task Renaming_A_Folder_Updates_Links_Into_It()
        {
            Write("Projects/Apps/NodePad.md", "# NodePad\n\n[Home](../../index.md) [Sibling](PrintPad.md)\n");
            Write("Projects/Apps/PrintPad.md", "# PrintPad\n");
            Write("index.md", "# Home\n\n[NodePad](Projects/Apps/NodePad.md) ![logo](/pages/Projects/Apps/logo.png)\n");
            File.WriteAllBytes(Path.Combine(_app.PagesPath, "Projects/Apps/logo.png"), new byte[] { 1 });
            Write("_ToDo/Work.md", "# Work\n\n- [ ] See Projects/Apps/PrintPad.md\n");
            var client = await SignedInClient();

            var result = await Json(await client.PostAsync("/api/pages/rename?path=Projects/Apps&newName=Programs", null));

            Assert.Equal(new[] { "index.md" }, UpdatedNotes(result));
            Assert.Equal(1, result.GetProperty("updatedTodoItems").GetInt32());
            Assert.Equal("# Home\n\n[NodePad](Projects/Programs/NodePad.md) ![logo](/pages/Projects/Programs/logo.png)\n", Read("index.md"));
            Assert.Equal("# NodePad\n\n[Home](../../index.md) [Sibling](PrintPad.md)\n", Read("Projects/Programs/NodePad.md"));
            Assert.Equal("# Work\n\n- [ ] See Projects/Programs/PrintPad.md\n", Read("_ToDo/Work.md"));
        }
    }
}
