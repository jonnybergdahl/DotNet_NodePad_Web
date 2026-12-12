# To do lists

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
