# GRN Database Scripts

This folder contains SQL scripts for the GRN (Goods Receipt Note) module.

## Scripts Overview

| Script | Purpose | When to Run |
|--------|---------|-------------|
| `001_Create_GRN_Tables.sql` | Creates GRNs and GRNItems tables with indexes | First time setup or manual creation |
| `002_Sample_GRN_Data.sql` | Inserts sample test data | Testing or demo purposes |
| `003_Query_Examples.sql` | Common queries for GRN data | Reference for queries |

---

## Quick Start

### Option 1: Automatic (Recommended)

The tables are **auto-created** when you start the backend:

```bash
cd backend/Milan.API
dotnet run
```

The `SchemaUpdater.cs` will automatically create the tables on startup.

### Option 2: Manual SQL Execution

If you prefer to run SQL scripts manually:

1. **Open SQL Server Management Studio** or **Azure Data Studio**

2. **Connect to your database**: `Milan_ERP`

3. **Run scripts in order**:
   ```sql
   -- Step 1: Create tables
   -- Execute: 001_Create_GRN_Tables.sql

   -- Step 2: Insert sample data (optional)
   -- Execute: 002_Sample_GRN_Data.sql

   -- Step 3: Test queries (optional)
   -- Execute: 003_Query_Examples.sql
   ```

---

## Script Details

### 001_Create_GRN_Tables.sql

**Creates**:
- `GRNs` table (header)
- `GRNItems` table (line items)
- Indexes for performance
- Foreign key relationships

**Features**:
- Idempotent (safe to run multiple times)
- Auto-verifies table creation
- Shows table structure after creation

**Output**:
```
✓ GRNs table exists
✓ GRNItems table exists
✓ GRN Module Database Setup Complete!
```

### 002_Sample_GRN_Data.sql

**Inserts**:
- 3 sample GRNs
- 5 sample items across different suppliers
- Realistic data with batch numbers

**Sample Data**:
- GRN00001/25-26: Met Pet Silver (MK Enterprises)
- GRN00002/25-26: Met Pet Gold (Supreme Films)
- GRN00003/25-26: BOPP Films (MK Enterprises, 2 items)

**Features**:
- Commented cleanup section for re-running
- Summary output showing inserted data

### 003_Query_Examples.sql

**Contains 16 query examples**:
1. Get all GRNs with item count
2. Get GRN with full item details
3. Get GRN by number
4. Get item by batch (QR scan)
5. Available stock summary
6. Low stock items
7. Consumed items
8. Supplier-wise summary
9. Item-wise supplier comparison
10. GRNs in date range
11. Monthly GRN summary
12. Items expiring soon
13. Expired items
14. Update stock (deduct)
15. Restore stock (add back)
16. FIFO batches

**Usage**:
- Reference for common queries
- Modify parameters as needed
- Some queries are commented (update operations)

---

## Schema Overview

### GRNs Table (Header)

```sql
GRNs
├── Id (PK)
├── TenantId
├── GRNNumber (e.g., GRN00001/25-26)
├── GRNDate
├── SupplierId
├── SupplierName
├── SupplierChallanNo
├── ChallanDate
├── VehicleNo
├── QCReferenceNo
├── ReceivedBy
├── Remarks
├── Status (Draft/Submitted)
├── CreatedAt
└── UpdatedAt
```

### GRNItems Table (Line Items)

```sql
GRNItems
├── Id (PK)
├── GRNId (FK → GRNs.Id)
├── POId, POItemId
├── ItemCode, ItemName
├── PONumber, PODate
├── OrderedQty, UOM
├── ReceivedQty
├── ReceivedRM, ReceivedSqMtr, ReceivedKg (3-Unit System)
├── RollWidth, RollGSM
├── BatchNo (e.g., GRN00001/25-26-FLM001-1-01)
├── SupplierBatchNo, ExpiryDate
├── NoOfRolls
├── RejectedQty, AcceptedQty
├── Remarks
├── RemainingQty (Stock Tracking)
└── Status (Available/Partially Issued/Consumed)
```

### Indexes

```sql
IX_GRNs_TenantId        -- Multi-tenant filtering
IX_GRNs_GRNNumber       -- Quick GRN lookup
IX_GRNItems_GRNId       -- Item-to-GRN join
IX_GRNItems_BatchNo     -- QR code scanning
```

---

## Common Tasks

### View All GRNs

```sql
SELECT * FROM GRNs WHERE TenantId = 1 ORDER BY GRNDate DESC;
```

### View All Items

```sql
SELECT
    g.GRNNumber,
    gi.ItemCode,
    gi.ItemName,
    gi.RemainingQty
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1;
```

### Check Stock Availability

```sql
SELECT
    ItemCode,
    SUM(RemainingQty) AS AvailableStock
FROM GRNItems
WHERE Status IN ('Available', 'Partially Issued')
GROUP BY ItemCode;
```

### Search by Batch Number

```sql
SELECT * FROM GRNItems
WHERE BatchNo = 'GRN00001/25-26-FLM001-1-01';
```

---

## Cleanup (Reset Data)

**Warning**: This will delete all GRN data!

```sql
-- Delete all data
DELETE FROM GRNItems;
DELETE FROM GRNs;

-- Reset identity counters
DBCC CHECKIDENT ('GRNs', RESEED, 0);
DBCC CHECKIDENT ('GRNItems', RESEED, 0);
```

---

## Integration with Backend API

The backend API automatically:
- ✅ Creates tables on startup (via SchemaUpdater.cs)
- ✅ Generates GRN numbers (GRN{SEQ}/{FY})
- ✅ Replaces batch number placeholders
- ✅ Initializes stock tracking (RemainingQty)
- ✅ Handles CRUD operations
- ✅ Manages stock updates

**No manual SQL needed** unless you want to:
- Run queries for reporting
- Insert test data manually
- Perform bulk operations

---

## Troubleshooting

### Tables not created

**Check**:
1. Backend started? → `dotnet run`
2. Connection string correct? → `appsettings.json`
3. SQL Server running?
4. Database exists? → `Milan_ERP`

**Solution**:
Run `001_Create_GRN_Tables.sql` manually

### Sample data not inserting

**Check**:
1. Tables exist?
2. Foreign key violations?
3. Data already exists?

**Solution**:
Uncomment cleanup section in `002_Sample_GRN_Data.sql`

### Query examples not working

**Check**:
1. Sample data inserted?
2. TenantId matches? (default = 1)
3. Parameter values correct?

**Solution**:
Adjust `@TenantId`, `@GRNNumber`, `@BatchNo` parameters

---

## File Locations

```
backend/Milan.API/Database/Scripts/
├── 001_Create_GRN_Tables.sql     (Table creation)
├── 002_Sample_GRN_Data.sql       (Test data)
├── 003_Query_Examples.sql        (Query reference)
└── README.md                     (This file)
```

---

## Related Files

- **SchemaUpdater.cs**: Auto-creates tables on backend startup
- **GRNRepository.cs**: Data access layer
- **GRNsController.cs**: REST API endpoints
- **appsettings.json**: Database connection string

---

**Status**: ✅ Ready to Use
**Database**: Milan_ERP
**SQL Server**: 2019+
**Compatibility**: Azure SQL, SQL Server Express

*Last Updated: 2026-01-12*
