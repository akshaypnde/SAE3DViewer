# 3D Model Viewer

A simple OpenGL-based 3D model viewer implementing a complete render pipeline with texturing, lighting, camera controls, and a skybox.

## Features

### Required Features (Implemented)
- ✅ **Application Window**: GLFW-based windowing system
- ✅ **Programmable Render Pipeline**: Custom vertex and fragment shaders
- ✅ **Structured Architecture**: Modular design with separate classes for Shader, Camera
- ✅ **Textured 3D Model**: Renders a textured cube with proper UV mapping
- ✅ **Lighting System**: Phong lighting with ambient, diffuse, and specular components
- ✅ **Movable Camera**: FPS-style camera with WASD movement and mouse look
- ✅ **Skybox**: Cubemap-based skybox for environmental depth

## Requirements

- C++ compiler (C++17 or later)
- CMake 3.10+
- OpenGL 3.3+
- GLFW3
- GLM (OpenGL Mathematics)

## Installation

### Ubuntu/Debian
```bash
sudo apt update
sudo apt install -y cmake libglfw3-dev libglm-dev libgl1-mesa-dev
```

### Windows 10 / 11

Two toolchain options are described below. **MSYS2** is recommended for the
closest Linux-like workflow; **Visual Studio + vcpkg** is the more
Windows-native approach.

---

#### Option A – MSYS2 / MinGW-w64 (Recommended)

1. **Install MSYS2**
   Download and run the installer from <https://www.msys2.org/>.

2. **Open the MINGW64 shell** (search *MSYS2 MINGW64* in the Start menu).

3. **Install dependencies**
   ```bash
   pacman -Syu
   pacman -S mingw-w64-x86_64-toolchain mingw-w64-x86_64-cmake \
             mingw-w64-x86_64-glfw mingw-w64-x86_64-glm \
             mingw-w64-x86_64-ninja
   ```

4. **Build** using Ninja (see *Building* below).

   > **Important:** Always use the *MSYS2 MINGW64* shortcut, not *MSYS2 MSYS*. The prompt must show `MINGW64`. In the MSYS shell, `gcc` and `cmake` will not be found.

5. **Run** from the MinGW64 shell:
   ```bash
   cd build
   ./3DViewer.exe
   ```

---

#### Option B – Visual Studio 2022 + vcpkg

1. **Install Visual Studio 2022** (Community is free).
   During setup, select the **Desktop development with C++** workload.

2. **Install vcpkg**
   ```powershell
   git clone https://github.com/microsoft/vcpkg.git C:\vcpkg
   C:\vcpkg\bootstrap-vcpkg.bat
   ```

3. **Install dependencies**
   ```powershell
   C:\vcpkg\vcpkg.exe install glfw3 glm --triplet x64-windows
   ```

4. **Build** using the vcpkg toolchain (see *Building* below for the extra
   `-DCMAKE_TOOLCHAIN_FILE` flag).

