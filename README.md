# Qinghe University · A Freshman's Notebook

What do you say to a teacher when two submitted assignments show up as zero? At Qinghe University, you can practice that conversation, find the right office and work out when to visit.

Explore a fictional Chinese university in first person, or look up a procedure on your phone. The game and handbook use **Simplified Chinese**. This guide includes English translations of the main controls and menu labels.

![Qinghe's central walkway and clock tower in the web game](Docs/campus.jpg)

## Choose a download

**For the quickest start, download the Web ZIP**, extract it and open `Web/index.html` in Edge or Chrome. Solo play needs no account or installation.

| Edition | Download | What you get | How to start |
| --- | --- | --- | --- |
| Web | [Web ZIP](https://github.com/tiasnlingye-cell/Unity-3D-game-design/raw/refs/heads/main/Downloads/Qinghe-Web.zip) | 3D browser game, mobile companion and optional local chat server | Open `Web/index.html` in a desktop browser with WebGL |
| Mobile | [Mobile ZIP](https://github.com/tiasnlingye-cell/Unity-3D-game-design/raw/refs/heads/main/Downloads/Qinghe-Mobile.zip) | Lightweight 2D handbook, search, practice and favorites | Open `Mobile/index.html` in a browser |
| Desktop | [Desktop ZIP](https://github.com/tiasnlingye-cell/Unity-3D-game-design/raw/refs/heads/main/Downloads/Qinghe-Desktop.zip) | Unity source project for editing and building | Add `Desktop` to Unity Hub and follow the [Unity guide](Desktop/README.md) |

Extract the entire package before opening it. The desktop package requires Unity. The mobile edition runs in a browser. Prebuilt Windows, Android and iOS apps are not included.

## Your first campus visit

Choose **游客访问** (guest) to try the game without saving, **离线本地模式** (offline local) to keep progress by nickname, or **账号登录** (account login) for optional friend chat. Then choose **档案模式** (archive) to browse the handbook and procedure cards, or **游戏模式** (game) to enter the 3D campus. You can return from the archive to the mode selector.

1. Choose **离线本地模式** (offline local), enter a nickname and click **下一步** (next). Choose **游戏模式** (game) to enter the 3D campus. You start in dorm room 301.
2. Press **H** to meet **果冻橙子** (Jelly Orange), the little cloud with an orange leaf. Press **1** to see the next step for **差了四分** (Four Points Short).
3. Open the map with **M** and choose **一号教学楼** (Teaching Building 1). At the door, press **E**, choose **2F** and enter **201**.
4. Walk to **李老师** (Teacher Li) and press **E**. Try explaining which assignments you submitted. If the teacher is away, use **T** when prompted to jump to the next available time.
5. Follow the next objective in your journal. When you finish a case, use its procedure card to review the documents, people and deadlines.

The campus uses four time slots per day. Choosing an earlier slot advances to the next day. A building can be open while a teacher is away.

## What to try next

**Free exploration** lets you visit buildings from the map. **Training** adds first visits on foot, office selection and document checks. Switch with **Tab → 切到办事训练**. The modes keep separate progress and share favorites.

The four chapters cover arrival, study, daily life and personal development. Try a timetable conflict, a lost parcel or a scholarship review. There are **20 playable cases**, **102 handbook entries** and **40 practice questions**. The guide searches local content. Try **校园卡丢了** (lost campus card) or **转专业** (change major).

| Jelly Orange in the Web edition | Mobile handbook |
| --- | --- |
| <img src="Docs/wheel.jpg" alt="Six numbered guide actions around Jelly Orange" width="640"> | <img src="Docs/mobile.jpg" alt="Searching for a military training uniform in the handbook" width="180"> |

## Default 3D controls

| Key | Action |
| --- | --- |
| W A S D · Shift | Walk · Move faster |
| Mouse · F1 | Look around · Release or capture the pointer |
| E · F | Interact · Change floors or leave a building |
| M · Tab | Campus map · Journal, time, settings and saves |
| T | Jump to the next available appointment when prompted |
| H, then 1–6 | Next step, handbook, search, conversation, office directory, favorites and review |
| F3 · Esc | Toggle the exploration HUD · Go back or pause |

If the pointer stays free, click the game view. Switch to English keyboard input for shortcuts. On small screens the Web edition opens the [mobile handbook](Mobile/README.md). Append `?desktop` to the page URL to keep the 3D view.

## Saves and optional chat

- **Solo play** saves progress locally by nickname. In the Web edition use **Tab → 设置与存档 → 导出 JSON** to export progress before changing browsers, switching from a local file to the server or clearing site data. Use **导入 JSON** to import it.
- **交谈** is scripted character dialogue. **好友聊天** is messaging between real players. To test it, use Node.js 24 and run `node Server/server.cjs` from the Web package root, or run `Start-Local-Server.cmd` on Windows. Open [the local game](http://127.0.0.1:17326/), choose **账号登录**, then register two test accounts in separate browser profiles. Add a friend and accept the invitation.
- The server listens on the local computer by default. It stores messages in readable form in `Accounts/Server/campus.sqlite`. Use a unique test password and keep personal information out of chat. Game progress stays on the device. See the [Web guide](Web/README.md) for details.

## Project and testing

- [Desktop](Desktop/) targets Unity 2022.3.62f3c1. Open `Assets/GameDesign/Scenes/Campus.unity`. The campus appears when you press Play.
- [Web](Web/) uses [Three.js](Web/vendor/LICENSE.txt). [Mobile](Mobile/) includes its own local assets. [Server](Server/) provides optional accounts and messaging.
- [Content](Content/) holds the shared school data, cases, handbook, search terms, exercises and references. From the full repository, run `./Check/run.ps1` in PowerShell with .NET 8 to check the C# logic and regenerate client data. The first run downloads Unity reference assemblies.
- [Check](Check/) also contains browser tests. With Node.js 24, Playwright and Edge available, run `node Check/release.cjs` after the C# checks.

The browser tests cover all 20 cases, 24 sample searches, profile recovery and two-player messaging. Mobile testing used a simulated 390 × 844 viewport. Unity Editor play mode, native builds and physical phones still need verification.

The campus, characters and schedules are fictional. Procedures draw on [public university and government references](Content/Sources/index.json). Always check your own university's current instructions.

## Feedback

Email [tiasnlingye@gmail.com](mailto:tiasnlingye@gmail.com) with bug reports, feature requests or a campus situation you would like to practice. Include your edition, device, browser or Unity version, the steps you took and what you expected to happen. Please remove personal details from screenshots.

## The mixing of language

Due to we have none laguage project,the Chinese is our standard.
