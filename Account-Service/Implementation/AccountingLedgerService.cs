using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class AccountingLedgerService : IAccountingLedgerService
    {
        private readonly IAccountingLedgerRepository _accountingLedgerRepository;

        public AccountingLedgerService(IAccountingLedgerRepository accountingLedgerRepository)
        {
            _accountingLedgerRepository = accountingLedgerRepository;
        }        
    }
}
