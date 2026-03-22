using Microsoft.EntityFrameworkCore;
using Account_Infrastructure;
using Account_Repository.Interface;
using Account_Repository.Implementation;
using Account_Service.Interface;
using Account_Service.Implementation;
using Account_Service.CognitoAuth;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ⬛ 1. DB Context
builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ⬛ 2. Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAccountingGroupRepository, AccountingGroupRepository>();
builder.Services.AddScoped<IAccountingLedgerRepository, AccountingLedgerRepository>();
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAzureStorageBlobsConfigRepository, AzureStorageBlobsConfigRepository>();
builder.Services.AddScoped<ICompanyPermissionRepository, CompanyPermissionRepository>();
builder.Services.AddScoped<ICompanyTeamPermissionRepository, CompanyTeamPermissionRepository>();
builder.Services.AddScoped<ICompanyTeamRepository, CompanyTeamRepository>();
builder.Services.AddScoped<ICompanyUserRepository, CompanyUserRepository>();
builder.Services.AddScoped<IEmailConfigRepository, EmailConfigRepository>();
builder.Services.AddScoped<IMessagesRepository, MessagesRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationsTypeRepository, NotificationsTypeRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ISaleInvoiceRepository, SaleInvoiceRepository>();
builder.Services.AddScoped<IStockGroupRepository, StockGroupRepository>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IURLConfigRepository, URLConfigRepository>();
builder.Services.AddScoped<IUserCompanyRepository, UserCompanyRepository>();
builder.Services.AddScoped<IUserInviteRepository, UserInviteRepository>();
builder.Services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IStockItemRepository, StockItemRepository>();
builder.Services.AddScoped<IStockItemRepository, StockItemRepository>();
builder.Services.AddScoped<IUserReferralCodeRepository, UserReferralCodeRepository>();
builder.Services.AddScoped<IQuotationRepository, QuotationRepository>();
builder.Services.AddScoped<ICreditNoteRepository, CreditNoteRepository>();
builder.Services.AddScoped<IDeliveryChallanRepository, DeliveryChallanRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IContraRepository, ContraRepository>();
builder.Services.AddScoped<IReceiptRepository, ReceiptRepository>();
builder.Services.AddScoped<IJournalVoucherRepository, JournalVoucherRepository>();
builder.Services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();
builder.Services.AddScoped<ILookupRepository, LookupRepository>();

// ⬛ 3. Register services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAccountingGroupService, AccountingGroupService>();
builder.Services.AddScoped<IAccountingLedgerService, AccountingLedgerService>();
builder.Services.AddScoped<IActivityService, ActivityService>();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IAzureStorageBlobsConfigService, AzureStorageBlobsConfigService>();
builder.Services.AddScoped<ICompanyPermissionService, CompanyPermissionService>();
builder.Services.AddScoped<ICompanyTeamPermissionService, CompanyTeamPermissionService>();
builder.Services.AddScoped<ICompanyTeamService, CompanyTeamService>();
builder.Services.AddScoped<ICompanyUserService, CompanyUserService>();
builder.Services.AddScoped<IEmailConfigService, EmailConfigService>();
builder.Services.AddScoped<IMessagesService, MessagesService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<INotificationsTypeService, NotificationsTypeService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ISaleInvoiceService, SaleInvoiceService>();
builder.Services.AddScoped<IStockGroupService, StockGroupService>();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IURLConfigService, URLConfigService>();
builder.Services.AddScoped<IUserCompanyService, UserCompanyService>();
builder.Services.AddScoped<IUserInviteService, UserInviteService>();
builder.Services.AddScoped<IUserPermissionService, UserPermissionService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IStockItemService, StockItemService>();
builder.Services.AddScoped<IQuotationService, QuotationService>();
builder.Services.AddScoped<ICreditNoteService, CreditNoteService>();
builder.Services.AddScoped<IDeliveryChallanService, DeliveryChallanService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IContraService, ContraService>();
builder.Services.AddScoped<IReceiptService, ReceiptService>();
builder.Services.AddScoped<IJournalVoucherService, JournalVoucherService>();
builder.Services.AddScoped<ISupportTicketService, SupportTicketService>();
builder.Services.AddScoped<ILookupService, LookupService>();

// ⬛ 4. Controller + Swagger + JWT
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ✅ Only ONE proper Swagger registration
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Account API",
        Version = "v1"
    });

    // JWT Support
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter: Bearer { your token }",
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 🔹 JWT Authentication
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Issuer"],
            ValidAudience = builder.Configuration["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["ApiKey"]))
        };
    });

builder.Services.AddAuthorization();

// ⬛ 6. AppConnectionConfig Mapping
AppConnectionConfig.DbConnection = builder.Configuration.GetConnectionString("DefaultConnection")!;
AppConnectionConfig.Audience = builder.Configuration["Audience"] ?? "";
AppConnectionConfig.Issuer = builder.Configuration["Issuer"] ?? "";
AppConnectionConfig.ApiKey = builder.Configuration["ApiKey"] ?? "";
AppConnectionConfig.Expiry = builder.Configuration["Expiry"] ?? "";
AppConnectionConfig.RefreshTokenExpiry = builder.Configuration["RefreshTokenExpiry"] ?? "";
AppConnectionConfig.CompanyFileUploadPath = builder.Configuration["CompanyFileUploadPath"] ?? "";
AppConnectionConfig.MapUrl = builder.Configuration["MapUrl"] ?? "";

var app = builder.Build();

// ⬛ 7. Middleware
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
