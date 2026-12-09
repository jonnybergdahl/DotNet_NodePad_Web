# Signing in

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
