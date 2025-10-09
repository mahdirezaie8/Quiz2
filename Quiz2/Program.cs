using Quiz2.Contact.IService;
using Quiz2.entity;
using Quiz2.Extensions;
using Quiz2.Services;
using System.Xml;
ICardService cardService=new CardService();
ITrandsactionService trandsactionService=new TrandsactionService();
IMessageService messageService =new MessageService();
Card card = null;
do
{
    Console.Clear();
    Console.WriteLine("enter cardnumber");
    string cardnumber = Console.ReadLine();
    Console.WriteLine("enter password");
    string password= Console.ReadLine();
    try
    {
        card = cardService.login(cardnumber,password);
        Console.WriteLine("Successful login");
    }
    catch(Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    Console.ReadKey();
}
while (card == null);
int number = 0;
do
{
    Console.Clear();
    Console.WriteLine("0.exit");
    Console.WriteLine("1.trasfer");
    Console.WriteLine("2.show list tract");
    Console.WriteLine("3.change password");
    Console.Write("which one ?");
    number=int.Parse(Console.ReadLine());
    switch(number)
    {
        case 0:
            Console.Clear();
            Console.WriteLine("exit");
                Console.ReadKey();
            break;
            case 1:
            Console.Clear();
            Console.WriteLine("enter DestinationCardNumber:");
            string CardNumber= Console.ReadLine();
            Console.WriteLine("enter amount");
            float amount=float.Parse(Console.ReadLine());
            try
            {
                Console.Clear();
                var profile = cardService.GetProfile(CardNumber);
                Console.WriteLine($"HolderName : {profile.HolderName} - CardNumber : {profile.CardNumber}");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
                break;
            }
            Console.WriteLine("do you want to perform this operation?");
            Console.Write("1.Yes 2.No ?");
            var select=int.Parse(Console.ReadLine());
            switch(select)
            {
                case 1:
                    Console.Clear();
                   string code= messageService.CreateCode(CardNumber, card);
                    Console.WriteLine("enter code");
                    string newcode=Console.ReadLine();
                    try
                    {
                        trandsactionService.Transfer(card.CardNumber, CardNumber, amount,newcode);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    Console.ReadKey();
                    break;
                    case 2:
                    Console.Clear();
                    Console.WriteLine("exit");
                    Console.ReadKey();
                    break;
                    default:
                    Console.Clear();
                    Console.WriteLine("please enter true number");
                    Console.ReadKey();
                    break;
            }
            break;
            case 2:
            Console.Clear();
            try
            {
                var transaction = trandsactionService.GetAllTransactionUser(card.CardNumber);
                ConsolePainter.WriteTable(transaction);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey ();
            break;
            case 3:
                Console.Clear();
            Console.WriteLine("enter new password");
            string password= Console.ReadLine();
            try
            {
                cardService.ChangePassword(card, password);
                Console.WriteLine("password changed successfully");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey ();
            break ;
            default:
            Console.Clear ();
            Console.WriteLine("please enter true number");
            Console.ReadKey();
            break ;
    }
    
}
while (number>0);