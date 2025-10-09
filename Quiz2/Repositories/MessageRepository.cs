using Newtonsoft.Json;
using Quiz2.Contact.Irepository;
using Quiz2.entity;

namespace Quiz2.Repositories
{
    public class MessageRepository: IMessageRepository
    {
        string path = @"D:\message\code.txt";
        public List<Message> GetMessages()
        {
            string json = File.ReadAllText(path);

            List<Message> users = JsonConvert.DeserializeObject<List<Message>>(json) ?? new List<Message>();
            return users;
        }
        public void Add(List<Message> message)
        {
            var json = JsonConvert.SerializeObject(message);
            File.WriteAllText(path, json);
        }
        public string GetMassage(string destinationCardNumber, string sourceCardNumber)
        {
            string json = File.ReadAllText(path);
            var datetime=DateTime.Now;
            var message = JsonConvert.DeserializeObject<List<Message>>(json).Where(x=>x.DestinationCardNumber== destinationCardNumber&&x.SourceCardNumber==sourceCardNumber&& (datetime - x.CreatAt).TotalMinutes <= 5).OrderBy(x=>x.CreatAt).Select(x=>x.Code).FirstOrDefault();
            return message;
        }
    }
}
