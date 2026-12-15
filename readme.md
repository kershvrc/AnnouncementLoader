# VRChat Scrollable Announcement Board

A UdonSharp script and Unity Editor prefab generator for VRChat worlds that loads announcements from an external `.txt` file over HTTP/HTTPS and displays them inside a scrollable World Space UI board.

## Features

- **Remote `.txt` Loading (`AnnouncementLoader.cs`)**: Uses `VRCStringDownloader` to fetch announcement text on world start or on demand via a public custom event (`LoadAnnouncement`).
- **Scrollable Board Generator (`AnnouncementBoardGenerator.cs`)**: Editor utility under **Tools > Generate Announcement Board Prefab** that builds a 3D frame, World Space Canvas, `VRCUiShape`, `ScrollRect` (`Viewport` with `RectMask2D`, auto-sizing `Content` with `ContentSizeFitter`, and vertical scrollbar), and wires `AnnouncementLoader.displayText` directly to `Content`'s `TextMeshProUGUI`.

## Project Structure

- `AnnouncementLoader.cs` — UdonSharp runtime script that downloads the `.txt` file and updates the `TextMeshProUGUI` component.
- `Editor/AnnouncementBoardGenerator.cs` — Unity Editor script that generates `Assets/GeneratedPrefabs/AnnouncementBoard.prefab` (must live inside an `Editor` folder).

## Setup Instructions

1. **Add the Scripts**
   - Place `AnnouncementLoader.cs` in your project (e.g., `Assets/AnnouncementLoader.cs`).
   - Place `AnnouncementBoardGenerator.cs` inside an `Editor` folder (e.g., `Assets/Editor/AnnouncementBoardGenerator.cs`) and wait for Unity to finish compiling with no errors.
2. **Generate the Prefab**
   - In Unity's top menu bar, click **Tools > Generate Announcement Board Prefab**.
   - Find the generated prefab at `Assets/GeneratedPrefabs/AnnouncementBoard.prefab`.
3. **Host Your Announcement File**
   - Upload your `.txt` announcement file to a host that provides a direct raw URL (such as a **GitHub Gist** raw link) and is allowed under VRChat's URL rules.
4. **Configure the Board in Your Scene**
   - Drag `AnnouncementBoard.prefab` into your scene.
   - Select the root `AnnouncementBoard` object and paste your raw `.txt` URL into **Announcement Url** on the `AnnouncementLoader` UdonBehaviour component.
   - Ensure your scene contains an **EventSystem** so pointer and scroll interaction work properly.

## Optional: Refresh Button

To let players reload the `.txt` file without rejoining:

1. Add a UI Button inside the board's Canvas.
2. Under **On Click ()**, add an entry, drag in the `AnnouncementBoard` object, select `UdonBehaviour.SendCustomEvent (string)`, and enter `LoadAnnouncement`.


## License

MIT License

Copyright (c) 2026 kershvrc

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.