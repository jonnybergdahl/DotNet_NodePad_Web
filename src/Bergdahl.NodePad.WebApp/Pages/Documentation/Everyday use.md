# Everyday use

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
