# NodePad

A fast, lightweight notes web app that uses plain Markdown files. Create, organize, and edit your notes in the browser — your content stays as simple .md files on your disk.

<p align="center">
  <img src="src/Bergdahl.NodePad.WebApp/wwwroot/assets/nodepad_logo.png" alt="NodePad logo" width="240" />
</p>

<p align="center">
  <a href="https://dotnet.microsoft.com/en-us/download/dotnet/8.0"><img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet" /></a>
  <a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/License-MIT-green.svg" /></a>
</p>

---

## What you can do with NodePad

- Browse your notes in a simple, clean interface
- Write notes in Markdown format with preview, including Mermaid diagrams
- Organize notes in folders, with drag&drop support
- Add tags to notes and quickly filter by tag
- Add images to your notes
- Search notes by title or content
- Link notes to each other, and bookmark or share a link to any note
- Switch between a light and a dark theme, or follow your system's setting
- Enjoy automatic, lightweight backups of your notes folder
- Keep named to do lists: checked items get the date they were done and disappear two weeks later
- Sync the to do lists with Home Assistant, both ways
- Let AI assistants such as Claude read and edit your notes through the built-in MCP server

## Quick start

1) Start NodePad
- From the repository root, open a terminal and run:
  - cd src/Bergdahl.NodePad.WebApp
  - dotnet run
- Open the shown address in your browser (for example http://localhost:5132)

2) Explore the sample content
- When run from the source code, NodePad uses the Pages folder in the project, which contains this documentation, a Markdown showcase and a sample to do list.
- A published build starts with an empty Pages folder.

3) Create your first note
- Click “New Document”, give it a name, and start writing.

## Signing in

NodePad is protected by a single account. Everything — the app, the API and your notes — requires you to be signed in.

- First start: open NodePad in your browser and you will be asked to create your account (username and password, at least 6 characters). Do this right after installing, since whoever opens the app first gets to create the account.
- The account is stored in nodepad.auth.json next to nodepad.json (it is git-ignored). The password is stored as a salted PBKDF2 hash, never in plain text.
- Change your password on the Account page: click the account button at the right end of the top bar and choose "Account". Other browsers that are signed in will be signed out.
- Sign out with "Logout" in the same account menu.
- Forgot your password? Stop NodePad, delete nodepad.auth.json, start it again and create a new account.
- Too many failed sign-in attempts from the same address are blocked for a minute.

Hosting in IIS
- The app pool identity needs write access to the application folder: NodePad writes nodepad.json (settings), nodepad.auth.json (account), the Pages and Backups folders, and a Keys folder.
- The Keys folder holds the keys used to protect sign-in cookies, so you stay signed in across app pool recycles. Its location can be changed with "DataProtectionKeysDirectory" in nodepad.json. Keep it private.
- nodepad.json and nodepad.auth.json are not included when you publish NodePad, so deploying a new version keeps the server's settings and account.
- Use HTTPS if NodePad is reachable from other machines, so passwords and cookies are not sent in clear text.

Hosting on Linux
- Build with ./publish-linux.sh (linux-x64), or ./publish-linux.sh linux-arm64 for a Raspberry Pi or other ARM board. The build is self-contained, so the server doesn't need .NET installed, only the ICU libraries most distributions already have (libicu).
- Copy the publish folder to the server, for example to /opt/nodepad, and start NodePad from inside that folder: it looks for the Pages folder in the current folder. Set the address with ASPNETCORE_URLS, for example ASPNETCORE_URLS=http://0.0.0.0:5000 ./Bergdahl.NodePad.WebApp
- The user running NodePad needs write access to the folder, for the same files and folders as under IIS plus the Logs folder. To run it as its own user: sudo useradd -r -s /usr/sbin/nologin nodepad, then sudo chown -R nodepad: /opt/nodepad
- To start NodePad with the server, add a systemd service in /etc/systemd/system/nodepad.service, then run sudo systemctl enable --now nodepad. WorkingDirectory must be the NodePad folder.

```ini
[Unit]
Description=NodePad
After=network.target

[Service]
WorkingDirectory=/opt/nodepad
ExecStart=/opt/nodepad/Bergdahl.NodePad.WebApp
Environment=ASPNETCORE_URLS=http://127.0.0.1:5000
User=nodepad
Restart=always

[Install]
WantedBy=multi-user.target
```

- To update, copy a new build over the folder and restart the service (sudo systemctl restart nodepad). Don't delete the Pages, Backups, Keys and Logs folders when you copy.
- For HTTPS, put a reverse proxy such as nginx or Caddy in front and let NodePad listen on 127.0.0.1 only, as in the service above.

## Using NodePad from Claude and other AI assistants (MCP)

NodePad has a built-in MCP server, so AI assistants such as Claude Code can search, read, create and edit your notes, and read and update your to do lists, including removing single items. Notes and whole to do lists cannot be deleted through it.

