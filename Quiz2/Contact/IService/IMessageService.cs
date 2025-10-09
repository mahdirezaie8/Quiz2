using Quiz2.entity;

namespace Quiz2.Contact.IService
{
    public interface IMessageService
    {
        public string CreateCode(string cardnumber, Card card);
        public string GetMessage(string DestinationCardNumber, Card card);
    }
}
