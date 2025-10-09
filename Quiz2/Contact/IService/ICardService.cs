using Quiz2.Dto;
using Quiz2.entity;
namespace Quiz2.Contact.IService
{
    public interface ICardService
    {
        public Card login(string cardnumber, string paswword);
        public CardProfileDto? GetProfile(string cardnumber);
        public void ChangePassword(Card card, string password);
    }
}
