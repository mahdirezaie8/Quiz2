using Quiz2.Dto;
using Quiz2.entity;
namespace Quiz2.Contact.Irepository
{
    public interface ICardRepository
    {
        public int Creat(Card card);
        public List<Card> GetCards();
        public Card GetCard(string Cardnumber);
        public void UpdateCard(Card card);
        public void Savechange();
        public CardProfileDto GetProfile(string cardnumber);
    }
}