1) In NodePad, open Settings (the account button at the right end of the top bar, then "Settings") and click "Generate API key" under "MCP server". Copy the key right away — it is only shown once. Generating a new key replaces the old one, and "Revoke key" turns MCP access off.
2) Add the server to your assistant using the MCP server URL shown in Settings (for example `http://<your-nodepad-host>/mcp`) and send the key as a bearer token. For Claude Code:

   ```bash
   claude mcp add --scope user --transport http nodepad http://<your-nodepad-host>/mcp --header "Authorization: Bearer <your-key>"
   ```

   `--scope user` makes NodePad available in every Claude Code session, not just the current folder.

   Other clients that support Streamable HTTP work the same way; the key can also be sent as an "X-Api-Key" header.

Tools for notes: search_notes, list_notes, read_note, recent_notes, list_tags, create_note, update_note, set_note_tags, create_folder, move and rename. Tools for to do lists: list_todos, create_todo_list, add_todo, set_todo_done, edit_todo and remove_todo. Every save also triggers the normal zip backup.

The API key only grants access to /mcp, not to the rest of the app. Only a hash of the key is stored (in nodepad.auth.json).

## Everyday use

- Create notes and folders
  - Use "New Document" and "New Node" in the toolbar to add notes and folders. They are created in the selected folder, or in the folder of the open note.
  - Select a note or folder in the tree and use "Rename" or "Delete" in the toolbar. Deleting a folder that is not empty asks for confirmation first.
  - Drag notes and folders in the tree to move them. Drop on "Pages" at the top of the tree, or on the empty space below it, to move to the root folder.
  - Moving or renaming a note or folder keeps the links working: links to it from other notes, and links from it to other notes and images, are changed to the new place. Note paths in to do items are changed too. Links to web pages and links that were already broken are left alone. Images stay where they are when a single note moves, and the note's links to them are updated.

