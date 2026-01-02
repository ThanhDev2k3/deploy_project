using GenerativeAI.Types;
using System.Collections.Generic;

namespace WebDoGiaDung.Controllers
{
    internal class ChatParams : List<Content>
    {
        public string SystemInstruction { get; set; }
    }
}