# Desktop · Unity project

Open **Desktop** in Unity Hub. The project targets Unity **2022.3.62f3c1**, the built-in render pipeline and the legacy Input Manager. Open `Assets/GameDesign/Scenes/Campus.unity` and press **Play**. The campus is assembled at runtime, so an empty-looking scene before Play is expected.

Choose **本地档案** (local profile), enter a nickname and select **进入校园** (enter campus). Use **H** to meet the guide, **M** for the map and **Tab** for your journal. Press **F1** to release the mouse. A Chinese-capable font is recommended.

To make a player build, install the build module for your target, open Build Settings, check that Campus is enabled and build into a separate folder. This download contains source files. Use the Web package for immediate play without Unity.

The Editor writes profiles under `Accounts` beside Desktop. Player builds use Unity's persistent data directory. The optional chat server is included in the Web download.

The C# checks ran against Unity reference assemblies. Editor play mode and native builds still need device testing.

Send feedback to [tiasnlingye@gmail.com](mailto:tiasnlingye@gmail.com).
