# Ninshiki

A WIP tool for learning Japanese. Inspired by [YomiNinja](https://github.com/matt-m-o/YomiNinja) and [Capture2Text](https://capture2text.sourceforge.net/). "Powered" by WinUI 3.

> [!NOTE]
> Binaries are not provided at the moment (blame Microsoft). Also only Windows 11 is supported (blame me and also Microsoft :3).

![demo (selection overlay)](<docs/images/Screenshot 2025-12-14 200925.png>)

![demo (results window)](<docs/images/Screenshot 2025-12-14 200959 cropped.png>)

![demo (details)](<docs/images/Screenshot 2025-12-14 201013 cropped.png>)

![demo (options)](<docs/images/Screenshot 2025-12-14 201036 cropped.png>)

## Building

1. Follow steps 1 and 2 described in the official [WinUI installation guide](https://learn.microsoft.com/en-us/windows/apps/get-started/start-here?tabs=manual).
2. Clone this repo.
3. Open it in Visual Studio.
4. Click `Build` > `Deploy Solution`. VS will build and install the app.
5. Ninshiki can now be found in the Start Menu.

## How to use

1. Launch the app, wait until the initialization window goes away.
2. Press `Ctrl` + `Shift` + `Q` to open the text selection overlay.

   2.1. Hold and drag `LMB` to select an area.

   2.2. Alternatively, press `ESC`/`RMB`/`Ctrl` + `Shift` + `Q` to cancel selection.

3. After an area is selected, a Recognition Results window will open.

   3.1. Hover over the words to see detailed info.

   3.2. Click the Copy button to copy the full sentence to clipboard.

   3.3. Click the Options button to see the available options.

4. To exit Ninshiki, right-click the tray icon and click `Exit Ninshiki`.

## Tech Stack & Credits

### OCR

[`Windows.Media.Ocr`](https://learn.microsoft.com/en-us/uwp/api/windows.media.ocr) - an OCR engine. Part of the Windows Runtime API.

### Text Analysis

[`Lucene.Net.Analysis.Kuromoji`](https://www.nuget.org/packages/Lucene.Net.Analysis.Kuromoji) - used for text tokenization and part-of-speech detection. Apache License. Part of [Lucene.NET](https://lucenenet.apache.org/).

[`Wacton.Desu`](https://github.com/waacton/Desu) - a C# wrapper for the [JMdict](https://www.edrdg.org/wiki/index.php/JMdict-EDICT_Dictionary_Project) dictionary and related projects. CC-BY-SA-4.0 license.

[`JmdictFurigana`](https://github.com/Doublevil/JmdictFurigana) - a furigana dictionary. CC-BY-SA-4.0 license.

### Interface

[`WinUI 3`](https://github.com/microsoft/microsoft-ui-xaml) - UI framework. MIT License.

[`NotifyIconEx`](https://github.com/lemutec/NotifyIconEx) - tray icon. MIT License.

[`GlobalHotKeys.Windows`](https://github.com/8/GlobalHotKeys) - hotkeys. WTFPL license.

[`WinUIEx`](https://dotmorten.github.io/WinUIEx/) WinUI 3 extensions. MIT License.

### Dictionary

[`JMdict`](https://www.edrdg.org/wiki/index.php/JMdict-EDICT_Dictionary_Project) via `Wacton.Desu` and `JmdictFurigana`. CC-BY-SA-4.0 license.