5. **Run** from PowerShell or Command Prompt — the executable is placed in
   `build\Release\` or `build\Debug\` depending on the build type:
   ```powershell
   cd build\Release
   .\3DViewer.exe
   ```

---

### Building

#### Linux
```bash
mkdir build
cd build
cmake ..
make        # or: cmake --build .
```

#### MSYS2 / MinGW64
```bash
mkdir build
cd build
cmake .. -G Ninja
cmake --build .
```

> **Stale cache?** If cmake complains that the generator does not match a previous run, delete the cache and retry:
> ```bash
> rm CMakeCache.txt && rm -rf CMakeFiles
> cmake .. -G Ninja
> cmake --build .
> ```

#### Visual Studio / vcpkg (PowerShell)
```powershell
mkdir build
cd build
cmake .. -DCMAKE_TOOLCHAIN_FILE=C:\vcpkg\scripts\buildsystems\vcpkg.cmake
cmake --build . --config Release
```

> **Note – shaders & resources:** The build system copies `shaders/` and
> `resources/` next to the executable automatically after every build, so
> the viewer always finds them regardless of where CMake places the binary.

## Running the Application

### Linux / MSYS2

From the project root:
```bash
cd build
./3DViewer        # Linux
./3DViewer.exe    # Windows (MSYS2)
```

### Visual Studio build

```powershell
cd build\Release
.\3DViewer.exe
```

### What to Expect

When you run the application, you should see:
- A 1280x720 window titled "3D Material Viewer"
- Five objects in a scene: a textured cube, rough/metallic spheres and cubes, and a semi-transparent glass cube
- A skybox in the background
- Phong shading with ambient, diffuse, and specular components

**Note:** The mouse cursor will be captured by the window. Use ESC to exit.

### Troubleshooting

If the application doesn't run:
- **Black screen**: Ensure OpenGL 3.3+ drivers are installed (update your GPU drivers)
- **Shader errors**: The build copies `shaders/` automatically; if missing, re-run the build step
- **Missing textures**: Same as above — re-run the build so `resources/` is copied
- **Build errors on Linux**: Make sure all dependencies are installed (see *Ubuntu/Debian* section)
- **Build errors on Windows (MSYS2)**: Ensure you are using the *MINGW64* shell, not the default MSYS shell (the prompt must show `MINGW64`). Use `-G Ninja` as the cmake generator.
- **`CMakeCache.txt` path mismatch** (e.g. *source does not match the source used to generate cache*): The build directory was configured from a different machine or shell. Delete `build/CMakeCache.txt` and `build/CMakeFiles/`, then re-run cmake.
- **Build errors on Windows (vcpkg)**: Verify the `-DCMAKE_TOOLCHAIN_FILE` path is correct and that `glfw3` and `glm` were installed for the `x64-windows` triplet
- **`glfw3Config.cmake` not found (vcpkg)**: Re-run the cmake command with the toolchain flag

## Controls

- **W/A/S/D**: Move camera forward/left/backward/right
- **Mouse**: Look around
- **Mouse Scroll**: Zoom in/out
- **ESC**: Exit application

## Project Structure

```
3DViewer/
├── CMakeLists.txt          # Build configuration
├── src/
│   ├── main.cpp            # Application entry point
│   ├── glad.c              # OpenGL function loader
│   ├── Shader.cpp          # Shader management
│   └── Camera.cpp          # Camera system
├── include/
│   ├── glad/               # OpenGL headers
│   ├── KHR/                # Khronos platform headers
│   ├── stb_image.h         # Image loading library
│   ├── Shader.h            # Shader class header
│   └── Camera.h            # Camera class header
├── shaders/
│   ├── model.vs            # Model vertex shader
│   ├── model.fs            # Model fragment shader (Phong lighting)
│   ├── skybox.vs           # Skybox vertex shader
│   └── skybox.fs           # Skybox fragment shader
└── resources/
    ├── textures/           # Model textures
    └── skybox/             # Skybox cubemap textures
```

## UML – Architekturdiagramm

```
+-------------------------------------------------------------+
|                        main.cpp                             |
|   (Einstiegspunkt, Render-Loop, Input-Callbacks)            |
|                                                             |
|   +------------------+     +------------------+            |
|   |   Shader         |     |   Camera         |            |
|   |  (modelShader)   |     |                  |            |
|   +------------------+     +------------------+            |
|   |   Shader         |                                     |
|   |  (skyboxShader)  |                                     |
|   +------------------+                                     |
+-------------------------------------------------------------+
         |                          |
         v                          v
+------------------+     +------------------+
|  Shader-Klasse   |     |  Camera-Klasse   |
+------------------+     +------------------+
| + ID: uint       |     | + Position       |
| + use()          |     | + Front          |
| + setBool()      |     | + Up / Right     |
| + setInt()       |     | + Yaw / Pitch    |
| + setFloat()     |     | + Zoom           |
| + setVec3()      |     +------------------+
| + setMat4()      |     | + GetViewMatrix()|
| - checkErrors()  |     | + ProcessKeyboard|
+------------------+     | + ProcessMouse   |
         |               | + ProcessScroll  |
         v               | - updateVectors()|
