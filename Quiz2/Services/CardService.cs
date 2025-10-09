using Quiz2.Contact.Irepository;
using Quiz2.Contact.IService;
using Quiz2.Dto;
using Quiz2.entity;
using Quiz2.Repositories;
namespace Quiz2.Services
{
    public class CardService: ICardService
    {
        ICardRepository cardRepository=new CardRepository();
        public Card login(string cardnumber,string paswword)
        {
            var card=cardRepository.GetCard(cardnumber);
            if (card.FaildedAttempts < 3&&card.IsActive==true)
            {
                if (card != null && cardnumber.Length == 16)
                {
                    if (paswword == card.Password)
                    {
                        return card;
                    }
                    else
                    {
                        card.FaildedAttempts = card.FaildedAttempts + 1;
                        if (card.FaildedAttempts == 3)
                        {
                            card.IsActive = false;
                        }
                        cardRepository.UpdateCard(card);
                        throw new Exception("password is false");
                    }
                }
                else
                    throw new Exception("cardnumber==16 or cardnumber not found");
            }
            else
                throw new Exception("invalid card");
        }
        public CardProfileDto GetProfile(string cardnumber)
        {
            CardProfileDto profile =cardRepository.GetProfile(cardnumber);
            if (profile != null)
            {
                return profile;
            }
            else
                throw new Exception("card not found");
        }
        public void ChangePassword(Card card, string password)
        {
            if (!string.IsNullOrEmpty(password))
            {
                if (card.Password == password)
                {
                    throw new Exception("the new password is the same as the previous password");
                }
                else
                {
                    if (password.Length == 6 && password.All(char.IsDigit))
                    {
                        card.Password = password;
                        cardRepository.UpdateCard(card);
                    }
                    else
                        throw new Exception("the password must contain 6 digits");
                }
            }
            else
                throw new Exception("please fill in the field");
        }
        
    }
}
