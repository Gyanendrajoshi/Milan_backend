using Milan.API.Infrastructure.Database;
using Milan.API.Repositories;
using Milan.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();

// Infrastructure
builder.Services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.SetIsOriginAllowed(origin => true) // Allow any origin
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// Repositories
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IHSNRepository, HSNRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<IRollRepository, RollRepository>();
builder.Services.AddScoped<IToolRepository, ToolRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IProcessRepository, ProcessRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IEstimationRepository, EstimationRepository>();
builder.Services.AddScoped<IChargeTypeRepository, ChargeTypeRepository>();
builder.Services.AddScoped<IGRNRepository, GRNRepository>();

// Services
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IHSNService, HSNService>();
builder.Services.AddScoped<IMaterialService, MaterialService>();
builder.Services.AddScoped<IRollService, RollService>();
builder.Services.AddScoped<IToolService, ToolService>();
builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IEstimationService, EstimationService>();
builder.Services.AddScoped<IGRNService, GRNService>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IStockService, StockService>();

        // Production, Dispatch, Consumption
        builder.Services.AddScoped<IProductionRepository, ProductionRepository>();
        builder.Services.AddScoped<IProductionService, ProductionService>();
        builder.Services.AddScoped<IDispatchRepository, DispatchRepository>();
        builder.Services.AddScoped<IDispatchService, DispatchService>();
        builder.Services.AddScoped<IConsumptionRepository, ConsumptionRepository>();
        builder.Services.AddScoped<IConsumptionService, ConsumptionService>();

        // App Options (Dynamic Masters)
        builder.Services.AddScoped<IAppOptionRepository, AppOptionRepository>();
        builder.Services.AddScoped<IAppOptionService, AppOptionService>();

var app = builder.Build();

// Run DB Schema Updates (Self-Healing)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    Milan.API.Infrastructure.Database.SchemaUpdater.EnsureSchema(connectionString);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();

