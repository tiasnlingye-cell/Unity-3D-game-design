using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        string nickname = "林晨", password = "", status = "";
        bool online, busy, guest;
        enum Entry { Welcome, Credentials, Modes, Archive }
        Entry entry;
        int archiveCard = -1;
        Roster user;
        readonly ChatService chat = new ChatService();
        GUIStyle field;

        void LoginPanel()
        {
            float x = width / 2 - 375, y = height / 2 - 290;
            if (field == null) field = new GUIStyle(GUI.skin.textField) { font = font, fontSize = 19, alignment = TextAnchor.MiddleLeft };
            if (entry == Entry.Archive)
            {
                Card(x - 25, y - 30, 800, 650);
                if (Btn(x + 560, y - 12, 180, "返回模式选择")) { entry = Entry.Modes; return; }
                Label(x, y - 12, 520, 46, "档案模式 · 校园手册与办事卡", 23);
                if (archiveCard < 0) Library(x + 15, y + 55);
                else
                {
                    var story = Stories.All[archiveCard];
                    if (Btn(x, y + 60, 175, "返回列表")) { archiveCard = -1; return; }
                    Label(x, y + 110, 750, 370, CardBody(archiveCard), 18);
                    if (Btn(x, y + 500, 750, story.source + " · 参考资料")) Application.OpenURL(story.url);
                }
                return;
            }
            Card(x, y, 750, 580);
            Guide(x + 30, y + 23, "欢迎来到青禾大学！今天想从哪儿开始？");
            Label(x, y + 116, 750, 52, entry == Entry.Modes ? "选择模式" : "青禾大学  /  新生手记", 26);
            if (entry == Entry.Welcome)
            {
                if (Btn(x + 125, y + 193, 500, "账号登录  ·  登录或注册", 64)) { online = true; entry = Entry.Credentials; }
                if (Btn(x + 125, y + 277, 500, "游客访问  ·  本次进度不保存", 64))
                {
                    guest = true; online = false; LocalSave.Guest(); session = new Session(null); entry = Entry.Modes;
                }
                if (Btn(x + 125, y + 361, 500, "离线本地模式  ·  按昵称保存", 64)) { online = false; entry = Entry.Credentials; }
                return;
            }
            if (entry == Entry.Modes)
            {
                if (Btn(x + 125, y + 193, 500, "档案模式  ·  校园手册与办事卡", 64))
                {
                    entry = Entry.Archive; archiveCard = -1; opened = null; showDone = true; page = 2; category = 0; query = ""; entriesScroll = Vector2.zero;
                }
                if (Btn(x + 125, y + 277, 500, "游戏模式  ·  进入 3D 校园", 64))
                {
                    freeMouse = hideHud = realChat = false; friend = 0;
                    if (!Data.plaza) session.Enter(FloorPlan.Find(Dormitory.Home));
                    Refresh(session.Room == null ? null : CampusPlan.Find("dorm"));
                    Notify(Contacts.All[0].name, Contacts.All[0].greeting);
                }
                if (Btn(x + 125, y + 380, 500, "返回登录方式")) SwitchAccount();
                return;
            }
            GUI.enabled = !busy;
            if (Btn(x + 124, y + 185, 503, "‹ 返回登录方式")) { entry = Entry.Welcome; password = status = ""; GUI.enabled = true; return; }
            Label(x + 115, y + 250, 100, 46, "昵称");
            nickname = GUI.TextField(new Rect(x + 215, y + 250, 412, 46), nickname, 12, field);
            if (online)
            {
                Label(x + 115, y + 312, 100, 46, "密码");
                password = GUI.PasswordField(new Rect(x + 215, y + 312, 412, 46), password, '*', 80, field);
                if (Btn(x + 124, y + 392, 246, "登录")) SignIn(false);
                if (Btn(x + 380, y + 392, 247, "注册并登录")) SignIn(true);
            }
            else
            {
                Label(x, y + 315, 750, 46, "输入昵称创建档案，使用已有昵称继续游戏。", 17);
                if (Btn(x + 124, y + 392, 503, "下一步")) SignIn(false);
            }
            GUI.enabled = true;
            Label(x + 55, y + 451, 640, 104, busy ? "连接中…" : online && status == "" ? "联机只同步好友与消息，进度保存在本机。请使用测试昵称和独立测试密码。" : status, 16);
        }
        async void SignIn(bool register)
        {
            if (busy) return;
            busy = true;
            try
            {
                var name = nickname.Trim();
                if (!ProfileStore.Allowed(name)) { status = "昵称限 1–12 个汉字、字母、数字、短横线或下划线。"; return; }
                Roster result = null;
                if (online)
                {
                    result = await chat.Post(register ? "register" : "login", new Payload { name = name, password = password });
                    if (this == null) return;
                    if (!string.IsNullOrEmpty(result.error)) { status = result.error; return; }
                }
                session = new Session(LocalSave.Load(name, online));
                nickname = name; user = result; password = status = peer = draft = invite = "";
                guest = false; entry = Entry.Modes;
            }
            catch (System.Exception e)
            {
                status = online ? "请检查联机服务。" + e.Message : e.Message;
            }
            finally { busy = false; }
        }
        void SwitchAccount(bool signIn = false)
        {
            guest = false; entry = signIn ? Entry.Credentials : Entry.Welcome;
            if (user != null) _ = Logout(user.token);
            user = null; status = password = toast = draft = invite = peer = "";
            session = new Session(null);
            Refresh(null);
            Set(Mode.Login);
        }
        async System.Threading.Tasks.Task Logout(string token)
        {
            try { await chat.Post("logout", new Payload { token = token }); }
            catch (System.Exception) { /* 断线时服务端会自动清理过期会话。 */ }
        }
    }
}
