using System;
using System.IO;
using System.Linq;
using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        bool contrast, largeType, showFps, autoQuality = true;
        int quality = 1, fps, frameCount, slowFrames, confirmStep;
        float sample;
        readonly KeyCode[] defaults = { KeyCode.H, KeyCode.M, KeyCode.Tab, KeyCode.F, KeyCode.E, KeyCode.T, KeyCode.F1, KeyCode.F3 };
        readonly string[] actions = { "向导", "地图", "手记", "楼层", "互动", "切时", "鼠标", "隐藏" };
        KeyCode[] shortcuts;
        int binding = -1;
        KeyCode Binding(KeyCode key) => shortcuts == null ? key : shortcuts[Array.IndexOf(defaults, key)];
        bool Pressed(KeyCode key) => Input.GetKeyDown(Binding(key));
        void Performance()
        {
            if (mode != Mode.Walk) { sample = 0; frameCount = 0; return; }
            sample += Time.unscaledDeltaTime; frameCount++;
            if (sample < 1.5f) return;
            fps = Mathf.RoundToInt(frameCount / sample); frameCount = 0; sample = 0;
            slowFrames = fps < 27 ? slowFrames + 1 : 0;
            if (autoQuality && slowFrames >= 3 && quality > 0) { SetQuality(quality - 1); Notify("性能", "已降低画质，可在设置中关闭自动降级。"); }
        }
        void SetQuality(int level)
        {
            quality = level; slowFrames = 0; QualitySettings.shadows = level == 0 ? ShadowQuality.Disable : level == 1 ? ShadowQuality.HardOnly : ShadowQuality.All;
            QualitySettings.shadowDistance = level == 2 ? 70 : 32; QualitySettings.antiAliasing = level == 2 ? 4 : 0;
        }
        void Restart(Progress p)
        {
            session = new Session(p); session.Enter(FloorPlan.Find(Dormitory.Home));
            LocalSave.Write(Data); Refresh(CampusPlan.Find("dorm"));
        }
        [Serializable] class Stats { public int days, errors; public string[] done; }
        void Transfer(string action)
        {
            try
            {
                string dir = Path.Combine(Application.persistentDataPath, "Exports");
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, "qinghe.json");
                if (action == "统计")
                {
                    file = Path.Combine(dir, "summary.json");
                    File.WriteAllText(file, JsonUtility.ToJson(new Stats { days = Data.day + 1, errors = Data.errors, done = Stories.All.Where((q, i) => Data.Current(i) == null).Select(q => q.id).ToArray() }, true));
                }
                else if (action == "导出") { File.WriteAllText(file, JsonUtility.ToJson(Data, true)); }
                else
                {
                    string source = action == "恢复" ? file + ".backup" : file;
                    if (action != "重置" && new FileInfo(source).Length > 1000000) throw new InvalidDataException();
                    var next = action == "重置" ? new Progress() : JsonUtility.FromJson<Progress>(File.ReadAllText(source));
                    if (next == null || next.version != 2 || !next.Valid()) throw new InvalidDataException();
                    if (next.replies?.Length != Contacts.All.Length) next.replies = new string[Contacts.All.Length];
                    File.WriteAllText(file + ".backup", JsonUtility.ToJson(Data, true)); Restart(next); return;
                }
                feedback = "已导出 " + file;
            }
            catch (Exception e) { feedback = "操作失败 · " + e.Message; }
        }
        string pending;
        void Options(float x, float y)
        {
            if (binding >= 0 && Event.current.type == EventType.KeyDown)
            {
                var key = Event.current.keyCode; Event.current.Use();
                if (key == KeyCode.Escape) { binding = -1; return; }
                if (key < KeyCode.A || key > KeyCode.Z || new[] { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D }.Contains(key) || shortcuts.Contains(key)) { feedback = "请选择未占用的英文字母"; return; }
                shortcuts[binding] = key; binding = -1; feedback = "已更新按键";
            }
            int n = 0;
            foreach (var a in guest ? new[] { "导出", "统计" } : new[] { "导出", "导入", "恢复", "重置", "统计" }) if (Btn(x + 168 * n++, y, 160, a))
                {
                    if (a == "导出" || a == "统计") Transfer(a);
                    else { pending = a; confirmStep = 1; }
                }
            if (confirmStep > 0)
            {
                Label(x, y + 65, 840, 80, pending + "会备份并覆盖当前角色的两种模式。");
                if (Btn(x, y + 175, 400, confirmStep == 1 ? "确认" + pending : "再次确认")) { if (pending == "重置" && confirmStep == 1) confirmStep++; else { confirmStep = 0; Transfer(pending); } }
                if (Btn(x + 420, y + 175, 400, "取消")) confirmStep = 0;
                return;
            }
            for (int i = 0; i < 3; i++) if (Btn(x + i * 166, y + 58, 160, (i == quality ? "● " : "") + "低中高"[i] + "画质")) SetQuality(i);
            if (Btn(x + 498, y + 58, 160, "自动降级 " + (autoQuality ? "开" : "关"))) autoQuality = !autoQuality;
            if (Btn(x + 664, y + 58, 160, "FPS " + (showFps ? "开" : "关"))) showFps = !showFps;
            float Slider(int row, string title, float v, float min, float max)
            {
                Label(x, y + 111 + row * 36, 230, 36, title + " · " + v.ToString("0.0"), 17);
                return GUI.HorizontalSlider(new Rect(x + 245, y + 124 + row * 36, 560, 24), v, min, max);
            }
            player.sensitivity = Slider(0, "灵敏度", player.sensitivity, .3f, 5);
            player.Eye.fieldOfView = Slider(1, "视野", player.Eye.fieldOfView, 48, 95);
            AudioListener.volume = Slider(2, "音量 · 0 静音", AudioListener.volume, 0, 1);
            if (Btn(x, y + 230, 200, "高对比 " + (contrast ? "开" : "关"))) contrast = !contrast;
            if (Btn(x + 210, y + 230, 200, "大字号 " + (largeType ? "开" : "关"))) largeType = !largeType;
            if (Btn(x + 420, y + 230, 200, "动态 " + (Data.motion ? "开" : "关"))) { Data.motion = !Data.motion; LocalSave.Write(Data); }
            if (Btn(x + 630, y + 230, 200, "恢复键位")) { shortcuts = null; binding = -1; }
            for (int i = 0; i < defaults.Length; i++) if (Btn(x + 210 * (i % 4), y + 295 + i / 4 * 55, 200, actions[i] + " " + Binding(defaults[i]))) { shortcuts = shortcuts ?? defaults.ToArray(); binding = i; feedback = "按未占用字母，请切换到英文输入"; }
            Label(x, y + 410, 840, 60, "进度文件 · " + Application.persistentDataPath + "/Exports/qinghe.json", 15);
        }
    }
}
