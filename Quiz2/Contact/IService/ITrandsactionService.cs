using Quiz2.Dto;
namespace Quiz2.Contact.IService
{
    public interface ITrandsactionService
    {
        public void Transfer(string firstcardNumber, string lastcardNumber, float Amount, string newcode);
        public List<TransactionDto> GetAllTransactionUser(string cardnumber);
        public float Getfee(float amount);
    }
}
