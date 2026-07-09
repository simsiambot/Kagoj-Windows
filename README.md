# Kagoj 📝✨

A lightweight, zero-footprint Windows desktop utility that applies a beautifully organic paper-grain texture and warm eye-strain-reducing tint across your entire screen.

Designed with a cozy Windows XP retro-aesthetic, Kagoj sits silently over your display, allowing mouse clicks to pass straight through so it never interferes with your workspace or games.

---

## Features
*   **Global Grain Overlay:** Physically mimics the "tooth" and pulp variations of high-quality watercolor paper.
*   **Night Sight:** An adjustable warm amber filter designed to reduce blue light fatigue during late-night sessions.
*   **Zero Background Performance Cost:** All mathematical noise tables are generated and cached once during startup, keeping CPU usage at **0%** in the background.
*   **Sleek WinXP UI:** Drag-and-drop custom sliders built using classic Tahoma typography and Windows XP styling cues.
*   **Portable App:** Run the single executable file immediately—no installation or registry dependencies required.

---

## How to Use
1.  Download the latest release zip (`Kagoj_Final.zip`).
2.  Double-click `Kagoj_v1.1.exe` to run.
3.  Adjust the **Opacity**, **Grain**, **Contrast**, and **Night Sight** sliders to your preference.
4.  Toggle **Run on Startup** if you want Kagoj to launch automatically when Windows boots.
5.  Click the red **X** to close the settings window (the grain stays active!).
6.  To quit the app completely, right-click the origami crane tray icon near your clock and select **Exit**.

---

## Development & Compiling
Kagoj is built using **.NET 8** and **WPF**. 

To compile the source code yourself:
1.  Open a terminal inside the project directory.
2.  Run the publish command:
    ```bash
    dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
    ```
3.  Retrieve the single executable file from `bin\Release\net8.0-windows\win-x64\publish\`.

---

## License
Distributed under the **MIT License**. See `LICENSE.txt` for details. 

Created by **studio choccymilk** (2026).
