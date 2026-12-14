using System;
using System.Linq;
using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        string toast = "", peer = "", draft = "", invite = "";
        int friend;
        bool realChat, polling;
        float toastEnd, nextPoll;
        Vector2 contactsScroll, chatScroll;
        void Notify(string sender, string body)
        {
            toast = sender + "\n" + body;
            toastEnd = Time.unscaledTime + 4.5f;
        }
        void ShowToast()
        {
            var message = LocalSave.Error ?? (Time.unscaledTime < toastEnd ? toast : "");
            if (string.IsNullOrEmpty(message)) return;
            float w = Mathf.Min(360, width * .25f - 20);
            Card(width - w - 10, height - 236, w, 142);
            Label(width - w, height - 230, w - 20, 130, message.Length > 90 ? message.Substring(0, 88) + "…" : message, 16);
        }
        void SidePanel()
        {
            float w = width * .75f;
            Card(0, 0, w, height);
            Label(30, 34, w - 320, 55, "青禾大学    /    已暂停    ·    " + (guest ? "游客访问" : nickname + (user == null ? "    本地档案" : "    联机账号")), 22);
            if (Btn(w - 236, 36, 196, "继续游戏  Esc")) { Set(Mode.Walk); return; }
            if (Btn(42, 116, 146, "交谈")) realChat = false;
            if (Btn(200, 116, 146, "好友聊天")) realChat = true;
            if (Btn(358, 116, 146, "地图 M")) { Set(Mode.Map); return; }
            if (Btn(516, 116, 146, "手记 Tab")) { Set(Mode.Journal); return; }
            if (realChat && user != null && user.friends.Contains(peer) && Btn(672, 116, 165, "发当前卡给 " + peer)) { var story = Stories.All[Data.selected]; Sync("send", peer, "【青禾办事卡】" + story.title + " · " + string.Join("、", story.materials) + " · " + story.end); }
            if (Btn(w - 200, 116, 158, "切换账号")) { SwitchAccount(); return; }
            if (!realChat)
            {
                for (int i = 0; i < Contacts.All.Length; i++)
                    if (Btn(42 + i * 209, 212, 200, (i == friend ? "● " : "") + Contacts.All[i].name)) friend = i;
                var f = Contacts.All[friend];
                if (friend == 0) Guide(50, 292, f.greeting);
                else Label(44, 288, w - 90, 86, f.name + "  ·  " + f.role + "\n" + f.greeting);
                Label(44, 389, w - 90, 128, friend == 0 && !string.IsNullOrEmpty(Data.replies[0]) ? Handbook.Answer(Data) : Data.replies[friend] ?? "");
                if (Btn(46, 538, w - 92, f.question))
                {
                    Data.replies[friend] = Contacts.Reply(friend, Data);
                    LocalSave.Write(Data); Notify(f.name, Data.replies[friend]);
                }
            }
            else if (user == null)
            {
                Label(44, 244, w - 88, 66, "真人好友需要联机账号。");
                if (Btn(44, 352, 245, "联机登录")) { online = true; SwitchAccount(true); }
            }
            else RealChat(w);
        }
        void RealChat(float w)
        {
            Label(44, 187, 128, 46, "玩家昵称");
            invite = GUI.TextField(new Rect(175, 187, 300, 46), invite, 12, field);
            if (Btn(490, 187, 135, "加好友")) Sync("invite", invite.Trim());
            Label(36, 232, w - 72, 52, status, 16);
            float h = height - 403;
            int row = 0;
            contactsScroll = GUI.BeginScrollView(new Rect(36, 290, 242, h), contactsScroll,
                new Rect(0, 0, 212, 56 * (user.incoming.Length + user.friends.Length + user.pending.Length)));
            foreach (var n in user.incoming)
                if (Btn(0, row++ * 56, 212, "接受 " + n)) Sync("invite", n);
            foreach (var n in user.friends)
                if (Btn(0, row++ * 56, 212, (peer == n ? "● " : "") + n)) { peer = n; chatScroll.y = 100000; }
            foreach (var n in user.pending) Label(0, row++ * 56, 212, 46, n + " · 已申请", 16);
            GUI.EndScrollView();
            if (string.IsNullOrEmpty(peer))
            {
                Label(282, 300, w - 318, 78, "添加好友，等待对方接受后就能聊天。");
                return;
            }
            var log = string.Join("\n\n", user.messages.Where(m => m.sender == peer || m.recipient == peer)
                .Select(m => m.sender + "　" + m.body));
            if (log.Length == 0) log = "和 " + peer + " 打个招呼吧。";
            var style = new GUIStyle(text) { fontSize = 18, alignment = TextAnchor.UpperLeft, richText = false };
            float logHeight = style.CalcHeight(new GUIContent(log), w - 368);
            chatScroll = GUI.BeginScrollView(new Rect(298, 290, w - 334, h), chatScroll, new Rect(0, 0, w - 360, logHeight + 10));
            GUI.Label(new Rect(0, 0, w - 368, logHeight + 10), log, style);
            GUI.EndScrollView();
            draft = GUI.TextField(new Rect(298, height - 87, w - 478, 46), draft, 200, field);
            if (Btn(w - 163, height - 87, 124, "发送") && !string.IsNullOrWhiteSpace(draft)) Sync("send", peer, draft);
        }

        void PollFriends()
        {
            if (user != null && !polling && Time.unscaledTime >= nextPoll) Sync("poll", "");
        }
        async void Sync(string op, string target, string body = null)
        {
            if (user == null) return;
            if (polling) { status = "正在同步，请稍后再试。"; return; }
            polling = true;
            var previous = user;
            try
            {
                var next = await chat.Post(op, new Payload { token = previous.token, peer = target, body = body });
                if (this == null || user != previous) return;
                if (!string.IsNullOrEmpty(next.error)) { status = next.error; return; }
                long last = previous.messages.LastOrDefault()?.id ?? 0;
                foreach (var m in next.messages.Where(m => m.id > last))
                {
                    if (m.recipient == nickname) Notify(m.sender, m.body);
                    chatScroll.y = 100000;
                }
                foreach (var n in next.incoming.Except(previous.incoming)) Notify("好友申请", n);
                user = next;
                if (!next.friends.Contains(peer)) peer = next.friends.FirstOrDefault() ?? "";
                if (op == "send" && body == draft) draft = "";
                if (op == "invite") invite = "";
                if (op != "poll") status = "";
            }
            catch (Exception) { if (user == previous) status = "聊天服务暂时不可用。"; }
            finally { polling = false; nextPoll = Time.unscaledTime + 1.5f; }
        }
    }
}
