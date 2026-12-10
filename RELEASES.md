# Automatic releases and updates

Every push to `main` (code or assets, not just docs) makes GitHub build Deal Night for Android and Windows and publish a release named `v1.0.N` with:

- `DealNight-1.0.N.apk` (Android)
- `DealNight-1.0.N-windows.zip` (Windows: unzip and run `DealNight.exe`)

You can also start a build by hand: Actions → Build and release → Run workflow.

## Automatic updates

When the game starts it checks the latest GitHub release. If there is a newer one it shows **Update / Later / Skip**:

- Android: **Update** downloads the new APK; open it to install over the old one. Your saved settings stay.
- Windows: **Update** downloads the new zip; unzip it over the old folder.

## One-time setup (repository Settings → Secrets and variables → Actions)

Builds are skipped (with a warning) until the Unity secrets are set.

| Secret | What it is |
|---|---|
| `UNITY_EMAIL` | Your Unity account email |
| `UNITY_PASSWORD` | Your Unity account password |
| `UNITY_LICENSE` | Contents of your Unity licence file (`.ulf`). Personal licence: Windows `C:\ProgramData\Unity\Unity_lic.ulf` |
| `ANDROID_KEYSTORE_BASE64` | Your signing keystore, base64 encoded |
| `ANDROID_KEYSTORE_PASS` | Keystore password |
| `ANDROID_KEYALIAS_NAME` | Key alias |
| `ANDROID_KEYALIAS_PASS` | Key alias password |

**Android signing matters.** Android only installs an update over the existing app if both are signed with the same key. Builds made so far use Unity's debug key on your PC. Either:

- make a keystore once (Unity: Project Settings → Player → Android → Publishing Settings → Keystore Manager), add it as the secrets above, and uninstall/reinstall the phone app once (this clears saved preferences), or
- upload your PC's debug key (`%USERPROFILE%\.android\debug.keystore`, password `android`, alias `androiddebugkey`, alias password `android`) to keep your current install.

To base64 a file on Windows (PowerShell): `[Convert]::ToBase64String([IO.File]::ReadAllBytes("path\to\file")) | Set-Clipboard`

## Version numbers

`major.minor` comes from the Player settings version (currently 1.0); the last number counts up with each build. Change the Player version to 1.1.0 to start the 1.1 line. The Android version code is set automatically and always increases.
