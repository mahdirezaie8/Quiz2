using Quiz2.entity;

namespace Quiz2.Contact.Irepository
{
    public interface IMessageRepository
    {
        public List<Message> GetMessages();
        public void Add(List<Message> message);
        public string GetMassage(string destinationCardNumber, string sourceCardNumber);
    }
}
