using Newtonsoft.Json;
using System;

namespace Quiz2.entity
{
    public class Message
    {
        public string Code { get; set; }
        public DateTime CreatAt { get; set; }
        public string DestinationCardNumber { get; set; }
        public string SourceCardNumber { get; set; }
    }
}
