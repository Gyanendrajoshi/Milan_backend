-- =============================================
-- Clean Mock/Sample GRN Data
-- =============================================

USE Milan_ERP;
GO

PRINT 'Cleaning sample GRN data...';

-- Delete all GRN items (cascade will handle this, but being explicit)
DELETE FROM GRNItems;
PRINT 'Deleted all GRN items';

-- Delete all GRNs
DELETE FROM GRNs;
PRINT 'Deleted all GRNs';

-- Reset identity seeds
DBCC CHECKIDENT ('GRNItems', RESEED, 0);
DBCC CHECKIDENT ('GRNs', RESEED, 0);
PRINT 'Reset identity seeds';

-- Verify cleanup
PRINT '';
PRINT 'Verification:';
SELECT COUNT(*) AS RemainingGRNs FROM GRNs;
SELECT COUNT(*) AS RemainingItems FROM GRNItems;

PRINT '';
PRINT '✓ Sample data cleaned successfully!';
GO
