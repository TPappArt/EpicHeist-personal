# Building Epic Heist for the browser (WebGL)

This build is for the free Play page on the Pixelwarp Studios website.
The phone build is unchanged: everything browser-specific only switches on for the WebGL target.

## What is different in the browser build

| Area | Browser behaviour |
|------|-------------------|
| Facebook SDK | Not started (`FacebookManager` is a no-op on WebGL). |
| GameAnalytics | No events are sent (`GameAnalyticsManager` is a no-op on WebGL). |
| Vibration (Nice Vibrations) | Already does nothing off Android/iOS, so no change was needed. |
| Controls | Mouse works like a finger: click and drag for the joystick, click to drop. Keyboard: **WASD or arrow keys** to move, **Space** to drop what you carry. Any key or click dismisses tutorial hints. |
| Saving | Progress is saved to the browser (IndexedDB) after every save, so it survives a reload. |
| Frame rate | The browser sets it (no 120 fps cap). |
| Canvas | Portrait. Fills a phone, and is a tall page in the middle of a wide screen. |
| Graphics | WebGL 2.0 only (URP needs it). Works in current Chrome, Edge, Firefox and Safari 15+. |
| Compression | Gzip with decompression fallback, so it runs on any static host without special server headers. |

## No Unity? Let GitHub build it

`.github/workflows/webgl-build.yml` builds the game on GitHub's servers.

1. Make a free Unity account at https://id.unity.com.
2. On any computer, install Unity Hub (https://unity.com/download) and sign in. The editor itself is not needed.
3. Unity Hub > Preferences (gear) > Licenses > **Add** > **Get a free personal license**.
4. Copy the license file's contents (show hidden files if you can't see the folder):
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
5. Sign out of Unity Hub (this frees the license seat for GitHub).
6. In the GitHub repo: Settings > Secrets and variables > Actions > New repository secret. Add `UNITY_LICENSE` (the file contents), `UNITY_EMAIL` and `UNITY_PASSWORD`.
7. Actions tab > **Build WebGL** > Run workflow. The first run takes 30 to 60 minutes. Download the `EpicHeist-WebGL` artifact from the run page, then continue at step 4 below.

## 1. Install the right Unity

1. Install **Unity Hub**.
2. Install **Unity 2020.1.6f1** (Hub > Installs > Install Editor > Archive, or the Unity download archive).
   Other 2020.x versions will probably work but will re-import and may change files.
3. In the install dialog, tick the **WebGL Build Support** module.
   Already installed? Hub > Installs > the gear icon > Add modules > WebGL Build Support.

## 2. Open the project

1. Clone or pull this repository and check out the branch with these changes.
2. Unity Hub > Open > pick the `Epic-Heist-Early-Build` folder.
3. The first open takes a while (it builds the `Library` folder).

## 3. Build

**Easy way (menu):**

1. In Unity, choose **Pixelwarp > Build WebGL (Play page)** from the top menu.
2. Unity switches the platform to WebGL (slow the first time, it re-imports textures), applies the settings above, and builds.
3. When it finishes, the output folder opens: `Builds/WebGL/EpicHeist`.

**Command line (no editor window):**

Windows (PowerShell):
```powershell
& "C:\Program Files\Unity\Hub\Editor\2020.1.6f1\Editor\Unity.exe" -batchmode -quit `
  -projectPath "C:\path\to\Epic-Heist-Early-Build" `
  -executeMethod WebGLBuilder.BuildFromCommandLine -logFile build-webgl.log
```

macOS:
```bash
"/Applications/Unity/Hub/Editor/2020.1.6f1/Unity.app/Contents/MacOS/Unity" -batchmode -quit \
  -projectPath ~/path/to/Epic-Heist-Early-Build \
  -executeMethod WebGLBuilder.BuildFromCommandLine -logFile build-webgl.log
```

The process exits with code 0 on success. Close the Unity editor first, a project can only be open once.

## 4. Test it locally

Opening `index.html` straight from disk does not work, the browser blocks it. Serve the folder instead:

```bash
cd Builds/WebGL/EpicHeist
python -m http.server 8000
```

Then open http://localhost:8000. Check that:

- The game loads and reaches the main menu (first run goes straight into the intro level).
- WASD / arrows move the thief, and click-and-drag works too.
- Picking up loot, carrying, and dropping with Space or a click all work.
- After finishing a level, reloading the page keeps your money and progress.

## 5. Put it on the Play page

Upload the whole `Builds/WebGL/EpicHeist` folder (`index.html`, `style.css`, `comic.js`, `comic/`, `Build/`) to the site, for example at `/play/epic-heist/`.
Then embed it on the Play page:

```html
<iframe src="/play/epic-heist/index.html"
        width="540" height="960"
        style="border:0; max-width:100%; aspect-ratio:9/16; height:auto;"
        allow="autoplay; fullscreen" loading="lazy"
        title="Epic Heist"></iframe>
```

The build is roughly tens of MB, so a "Click to play" cover that loads the iframe on click keeps the page fast.

## Troubleshooting

- **Errors mentioning `Facebook` during the build:** open Facebook > Edit Settings once so the SDK creates its settings, then build again. If it still fails, send the Console output back to the thread.
- **Pink / missing materials:** make sure the graphics API list for WebGL holds only WebGL 2.0 (the build menu sets this).
- **"Out of memory" in the browser:** raise `PlayerSettings.WebGL.memorySize` in `Assets/Editor/WebGLBuilder.cs` (currently 256 MB).
- **Game loads but does not react to keys:** click the game once so the canvas has keyboard focus.

