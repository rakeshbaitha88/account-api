namespace Account_Service.Models.Dtos
{
    public class AccountingLedgerRequestDto
    {
        public string Name { get; set; }
        public string Under { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string BankAccountName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankIFSCCode { get; set; }
        public string BankBranchName { get; set; }
        public string PanItNumber { get; set; }
        public string RegistrationType { get; set; }
        public bool IsTransporter { get; set; }
        public long? TransporterId { get; set; }
        public string GstinUin { get; set; }
        public decimal? OpeningBalance { get; set; }
        public string Type { get; set; }
    }
}
