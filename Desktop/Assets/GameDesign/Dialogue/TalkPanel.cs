using UnityEngine;
namespace Qinghe
{
    public sealed partial class CampusUI
    {
        bool practice;
        void CompleteLine(string reply)
        {
            lastSpeech = speech; if (session.Finish(line)) { LocalSave.Write(Data); if (Data.Current(Data.selected) == null) Study(System.Array.TrueForAll(Stories.All, q => Data.Current(System.Array.IndexOf(Stories.All, q)) == null) ? "学习总结" : "办事卡"); }
            speech = reply; face = Faces.Smile; line = null; practice = false;
        }
        void Talk(float x, float y)
        {
            Card(x, y, 880, 288);
            Label(x, y + 12, 880, 35, session.Present.name + "  /  " + session.Present.role, 21);
            Label(x + 32, y + 45, 816, 85, speech);
            int index = session.ActiveStory();
            var q = index < 0 ? null : Stories.All[index];
            if (practice && q != null)
            {
                for (int row = 0; row < 2; row++)
                {
                    int choice = (index + row) % 2;
                    if (!Btn(x + 30, y + 130 + 52 * row, 820, q.practice[choice])) continue;
                    if (choice == 0) CompleteLine(q.end);
                    else { Wrong(q.id, q.practice[2]); speech = q.practice[2]; face = Faces.Pause; }
                    break;
                }
            }
            else if (line != null)
            {
                if (!retry && Btn(x + 30, y + 130, 820, line.awkward))
                {
                    lastSpeech = speech; Wrong(q.id, line.pause); face = line.expression; speech = line.pause; retry = true;
                    if (Data.motion) player.Flinch();
                }
                if (Btn(x + 30, y + 182, 820, line.ask))
                {
                    if (q?.practice?.Length >= 3 && Data.steps[index] == q.steps.Length - 1)
                    {
                        lastSpeech = speech; speech = line.reply; practice = true; retry = false;
                    }
                    else CompleteLine(line.reply);
                }
            }
            if (line != null && Btn(x + 32, y + 236, 260, "换个话题 · 手册", 40)) OpenGuide(2);
            if (!practice && line != null && retry && Btn(x + 30, y + 130, 820, "刚才没说清楚，能从第一步讲起吗？")) { retry = false; speech = line.opening; face = Faces.Calm; }
            if (Btn(x + 570, y + 236, 128, "上一轮", 40) && !string.IsNullOrEmpty(lastSpeech)) (speech, lastSpeech) = (lastSpeech, speech);
            if (q != null && line != null && Btn(x + 708, y + 236, 140, "提示", 40)) { lastSpeech = speech; speech = hintCount++ == 0 ? "先说时间、对象和遇到的困难。" : q.deadline + " · " + string.Join("、", q.materials); }
            if (Btn(x + 320, y + 236, 240, "结束交谈", 40)) Set(Mode.Walk);
        }
    }
}
