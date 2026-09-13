icodraw - Icon Drawing Program
================================
Developer: ExEintel
Platform: Windows (requires .NET 10)
Language: C#

Description
-----------
icodraw is a pixel-art icon editor. It provides four drawing modes:

  - 16x16 Pixel Editor  - Create small icons
  - 32x32 Pixel Editor  - Create medium icons
  - 64x64 Pixel Editor  - Create large icons
  - Full Paint          - Freehand drawing on a square canvas

Usage
-----
Run icodraw.exe from the command line. A menu will appear:

  0 - Exit
  1 - 16x16 Pixel Editor
  2 - 32x32 Pixel Editor
  3 - 64x64 Pixel Editor
  4 - Full Paint

Type the number and press Enter to open the corresponding editor.

Pixel Editor Controls
---------------------
  - Left-click : Paint pixel with selected color
  - Right-click: Erase pixel (set to white)
  - Pick Color : Opens a color picker dialog
  - Save PNG   : Saves the icon as a PNG file
  - Clear      : Resets all pixels to white

Full Paint Controls
-------------------
  - Left-click : Draw with selected color
  - Right-click: Erase (draw with white)
  - Pick Color : Opens a color picker dialog
  - Pen size   : Adjust brush thickness (1-50)
  - Save PNG   : Saves the painting as a PNG file
  - Clear      : Clears the entire canvas

File Format
-----------
All images are saved as 32-bit PNG files.
Pixel editor exports at the exact icon resolution (e.g. 16x16, 32x32, 64x64).
Full paint exports at 600x600 pixels.

System Requirements
-------------------
  - Windows 10 / 11
  - .NET 10 Runtime or SDK
    (https://dotnet.microsoft.com/download)

Project Structure
-----------------
  icodraw.exe          - Application executable
  Readme.txt           - This file
  source/
    icodraw.csproj     - Project file
    Program.cs         - Entry point with console menu
    PixelEditorForm.cs - Pixel grid editor form
    PaintForm.cs       - Freehand drawing form


All write Ai DeepSeek V4 . 
