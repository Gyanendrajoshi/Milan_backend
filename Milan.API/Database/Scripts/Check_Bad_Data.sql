
SELECT Id, ItemCode, ItemName, BatchNo FROM GRNItems WHERE ItemName = 'Unknown Item' OR BatchNo LIKE '%GRNXXXXX%';
