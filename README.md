# Laptop Folders

A Windows desktop app based on the MIT-licensed Prysm Folder project. It creates real desktop `.appfolder` items, opens them on hover, and lets you put apps, files, folders, and websites inside. This fork adds a per-folder icon choice: the original live app grid, or a picture you choose.

## Build on Windows 11

1. Open this folder in File Explorer.
2. Double-click `build.bat`.
3. When it finishes, run `Prysm Folder.exe` and follow the installer prompts.
4. Right-click the desktop, choose **New  Prysm Folder**, and name it.
5. Open a folder, right-click an empty area, then choose **Choose a picture for this folder**. To restore the live app-grid icon, use the same menu and choose **Use app-grid folder icon**.

The chosen picture is copied into the app's local data folder. Existing Prysm behavior remains: hover-to-open, drag in apps or files, reorder items, and switch between See-through and Solid looks from the gear menu.

## Requirements

- Windows 11
- The .NET Framework 4.8 C# compiler that ships with Windows

The app stores each folder's icon and settings in its `.appfolder` desktop file. User-selected pictures are copied into `%APPDATA%\Prysm Folder` so the desktop icon does not depend on the picture's original location.

## License and attribution

This project is derived from [Prysm Folder](https://github.com/Peteboii/Prysm-Folder) by Peteboii. The upstream source is under the MIT License; see `LICENSE` for its copyright and terms. The custom picture-icon option is an addition in this fork.

