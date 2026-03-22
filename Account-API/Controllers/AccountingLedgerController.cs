using Account_Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_API.Controllers
{
    public class AccountingLedgerController : BaseDataController
    {
        private readonly IAccountingLedgerService _service;
        //public AccountingLedgerController(IAccountingLedgerRepository repo)
        //{
        //    _repo = repo;
        //}
    }
}
