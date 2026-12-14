using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI : MonoBehaviour
    {
        enum Mode { Walk, Journal, Floors, Talk, Notice, Map, Side, Login, GuideWheel, Study }
        Mode mode;
        Session session;
        WorldView world;
        Walker player;
        Progress Data => session.data;
        Site nearby;
        Conversation line;
        string face = Faces.Calm, speech, prompt;
        bool retry;
        bool hideHud;
        Font font;
        float width, height, scale;
        GUIStyle text, button;
        public void Init(Session state, WorldView view, Walker walker)
        {
            gameObject.AddComponent<CampusSound>();
            session = state; world = view; player = walker;
            font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC", "SimHei", "Arial" }, 20);
            Refresh(null);
            Set(Mode.Login);
        }
        void Set(Mode next)
        {
            mode = next; confirmStep = 0; binding = -1;
            Time.timeScale = next == Mode.Walk ? 1 : 0;
            if (next == Mode.Floors) shown = session.Room ?? FloorPlan.Find(nearby.id + "1");
            ApplyMouse();
            if (next != Mode.Talk) face = Faces.Calm;
        }
        void Refresh(Site entrance)
        {
            nearby = entrance;
            if (entrance != null && System.Array.IndexOf(Data.visited, entrance.id) < 0)
            {
                System.Array.Resize(ref Data.visited, Data.visited.Length + 1);
                Data.visited[Data.visited.Length - 1] = entrance.id; LocalSave.Write(Data);
            }
            world.Build(session, player.Eye);
            if (session.Room != null) player.Place(0, -4);
            else if (entrance != null) player.Place(entrance.x, entrance.z - 3);
            else player.Place(0, -8);
            Set(Mode.Walk);
            prompt = null;
            if (session.Room?.person != null && session.Present == null) { shown = session.Room; Set(Mode.Floors); }
        }
        bool freeMouse;
        void ApplyMouse()
        {
            bool capture = mode == Mode.Walk && !freeMouse;
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }
        void OnApplicationFocus(bool focused)
        {
            if (!focused && mode == Mode.Walk && session != null) Set(Mode.Side);
            if (focused) ApplyMouse();
        }
        void OnDestroy()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            chat.Dispose();
            if (cloud != null) Destroy(cloud);
        }
        int NextTaskHour()
        {
            var goal = Data.Current(Data.selected);
            if (goal == null) return 0;
            return Schedule.Next(System.Array.Find(FloorPlan.Rooms, r => r.person == goal.person), Data.hour);
        }
        void Update()
        {
            PollFriends(); player.smooth = Data.motion; Performance();
            if (mode == Mode.Login || binding >= 0) return;
            if (Pressed(KeyCode.F3)) hideHud = !hideHud;
            if (Input.GetKeyDown(KeyCode.Escape)) Set(mode == Mode.Walk ? Mode.Side : Mode.Walk);
            else if (mode == Mode.GuideWheel) GuideKeys();
            else if (mode == Mode.Walk)
            {
                if (Pressed(KeyCode.T) && NextTaskHour() != 0 && NextTaskHour() != Data.hour) Jump(NextTaskHour());
                else if (Pressed(KeyCode.F1)) { freeMouse = !freeMouse; ApplyMouse(); }
                else if (Pressed(KeyCode.H)) OpenGuide(0);
                else if (Pressed(KeyCode.Tab)) Set(Mode.Journal);
                else if (Pressed(KeyCode.M)) Set(Mode.Map);
                else if (session.Room != null && Pressed(KeyCode.F)) Set(Mode.Floors);
                else
                {
                    var before = player.transform.position; player.Walk(!freeMouse); GetComponent<CampusSound>().Walk(before != player.transform.position, session.Room == null);
                    Interact(Pressed(KeyCode.E));
                }
            }
            else if ((mode == Mode.Journal && Pressed(KeyCode.Tab)) ||
                    (mode == Mode.Map && Pressed(KeyCode.M))) Set(Mode.Walk);
            player.Frame(mode == Mode.Talk);
        }
        void Interact(bool use)
        {
            prompt = null;
            var room = session.Room;
            if (room == null)
            {
                foreach (var s in CampusPlan.Sites)
                {
                    if (player.Distance(s.x, s.z) > 3.6f) continue;
                    prompt = Binding(KeyCode.E) + "   进入" + s.name;
                    if (use)
                    {
                        nearby = s;
                        if (Locked(s)) Refresh(s);
                        Set(Mode.Floors);
                    }
                    return;
                }
            }
            else if (player.Distance(0, -6.8f) < 2.3f)
            {
                prompt = Binding(KeyCode.E) + "   回到校园";
                if (use) ExitBuilding();
            }
            else if (room.person != null && player.Distance(0, 0) < 3.2f)
            {
                var p = session.Present;
                prompt = p == null ? Binding(KeyCode.E) + "   查看值班表" : Binding(KeyCode.E) + "   和" + p.name + "交谈";
                if (!use) return;
                if (p == null)
                {
                    var teacher = Faculty.Find(room.person);
                    speech = teacher.name + Schedule.Away(teacher.id, Data.hour) + "，值班时间为 " + Schedule.Times(teacher.hours);
                    Set(Mode.Notice);
                    return;
                }
                int index = session.ActiveStory();
                if (index >= 0 && Data.mode == "training") { Data.selected = index; Study("选窗口"); return; }
                BeginTalk(index);
            }
        }
        void BeginTalk(int index)
        {
            var p = session.Present; lastSpeech = ""; hintCount = 0; line = index < 0 ? null : Data.Current(index);
            speech = line?.opening ?? p.smallTalk;
            practice = false;
            retry = false;
            Set(Mode.Talk);
        }
        void ExitBuilding()
        {
            session.Leave();
            Refresh(nearby);
        }
        void Label(float x, float y, float w, float h, string content, int size = 19)
        {
            text.fontSize = largeType ? size + 2 : size;
            GUI.Label(new Rect(x, y, w, h), content, text);
        }
        bool Btn(float x, float y, float w, string title, int h = 46)
        { if (!GUI.Button(new Rect(x, y, w, h), title, button)) return false; GetComponent<CampusSound>().Tap(); return true; }
        void Card(float x, float y, float w, float h)
        {
            GUI.color = new Color(.07f, .17f, .2f, contrast ? 1 : .93f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        void Tag(float x, float y, float z, string title, bool badge = false, float size = 0)
        {
            var v = player.Eye.WorldToScreenPoint(new Vector3(x, y, z));
            if (v.z < .35f || v.z > 48) return;
            float u = v.x / scale, t = height - v.y / scale;
            if (size > 0)
            {
                int n = Mathf.RoundToInt(Mathf.Clamp(size * height / v.z, 12, 48));
                text.normal.textColor = new Color(.14f, .18f, .23f);
                if (badge)
                {
                    GUI.DrawTexture(new Rect(u - n * 1.8f, t - n * .72f, n * 3.6f, n * 1.44f), Texture2D.whiteTexture);
                }
                Label(u - 120, t - n, 240, n * 2, title, n);
                text.normal.textColor = Color.white;
            }
            else
            {
                Card(u - 82, t - 18, 164, 36);
                Label(u - 82, t - 18, 164, 36, title, 17);
            }
        }
        string DoorLabel()
        {
            foreach (var s in CampusPlan.Sites) if (player.Distance(s.x, s.z) <= 3.6f) return s.name + " · 门口";
            return "校园广场";
        }
        void Jump(int hour)
        {
            var outside = session.Room == null; session.ChangeTime(hour); LocalSave.Write(Data); if (outside) { world.Build(session, player.Eye); Set(Mode.Walk); } else Refresh(nearby);
        }
        void OnGUI()
        {
            if (session == null) return;
            scale = Mathf.Min(Screen.width / 1220f, Screen.height / 740f);
            width = Screen.width / scale; height = Screen.height / scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            if (text == null)
            {
                text = new GUIStyle(GUI.skin.label) { font = font, alignment = TextAnchor.MiddleCenter, wordWrap = true };
                text.normal.textColor = Color.white;
                button = new GUIStyle(GUI.skin.button) { font = font, fontSize = 18, wordWrap = true };
            }
            button.fontSize = largeType ? 21 : 18; if (mode == Mode.Login) { LoginPanel(); return; }
            if (mode == Mode.Study) { StudyPanel(); return; }
            if (mode == Mode.GuideWheel) { GuidePanel(); return; }
            if (mode == Mode.Walk && Data.motion && Time.unscaledTime - world.Switched < .15f) { GUI.color = new Color(.08f, .16f, .17f, .45f * (1 - (Time.unscaledTime - world.Switched) / .15f)); GUI.DrawTexture(new Rect(0, 0, width, height), Texture2D.whiteTexture); GUI.color = Color.white; }
            if (!hideHud) ShowToast();
            if (mode == Mode.Side) { SidePanel(); return; }
            var f = session.Room;
            if (f == null && !hideHud && mode == Mode.Walk)
            {
                foreach (var s in CampusPlan.Sites) Tag(s.x, 3.3f, s.z - 2, s.name);
            }
            else if (session.Present != null && (mode == Mode.Talk || player.transform.position.z < 0))
            {
                var head = world.Anchor(new Vector3(0, 1.56f, -.22f)); Tag(head.x, head.y, head.z, Data.motion && Time.time % 4 < .1f ? "－_－" : face, false, .092f);
                var badge = world.Anchor(new Vector3(.08f, 1.12f, -.19f)); Tag(badge.x, badge.y, badge.z, session.Present.name, true, .038f);
            }
            float mid = width / 2;
            if (mode == Mode.Talk) { Talk(mid - 440, height - 305); return; }
            if (mode == Mode.Walk && hideHud) return;
            if (mode == Mode.Walk)
            {
                Card(24, 24, 410, 146);
                Label(24, 30, 410, 35, (f == null ? DoorLabel() : nearby.name + "  " + f.room) + "    " + Data.hour + ":00");
                Label(34, 65, 390, 95, Stories.All[Data.selected].title + "\n" + Data.Hint(), 17);
                int next = NextTaskHour();
                if (next != 0 && next != Data.hour)
                {
                    if (freeMouse && Btn(24, 175, 410, Schedule.Action(next, Data.hour))) Jump(next);
                    else if (!freeMouse) { Card(24, 175, 410, 42); Label(24, 175, 410, 42, Binding(KeyCode.T) + "  " + Schedule.Action(next, Data.hour)); }
                }
                Label(mid - 10, height / 2 - 10, 20, 20, "•");
                Card(mid - 580, height - 62, 1160, 44);
                Label(mid - 580, height - 62, 1160, 44, "WASD 移动    Shift 快走    Esc 暂停   " + string.Join("   ", System.Array.ConvertAll(defaults, k => Binding(k) + " " + actions[System.Array.IndexOf(defaults, k)])), 16);
                if (prompt != null) { Card(mid - 140, height - 122, 280, 44); Label(mid - 140, height - 122, 280, 44, prompt); }
                Label(width - 224, 18, 210, 38, guest ? "游客 · 不保存进度" : LocalSave.Error ?? ("✓ 已保存 " + (showFps ? fps + " FPS" : "")), 16); return;
            }
            float top = height / 2 - 260;
            Card(mid - 425, top, 850, 590);
            if (mode == Mode.Journal) Journal(mid - 398, top + 15);
            else if (mode == Mode.Map) Atlas(mid - 400, top + 15);
            else if (mode == Mode.Floors) Floors(mid - 360, top + 24);
            else Label(mid - 355, top + 100, 710, 100, speech);
            if (Btn(mid - 100, top + 520, 200, "返回   Esc")) Set(Mode.Walk);
        }

    }
}