+------------------+     +------------------+
|   GLSL Shader    |              |
|   Programme      |              v
+------------------+     +------------------+
|  model.vs        |     |  GLFW Callbacks  |
|  model.fs        |     +------------------+
|  skybox.vs       |     | mouse_callback() |
|  skybox.fs       |     | scroll_callback()|
+------------------+     | processInput()   |
                         +------------------+

Datenfluss im Render-Loop:
+----------+     +-----------+     +------------+     +--------+
|  Input   | --> |  Camera   | --> |   Shader   | --> |  GPU   |
| (WASD,   |     | (View-    |     | (Uniforms  |     | (Draw  |
|  Maus)   |     |  Matrix)  |     |  setzen)   |     |  Call) |
+----------+     +-----------+     +------------+     +--------+

Textur-Pipeline:
+-----------+     +-----------+     +-------------+
| Bild-     |     |  OpenGL   |     | Fragment-   |
| datei     | --> | Textur-   | --> | Shader      |
| (.jpg)    |     | Objekt    |     | (sampler2D) |
+-----------+     +-----------+     +-------------+

Skybox-Pipeline:
+-----------+     +------------+     +-------------+
| 6x Cubemap|     |  OpenGL    |     | Fragment-   |
| Texturen  | --> | Cubemap    | --> | Shader      |
| (.jpg)    |     | Objekt     |     |(samplerCube)|
+-----------+     +------------+     +-------------+
```

## Hauptkomponenten (Beschreibung auf Deutsch)

### `Shader` (Shader.h / Shader.cpp)
Die `Shader`-Klasse liest GLSL-Quellcode aus Dateien, kompiliert Vertex- und Fragment-Shader und verknüpft sie zu einem OpenGL-Shader-Programm. Sie stellt typsichere `set*()`-Methoden bereit, mit denen Uniform-Variablen bequem an den Grafikprozessor übergeben werden können.

### `Camera` (Camera.h / Camera.cpp)
Die `Camera`-Klasse implementiert eine FPS-artige Kamera auf Basis von Euler-Winkeln (Yaw und Pitch). Sie verarbeitet Tastatur-, Maus- und Scrolleingaben und berechnet daraus die View-Matrix über `glm::lookAt`, die dann an die Shader weitergegeben wird.

### `main.cpp` – Anwendungskern
`main.cpp` ist der zentrale Einstiegspunkt der Anwendung: Er initialisiert das GLFW-Fenster, lädt OpenGL-Funktionen über GLAD, richtet VAOs/VBOs und Texturen ein und führt den Render-Loop aus. Hier werden auch alle Input-Callbacks registriert sowie die Beleuchtungsparameter (Lichtposition, Lichtfarbe) pro Frame an die Shader übergeben.

### `model.vs` / `model.fs` – Modell-Shader
Der Vertex-Shader transformiert Vertexpositionen und Normalen in den Welt- und Clip-Raum und reicht Texturkoordinaten weiter. Der Fragment-Shader berechnet das Phong-Beleuchtungsmodell (Ambient, Diffuse, Specular) und multipliziert das Ergebnis mit der Texturfarbe.

### `skybox.vs` / `skybox.fs` – Skybox-Shader
Der Skybox-Vertex-Shader entfernt die Translationskomponente der View-Matrix, sodass die Skybox immer in unendlicher Ferne erscheint, und setzt den Tiefenwert auf 1.0, damit sie stets hinter allen anderen Objekten gerendert wird. Der Fragment-Shader samplet eine Cubemap-Textur anhand der Positionsrichtung und erzeugt so eine nahtlose 360°-Umgebung.

### `stb_image.h` – Bildlade-Bibliothek
`stb_image` ist eine Header-only-Bibliothek, die das Laden von Bilddateien (JPEG, PNG u. a.) in Pixeldaten übernimmt. Sie wird sowohl für das Laden der Modell-Textur als auch der sechs Skybox-Cubemap-Faces verwendet.

### `glad.c` / `glad/` – OpenGL Function Loader
GLAD lädt zur Laufzeit die plattformspezifischen OpenGL-Funktionszeiger und macht damit alle modernen OpenGL-Funktionen verfügbar. Ohne GLAD wären die meisten `gl*()`-Aufrufe unter Windows und Linux nicht auflösbar.

## Shader und Beleuchtung

### Modell-Vertex-Shader (`model.vs`)

Jeder Vertex bringt drei Attribute mit: Position (`aPos`), Flächennormale (`aNormal`) und Texturkoordinate (`aTexCoords`). Der Shader wendet drei Matrixtransformationen an:

- **Model-Matrix** – platziert das Objekt im Weltkoordinatensystem (Rotation, Translation, Skalierung)
- **View-Matrix** – transformiert in den Kameraraum (was die Kamera tatsächlich sieht)
- **Projection-Matrix** – erzeugt perspektivische Verzerrung (nahe Objekte erscheinen größer)

Die Fragmentposition `FragPos` wird im **Weltraum** berechnet, nicht im Clip-Space, damit der Fragment-Shader die echten Abstände für die Lichtberechnung nutzen kann. Die Normale wird mit `transpose(inverse(model))` transformiert – das ist notwendig, weil eine einfache Model-Matrix die Normalen bei nicht-uniformer Skalierung verzerren würde.

### Modell-Fragment-Shader (`model.fs`) – Phong-Beleuchtung

Hier findet die eigentliche Lichtberechnung statt. Das klassische **Phong-Reflexionsmodell** besteht aus drei Komponenten:

```
Endfarbe = (Ambient + Diffuse + Specular) × Texturfarbe
```

**1. Ambient** (`ambientStrength = 0.2`)
Konstantes Grundlicht, das auf jede Fläche wirkt, unabhängig von ihrer Ausrichtung. Simuliert indirektes Streulicht aus der Umgebung, sodass keine Fläche vollständig schwarz bleibt.

**2. Diffuse**
Das eigentliche Richtungslicht. Berechnet über `dot(normal, lightDir)`: Flächen, die dem Licht zugewandt sind, erscheinen heller; abgewandte Flächen erhalten kein Licht (`max(..., 0.0)` verhindert negative Werte). Diese Komponente verleiht dem Modell seine dreidimensionale Wirkung.

**3. Specular** (`specularStrength = 0.5`, Glanzexponent = `32`)
Der Glanzpunkt auf der Oberfläche. Der Lichtstrahl wird über die Normale gespiegelt (`reflect()`), dann wird der Winkel zur Blickrichtung gemessen. `pow(..., 32)` steuert die Schärfe des Glanzpunkts – ein höherer Wert erzeugt einen engeren, intensiveren Glanz.

### Skybox-Shader (`skybox.vs` / `skybox.fs`)

**Vertex-Shader:** Die Translation wird aus der View-Matrix entfernt (nur die Rotationsanteile bleiben), sodass die Skybox sich nie mit der Kamera mitbewegt und immer unendlich weit entfernt wirkt. Der Trick `gl_Position = pos.xyww` setzt den Tiefenwert zwangsweise auf 1.0 (die hintere Clipping-Ebene), damit die Skybox immer hinter allen anderen Objekten gerendert wird.

**Fragment-Shader:** Samplet eine `samplerCube`-Textur anhand des 3D-Richtungsvektors der Position. Die sechs Cubemap-Faces (rechts, links, oben, unten, vorne, hinten) werden von OpenGL nahtlos zu einer 360°-Umgebung zusammengefügt.

### Render-Reihenfolge

```
1. Tiefentest aktivieren (GL_DEPTH_TEST)
2. Szene leeren (Farb- und Tiefenpuffer)
3. Modell zeichnen  <-- Phong-Beleuchtung + Textur
4. Skybox zeichnen  <-- Tiefenfunktion auf GL_LEQUAL setzen,
                        damit Skybox bei Tiefe 1.0 noch sichtbar ist
5. Tiefenfunktion zurücksetzen (GL_LESS)
```

## Extending the Project

The project is designed for extensibility. Possible enhancements:

- Load 3D models from files (OBJ, FBX)
- Multiple light sources
- Different material properties (metallic, rough, etc.)
- Normal mapping
- Post-processing effects
- Shadow mapping
- PBR (Physically Based Rendering)

## License

Educational project for game development coursework.

## Author

Created as part of a game development course project.
