# Pocket Folders

Pocket Folders is an original Windows desktop app for grouping apps, files, folders, and websites into phone-style folders. It creates a desktop shortcut for each group and generates a matching icon.

## Build and open

1. Double-click `build.bat` on Windows.
2. Run the generated `Pocket Folders.exe`.
3. Choose **New folder**. A desktop shortcut is created for the group.
4. Open the group and choose **+ Add** to add apps/files or websites.
5. Choose **Folder logo  Upload a picture** for a custom image, or **Use app-grid icon** to show the first four app icons.

Drop files onto an open folder window to add them. Double-click an item to open it. Removing an item from the app does not delete the original file.

## Notes

- Designed for Windows 10/11 with the .NET Framework C# compiler included with Windows.
- Folder data and uploaded pictures are stored under `%APPDATA%\Pocket Folders`.
- The desktop items are Windows shortcuts to this app, with generated `.ico` files.
- This first version opens folders on click/double-click; it does not use a background hover monitor.

