using Quiz2.Contact.Irepository;
using Quiz2.Contact.IService;
using Quiz2.entity;
using Quiz2.Repositories;

namespace Quiz2.Services
{
    public class MessageService: IMessageService
    {
        IMessageRepository messageRepository =new MessageRepository();
         public string CreateCode(string cardnumber,Card card)
        {
            var messages = messageRepository.GetMessages();
            var random= new Random();
            string code = random.Next(10000,99999).ToString();
            var message = new Message();
            message.Code = code;
            message.SourceCardNumber=card.CardNumber;
            message.DestinationCardNumber = cardnumber;
            message.CreatAt = DateTime.Now;
            messages.Add(message);
            messageRepository.Add(messages);
            return code;
        }
        public string GetMessage(string DestinationCardNumber,Card card)
        {
            var message = messageRepository.GetMassage(DestinationCardNumber,card.CardNumber);
            if (message == null)
            {
                throw new Exception("code is null");
            }
            else
                return message;
        }
    }
}
