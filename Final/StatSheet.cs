
using System.Text.Json;
using System.IO;

namespace Final
{
    public class StatSheet
    {
        public string PlayerName { get; set; } = "";
        public string Opponent { get;  set;}   = "";
        public int Points { get; set; }
        public int Assists { get; set; }
        public int Rebounds { get; set; }
    }
}

