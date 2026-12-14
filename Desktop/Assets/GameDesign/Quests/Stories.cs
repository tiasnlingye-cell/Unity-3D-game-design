namespace Qinghe
{
    [System.Serializable]
    public sealed class Story
    {
        public string id, category, tags, source, url;
        public string[] instructions, practice;
        public string title, message, end;
        public Conversation[] steps;
        public string[] materials;
        public string deadline;
    }
    public static class Stories { public static Story[] All => Catalog.Cases; }
}