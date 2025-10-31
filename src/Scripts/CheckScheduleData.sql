-- Verificar dados dos schedules no banco
SELECT 
    Id,
    Title,
    Type,
    Status,
    StartTime,
    EndTime
FROM Schedules 
ORDER BY CreatedAt DESC;



