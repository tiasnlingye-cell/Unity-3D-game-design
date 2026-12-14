namespace Qinghe
{
    [System.Serializable]
    public sealed class Conversation
    {
        public string person, opening, awkward, pause, expression, ask, reply;
        public Conversation() { }
        public Conversation(string person, string opening, string awkward, string pause,
                            string expression, string ask, string reply)
        {
            this.person = person; this.opening = opening; this.awkward = awkward; this.pause = pause;
            this.expression = expression; this.ask = ask; this.reply = reply;
        }
    }
}
