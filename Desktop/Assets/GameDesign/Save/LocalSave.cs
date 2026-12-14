using System.IO;
using UnityEngine;
namespace Qinghe
{
    public static class LocalSave
    {
        static ProfileStore store;
        static string active;
        [System.Serializable]
        class Profile
        {
            public string name;
            public Progress progress;
        }
        public static string Error { get; private set; }
        public static void Guest() { store = null; active = Error = null; }
        public static Progress Load(string name, bool online)
        {
            if (!ProfileStore.Allowed(name)) throw new System.ArgumentException("请输入 1 至 12 个汉字、字母、数字、下划线或短横线。");
            var root = Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "../..")) : Application.persistentDataPath;
            store = new ProfileStore(Path.Combine(root, online ? "Accounts/Online" : "Accounts/Local"));
            active = name;
            var json = store.Read(name);
            Progress data;
            if (json != null) data = JsonUtility.FromJson<Profile>(json)?.progress;
            else if (!online && name == "林晨" && PlayerPrefs.HasKey("Qinghe.Progress.v1"))
                data = JsonUtility.FromJson<Progress>(PlayerPrefs.GetString("Qinghe.Progress.v1"));
            else data = new Progress();
            if (data == null || !data.Valid()) throw new InvalidDataException("档案损坏，请先备份再处理。");
            if (data.replies == null || data.replies.Length != Contacts.All.Length) data.replies = new string[Contacts.All.Length];
            store.Write(name, JsonUtility.ToJson(new Profile { name = active, progress = data }, true));
            Error = null;
            return data;
        }
        public static void Write(Progress data)
        {
            if (store == null) return;
            try { store.Write(active, JsonUtility.ToJson(new Profile { name = active, progress = data }, true)); Error = null; }
            catch (System.Exception e) { Error = "存档写入失败：" + e.Message; }
        }
    }
}
