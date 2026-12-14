using System;
using System.Linq;
namespace Qinghe
{
    [Serializable]
    public class Dataset
    {
        public string name;
        public Site[] sites;
        public Person[] people;
        public Floor[] floors;
        public Story[] stories;
        public Article[] articles, aliases, sources;
        public Exercise[] tests;
    }
    [Serializable]
    public class Article
    {
        public string id, q, tags, section, desk, answer, url, caseId, @checked;
    }
    [Serializable]
    public class Exercise
    {
        public string id, section, question, right, wrong, why;
    }
    public static class Catalog
    {
        static Dataset Read(string file)
        {
#if UNITY_5_3_OR_NEWER
        return UnityEngine.JsonUtility.FromJson<Dataset>(UnityEngine.Resources.Load<UnityEngine.TextAsset>("Content/"+file).text);
#else
            var json = System.IO.File.ReadAllText("Content/" + file + ".json");
            return System.Text.Json.JsonSerializer.Deserialize<Dataset>(json, new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
#endif
        }
        public static readonly Dataset School = Read("Schools/campus");
        public static readonly Story[] Cases = Read("Cases/original").stories.Concat(Read("Cases/extension").stories).ToArray();
        public static readonly Exercise[] Tests = Read("Questions/review").tests;
        public static readonly Article[] Articles = Read("Knowledge/guide").articles;
        static Catalog()
        {
            foreach (var f in School.floors) if (string.IsNullOrEmpty(f.person)) f.person = null;
            var tags = Read("Synonyms/aliases").aliases.ToDictionary(a => a.id);
            var sources = Read("Sources/index").sources.ToDictionary(a => a.id);
            foreach (var a in Articles) { a.tags = tags[a.id].tags; a.url = sources[a.id].url; a.@checked = sources[a.id].@checked; }
        }
    }
}