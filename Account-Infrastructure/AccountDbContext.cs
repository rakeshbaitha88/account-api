using Account_Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Account_Infrastructure
{
    public class AccountDbContext : DbContext
    {
        public AccountDbContext(DbContextOptions<AccountDbContext> options)
            : base(options)
        {
        }

        public DbSet<AccountingGroup> AccountingGroups { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AccountingLedger> AccountingLedgers { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<AzureStorageBlobsConfig> AzureStorageBlobsConfigs { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyPermission> CompanyPermissions { get; set; }
        public DbSet<CompanyTeam> CompanyTeams { get; set; }
        public DbSet<CompanyTeamPermission> CompanyTeamPermissions { get; set; }
        public DbSet<CompanyUser> CompanyUsers { get; set; }
        public DbSet<EmailConfig> EmailConfigs { get; set; }
        public DbSet<Messages> Messageses { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationsType> NotificationsTypes { get; set; }
        public DbSet<SaleInvoice> SaleInvoices { get; set; }
        public DbSet<SaleInvoiceItemsDetail> SaleInvoiceItemsDetails { get; set; }
        public DbSet<StockGroup> StockGroups { get; set; }
        public DbSet<StockItem> StockItems { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<URLConfig> URLConfigs { get; set; }
        public DbSet<UserCompany> UserCompanies { get; set; }
        public DbSet<UserInvite> UserInvites { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<UserReferralCode> UserReferralCodes { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<QuotationItem> QuotationItems { get; set; }
        public DbSet<CreditNote> CreditNotes { get; set; }
        public DbSet<CreditNoteItem> CreditNoteItems { get; set; }
        public DbSet<DeliveryChallan> DeliveryChallans { get; set; }
        public DbSet<DeliveryChallanItem> DeliveryChallanItems { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseItem> PurchaseItems { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseItem> ExpenseItems { get; set; }
        public DbSet<Contra> Contras { get; set; }
        public DbSet<ContraItem> ContraItems { get; set; }
        public DbSet<ReceiptSingleEntry> ReceiptSingleEntrys { get; set; }
        public DbSet<ReceiptSingleEntryItem> ReceiptSingleEntryItems { get; set; }
        public DbSet<ReceiptDoubleEntry> ReceiptDoubleEntrys { get; set; }
        public DbSet<ReceiptDoubleEntryItem> ReceiptDoubleEntryItems { get; set; }
        public DbSet<JournalVoucher> JournalVouchers { get; set; }
        public DbSet<JournalVoucherEntry> JournalVoucherEntries { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<SupportTicketComment> SupportTicketComments { get; set; }
        public DbSet<SupportTicketAttachment> SupportTicketAttachments { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<RoleModulePermission> RoleModulePermissions { get; set; }
        public DbSet<StockType> StockTypes { get; set; }
        public DbSet<PurchaseType> PurchaseTypes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Chat> Chats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Quotation>()
                .HasMany(q => q.Items)
                .WithOne()
                .HasForeignKey(i => i.QuotationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CreditNote>()
                .HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.CreditNoteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Purchase>()
                .HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PurchaseOrder>()
                .HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Expense>()
               .HasMany(x => x.Items)
               .WithOne()
               .HasForeignKey(x => x.ExpenseId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contra>()
               .HasMany(x => x.Items)
               .WithOne()
               .HasForeignKey(x => x.ContraId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceiptSingleEntry>()
               .HasMany(x => x.Items)
               .WithOne()
               .HasForeignKey(x => x.ReceiptSingleEntryId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceiptDoubleEntry>()
               .HasMany(x => x.Items)
               .WithOne()
               .HasForeignKey(x => x.ReceiptDoubleEntryId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<JournalVoucher>()
               .HasMany(x => x.Entries)
               .WithOne()
               .HasForeignKey(x => x.JournalVoucherId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SupportTicket>()
                .HasMany(x => x.Comments)
                .WithOne()
                .HasForeignKey(x => x.SupportTicketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SupportTicket>()
                .HasMany(x => x.Attachments)
                .WithOne()
                .HasForeignKey(x => x.SupportTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
