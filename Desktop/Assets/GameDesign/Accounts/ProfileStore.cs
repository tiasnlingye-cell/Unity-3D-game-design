using System;
using System.IO;
using System.Text;
using System.Linq;
namespace Qinghe
{
    public sealed class ProfileStore
    {
        public readonly string Folder;
        public ProfileStore(string root) { Folder = root; Directory.CreateDirectory(Folder); }
        public static bool Allowed(string name) => !string.IsNullOrWhiteSpace(name) && name.Length <= 12 &&
            name.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
        string FileFor(string name)
        {
            if (!Allowed(name)) throw new ArgumentException("昵称仅限 1 到 12 个汉字、字母、数字、下划线或短横线。");
            return Path.Combine(Folder, "student-" + BitConverter.ToString(Encoding.UTF8.GetBytes(name)).Replace("-", "") + ".json");
        }
        public string Read(string name)
        {
            string path = FileFor(name);
            return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        }
        public void Write(string name, string json)
        {
            string path = FileFor(name);
            var temp = path + ".tmp";
            File.WriteAllText(temp, json, new UTF8Encoding(false));
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }
    }
}
