NEXUFLASH - WINDOWS PROJECT (FIRST BUILD)

What this is
------------
NexuFlash is a lightweight native Windows Forms launcher. Ruffle remains the
Flash emulator/runtime. This avoids embedding a browser and keeps the launcher
small.

Target laptop
-------------
Windows 10 64-bit. The OpenGL option is enabled by default because this project
is aimed at older integrated graphics such as Radeon R2.

IMPORTANT: The ZIP does NOT contain ruffle.exe and is not itself a ready-to-run
EXE. Download Ruffle only from its official page:
https://ruffle.rs/downloads

Setup
-----
1. Download the Windows 64-bit Ruffle desktop application from the official page.
2. Extract its ZIP somewhere permanent, for example:
   C:\Games\NexuFlash\Ruffle\
3. Install the .NET 10 SDK for Windows (needed only to build NexuFlash).
4. Extract this project ZIP.
5. Double-click build_windows.bat.
6. The app will be created at publish\NexuFlash.exe.
7. Run NexuFlash.exe and select the extracted ruffle.exe the first time.
8. Open a .swf file, or drag one onto the NexuFlash window.

Notes
-----
- NexuFlash launches Ruffle with -g gl when OpenGL compatibility is checked.
- The SWF file is passed as a command-line argument; Ruffle handles playback.
- Fullscreen is available inside Ruffle.
- This launcher does not guarantee better game speed than Ruffle itself.
- Some Flash games are not fully supported by Ruffle.
- This project does not include Adobe Flash Player.
- Ruffle is a separate open-source project; see its own license and notices.
