using Quiz2.Contact.Irepository;
using Quiz2.Contact.IService;
using Quiz2.Dto;
using Quiz2.entity;
using Quiz2.Repositories;
namespace Quiz2.Services
{
    public class TrandsactionService : ITrandsactionService
    {
        ITransactionRepository TransactionRepository = new TransactionRepository();
        ICardRepository cardRepository = new CardRepository();
        MessageService messageService = new MessageService();
        public void Transfer(string firstcardNumber, string lastcardNumber, float Amount,string newcode)
        {
            var firstc = cardRepository.GetCard(firstcardNumber);

            if (Amount > 0)
            {
                float fee = Getfee(Amount);
                if (firstc.Balance > (Amount+fee))
                {
                    var sumamount = TransactionRepository.GetSumAmount(firstcardNumber);
                    if ((sumamount + Amount) > 250)
                    {
                        throw new Exception("maximum transaction 250");
                    }
                    else
                    {
                        var lastc = cardRepository.GetCard(lastcardNumber);
                        var code = messageService.GetMessage(lastcardNumber, firstc);
                        if (lastc.IsActive == true&&code==newcode)
                        {
                            bool transactionStatus = true;
                            try
                            {
                                firstc.Balance = firstc.Balance - Amount - fee;
                                lastc.Balance = lastc.Balance + Amount;
                                cardRepository.Savechange();
                            }
                            catch
                            {
                                transactionStatus = false;
                            }
                            finally
                            {
                                Transaction1 transaction1 = new Transaction1()
                                {
                                    Amount = Amount,
                                    SourceCardNumber = firstc.CardNumber,
                                    DestinationCardNumber = lastc.CardNumber,
                                    TransactionDate = DateTime.Now,
                                    FirstCardId = firstc.Id,
                                    LastCardId = lastc.Id,
                                    IsSuccessful = transactionStatus
                                };
                                TransactionRepository.Creat(transaction1);
                            }
                        }
                        else
                            throw new Exception("Destination card is not avtive or code fallse");
                    }
                }
                else
                    throw new Exception("Insufficient inventory");
            }
            else
                throw new Exception("amount is greater than 0");
        }
        public List<TransactionDto> GetAllTransactionUser(string cardnumber)
        {
            var Transaction = TransactionRepository.GetAllTransactionUser(cardnumber);
            if (Transaction.Count() > 0)
            {
                return Transaction;
            }
            else
                throw new Exception("list Transaction is null");
        }
        public float Getfee(float amount)
        {
            float fee = 0;
            if (amount >= 100)
            {
                fee = amount*0.015f;
                return fee;
            }
            else
            {
                fee = amount * 0.005f;
                return fee;
            }
        }
    }
}