- Edit and format
  - Click “Edit” to open the Markdown editor, with a live preview next to it. Click “Save” when you are done, or “Cancel” to discard your changes.
  - Code blocks are highlighted automatically.
  - Code blocks marked `mermaid` are drawn as [Mermaid](https://mermaid.js.org) diagrams (flowcharts, sequence diagrams and more), in the viewer and in the editor's preview. If a diagram has an error, the code is shown with the error message above it.

- Tags and filtering
  - Add tags while editing, in the Tags field: type a tag and press Enter, comma or space. Each tag shows as a chip with a button to remove it, and Backspace in the empty field removes the last one. A note can have up to 20 tags.
  - Tags are lower case letters, digits and hyphens (for example `home-assistant`), at most 50 characters.
  - While you type, NodePad suggests the tags other notes already use, matching what you type. Pick one with the arrow keys and Enter, or with the mouse. The arrow keys in the empty field list the most used tags.
  - In view mode, tags show as chips — click them to filter the list of notes.
  - Click the filter button next to "Pages" at the top of the tree to pick tags from a list (type to find a tag). Select one or more to show only the notes that have all of them. Active filters show as chips above the tree; click a chip to remove it, or use "Clear" in the list.

- Links between notes
  - Every note has its own address, for example `http://<your-nodepad-host>/#/Documentation/Settings`. Bookmark it, share it, or open it in a new tab; the browser's back and forward buttons move between the notes you have opened. The To do page is at `/#todo`, Settings at `/#settings` and the Account page at `/#account`.
  - To link to another note, use an ordinary Markdown link to its file, relative to the current note or starting with / for the Pages folder: `[Settings](Settings.md)`, `[Showcase](../Folder/folder.md)` or `[Home](/index.md)`. For names with spaces, use angle brackets or %20: `[Getting started](<Getting started.md>)`.
  - Or let NodePad write the link: while editing, click the link button in the editor toolbar, then pick a note in the tree (double-click inserts it straight away). You can still type any URL there instead.

- Search
  - Type in the search field in the top bar; results show as you type, with the matching text. Click one, or pick it with the arrow keys and Enter, to open the note. Ctrl+K (⌘K on a Mac) or / jumps to the search field.

- Images that “just work”
  - Paste, drag in, or insert images. NodePad saves them next to your note and updates the link for you.

- Themes
  - NodePad follows your system's light or dark setting. The theme button in the top bar switches between system, light and dark; your choice is remembered in the browser.

- Backups
  - Every time you save a note, NodePad zips the whole Pages folder into the Backups folder in the background. The 10 most recent backups are kept.

## To do lists

Click "To do" at the top of the menu to open the To do page. It shows all your to do lists side by side.

- Lists are created, renamed and deleted under "To do lists" on the Settings page.
- Select **Add item** at the bottom of a list to add an item. Type it in the dialog that opens and press Enter or select **Save**.
- Tick an item's checkbox when it is done. NodePad notes the date, and done items are moved below the open ones, newest first.
- Click an item's text, or the pencil that appears when you point at an item, to change it in the same dialog (Enter saves, Esc cancels), and use the cross next to the pencil to delete it.
- Write a note's path in an item, for example "Publish the library; see Projects/Libraries/MyLib.md", and the To do page shows it as a link named after the note. Click it to open the note. **Link to a note** in the item dialog puts the path of a note you pick at the cursor. Web addresses (https://…) become links too. The item text itself stays plain, so it reads the same in the list file and in Home Assistant. When the note is renamed or moved in NodePad, the path in the item changes with it. A path that matches no note (for example after a note was deleted or renamed outside NodePad) shows as plain text.
- Done items older than two weeks are hidden, but stay in the list. Tick "Show older done items" to see them again.
- Click a list's title to collapse it to just the title and its number of open items, and click it again to expand it. The browser remembers which lists are collapsed.

Each list is a Markdown file in the _ToDo folder in Pages, for example _ToDo/Groceries.md:

```markdown
# Groceries

- [ ] Milk
- [x] Eggs ✅ 2026-10-18
```

You can edit these files in any editor: lines that are not items are left untouched, and done items without a date are always shown. The _ToDo folder is reserved for to do lists, so it is not shown in the note tree, search or tags, and notes cannot be created in it.

### Syncing with Home Assistant

NodePad can keep the to do lists in step with Home Assistant, so you can also check off items in the Home Assistant app, on a dashboard or by voice.

1) In Home Assistant, create a long-lived access token: open your profile, go to the Security tab and click "Create token". The user must be an administrator, since NodePad creates the lists in Home Assistant.
2) In NodePad, open Settings, and under "Home Assistant" enter the address of Home Assistant (for example http://homeassistant.local:8123) and the token, tick "Sync the to do lists" and click Save.

How it works:
- Each list gets a Local To-do list with the same name in Home Assistant, holding the open items and the done items of the last two weeks. If Home Assistant already has a Local To-do list with that name, it is used and the items of both are combined.
- Items added, checked off, unchecked, changed or removed on either side change on the other side right away. Items are matched by their text, so changing an item's text in NodePad replaces it in Home Assistant. An open To do page shows changes made in Home Assistant without being reloaded.
- If one side removes an item while the other side changes it, the item is removed.
- Lists are created, renamed and deleted in NodePad, and Home Assistant follows: a renamed list is created again under its new name. Lists created in Home Assistant are not added to NodePad, and a list deleted in Home Assistant is created there again with NodePad's items.
- NodePad stays connected to Home Assistant, and syncs all lists when it starts and whenever the connection comes back, so changes made on either side in the meantime are not lost. If Home Assistant cannot be reached, NodePad keeps trying; the "Home Assistant" section in Settings shows the status.
- The address and token are stored in nodepad.auth.json, and the state of the last sync in _ToDo/.homeassistant.json.

## Settings

Open Settings from the account menu: click the account button at the right end of the top bar and choose "Settings".

- To do lists: create, rename and delete to do lists. Deleting a list also deletes its items.
- MCP server: create or revoke the API key for AI assistants (MCP).
- General: Allowed Hosts, the Pages directory and the Backup directory. These are saved to nodepad.json, which is created the first time you save if it does not exist yet; until then the defaults are used (Pages and Backups next to the app). Leave a field empty to go back to its default. Relative paths are relative to the folder NodePad runs from. A changed Pages directory takes effect after restarting NodePad.
- Home Assistant: the address and access token of Home Assistant, and whether the to do lists are synced with it (see "Syncing with Home Assistant" under To do lists).

The Save button at the bottom saves General and Home Assistant together. To do lists and the MCP key change as soon as you click their buttons. Your password is changed on the Account page (see Signing in).

Some options can only be set by editing nodepad.json (or appsettings.json):

- DataProtectionKeysDirectory: where the sign-in cookie keys are stored (default Keys).
- Uploads:MaxBytes: maximum size of an uploaded image in bytes (default 10 MB).
- Logging:File: the log file folder (default Logs) and file name, rolled daily.

## Where your notes live

- Your notes are plain .md files stored in the Pages folder used by NodePad.
- A note's tags are stored in a .meta file with the same name next to it (for example ideas.md and ideas.meta).
- To do lists are stored in the _ToDo folder in Pages, one Markdown file per list.
- Each note can have images saved in the same folder as the note.
- This makes it easy to back up, sync, or move your notes to another computer.

## Tips

- A new note starts with a title heading taken from the file name — keep names short and meaningful. The first "# " heading is used as the note's title in search results.
- Use folders for structure and tags for cross-cutting topics.
- Prefer pasting images directly into your note to keep everything together.

## FAQ

- Can I open my notes in another editor?
  - Yes. Notes are plain Markdown files on disk.

- How do I move my notes?
  - Close NodePad, copy the Pages folder to the new location, then start NodePad again.

- How do I move a page to the root folder?
  - In the left-hand tree, drag the page and drop it on "Pages" at the top, or in the empty space below the list (not on a folder). This moves it to the root. You can also use the API: POST /api/pages/move?source=Folder/file.md&destination=

- Do images overwrite if names match?
  - Yes. If you upload a file with the same name, it replaces the existing one in that note’s folder.

- Does NodePad work offline?
  - Your notes stay on your own machine, but the browser loads the Markdown editor, the diagram library, fonts and icons from public CDNs, so it needs an internet connection.

## Need help or want to contribute?

- Found an issue or have an idea? Open an issue or pull request on GitHub.

## API

NodePad has a REST API, used by the web interface. See [API.md](API.md).

## License

MIT © 2025 Jonny Bergdahl — see [LICENSE](LICENSE)