## Adding levels, clothes and story

- **Levels 10 to 15:** `Assets/Scripts/Levels/LevelCatalog.cs`. Each one picks a building, a room from an existing level for each corner of it, hazards, colours and goals. Keep the goals that need van space at 3 or fewer.
- **Places on the map:** `Assets/Scripts/Locations/LocationCatalog.cs`: name, jobs, and where the pin sits. Jobs come strictly one after the other, and a place opens when every job of the one before is done. `Tools/Models/city_map.py` draws the map itself, the game draws the route on it.
- **Noise:** `Assets/Scripts/Levels/NoiseBudget.cs` works out for every level how much noise fills the bar, from the loot and from how far along the story the job is. Later jobs expect character upgrades (10 in the last one). New levels need no number. A preview logs what the goals take with the expected upgrades and without any.
- **Cameras and motion sensors:** `b.camera` and `b.sensor` in the building scripts. Run `python3 check_security.py` in `Tools/Models` afterwards: it says for each of them whether it watches the way to the loot, and whether a careful player still gets past.
- **Buildings (levels 16 and up):** laid out in `Tools/Models/buildings.py`. Run `python3 buildings.py` there to write `Assets/Resources/Buildings`, or `python3 buildings.py /tmp/b_` to also render pictures of them.
- **Flats, shops, offices, gang houses and special jobs (levels 19 to 33):** laid out in `Tools/Models/city_buildings.py`, with their props in `props_city.py`. `python3 check_buildings.py` reports loot nobody can reach, furniture that overlaps and guards that walk through things.
- **Speech bubbles:** the words are in `Assets/Scripts/Buildings/BanterLines.cs`, who speaks when is in `Banter.cs`. `Tools/Models/bubbles.py` draws the bubbles.
- **Comics:** `Tools/Models/trailer.py` renders the panels (`python3 trailer.py shots`, then `python3 trailer.py pack`). The one after loading is in that file, the ones of the story are in `story_panels.py`. Layout, timing and entrances are the lists at the top of `Assets/WebGLTemplates/EpicHeist/comic.js`. `StoryCatalog.ComicAfter` says which job brings which comic.
- **Loading page:** `Assets/WebGLTemplates/EpicHeist/index.html` and `style.css`.
- **Clothes:** `Assets/Scripts/Wardrobe/WardrobeCatalog.cs`, plus a picture in `Assets/Resources/WardrobeIcons`. The list `byLevel` there puts one piece on every floor.
- **Shop:** `Gear.cs` and `Decor.cs` in `Assets/Scripts/Locations`. Clothes that were not found yet are sold too, `WardrobeCatalog.PriceOf` has their prices.
- **Stars:** `Assets/Scripts/Locations/Stars.cs`.
- **Models:** `Tools/Models/clothes.py` and `props.py` write `Assets/Resources/Models`; `icons.py` renders the pictures. Pictures need Blender's Python module (`pip install bpy`).
- **Fingers' skills and prices:** `Assets/Scripts/Locations/Crew.cs`.
- **Loot prices:** `Assets/Scripts/LootPrices.cs` for everything at once, `LootCatalog.cs` for the newer loot.
- **Story:** `Assets/Scripts/Levels/StoryCatalog.cs`: the card before each level, and the talk in the hideout after it. `python3 trailer.py faces` renders the heads of the people who talk.

To look at one level, add to the address of the game (nothing is saved in this mode):

- `?level=12` opens level 12.
- `?level=12&clothes=door` puts the hidden clothes just inside the front door.
- `?level=12&clothes=all` fills the wardrobe.
- `?level=16&crew=all` brings Fingers along with all his skills. 16 is the bank, 17 the prison, 18 the castle, 19 to 21 the flats, 22 to 24 the shops, 25 to 27 the offices, 28 to 30 the gang houses, 31 the power plant, 32 the museum, 33 the police station.
- `&calm=1` with a level makes guards and cameras ignore you, and shows your position and the noise in the console.
- `?hideout=3` opens the hideout with the first three places on the map finished. The comic after loading is left out in all of these.
- `?hideout=3&talk=17` shows what comes after level 17: its comic, the stars and the talk. `&decor=all` furnishes the garage.

The browser console then lists every item of loot with its number and how close the player can get to it. Anything above about 0.75 cannot be picked up.

Pushing to `main` updates the live game. Running the "Build WebGL" action on another branch puts the result on the `webgl-preview` branch instead.

## Files changed for WebGL

- `Assets/Editor/WebGLBuilder.cs` — build menu, command line entry point, and WebGL player settings.
- `Assets/Plugins/WebGL/WebGLFileSync.jslib` — flushes the save file to IndexedDB.
- `Assets/Scripts/SDK/FacebookManager.cs`, `GameAnalyticsManager.cs` — disabled on WebGL.
- `Assets/Scripts/Player/PlayerController.cs`, `GameManager.cs`, `Tutorial/Gameplay/GameplayTutorialManager.cs` — keyboard controls.
- `Assets/Scripts/Global/Data/DataManager.cs` — calls the save flush.
- `Assets/Scripts/Global/StartupSceneManager.cs` — browser frame rate, and waits for the comic (`Assets/Plugins/WebGL/Comic.jslib`).
- `ProjectSettings/ProjectSettings.asset` — portrait canvas, WebGL 2 only, memory, decompression fallback.

The same recipe applies to Cousin Jimmy and SpyTest (MrGunLike).
