# Desktop · Unity project

Open **Desktop** in Unity Hub. The project targets Unity **2022.3.62f3c1**, the built-in render pipeline and the legacy Input Manager. Open `Assets/GameDesign/Scenes/Campus.unity` and press **Play**. The campus is assembled at runtime, so an empty-looking scene before Play is expected.

Use **游客访问** (guest) for a temporary session or **账号登录** for online login. For saved solo play, choose **离线本地模式** (offline local), enter a nickname and click **下一步** (next). Choose **游戏模式** (game) to enter the 3D campus or **档案模式** (archive) to browse the handbook and procedure cards. Use **H** to meet the guide, **M** for the map and **Tab** for your journal. Press **F1** to release the mouse. A Chinese-capable font is recommended.

To make a player build, install the build module for your target, open Build Settings, check that Campus is enabled and build into a separate folder. This download contains source files. Use the Web package for immediate play without Unity.

The Editor writes profiles under `Accounts` beside Desktop. Player builds use Unity's persistent data directory. The optional chat server is included in the Web download.

The C# checks ran against Unity reference assemblies. Editor play mode and native builds still need device testing.

Send feedback to [tiasnlingye@gmail.com](mailto:tiasnlingye@gmail.com).
