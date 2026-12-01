-- Crea una COPIA de pruebas de TallerAutomotrizDB. No modifica la base original.
-- BACKUP COPY_ONLY no altera la cadena de respaldos de la base original.
DECLARE @dir NVARCHAR(4000) = CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(4000));
DECLARE @data NVARCHAR(4000) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(4000));
DECLARE @bak NVARCHAR(4000) = @dir + N'\TallerAutomotrizDB_copia_pruebas.bak';
IF DB_ID(N'TallerAutomotrizDB_Pruebas') IS NOT NULL
BEGIN
    RAISERROR('La copia de pruebas ya existe; no se recrea.', 10, 1);
    RETURN;
END
BACKUP DATABASE TallerAutomotrizDB TO DISK = @bak WITH COPY_ONLY, INIT, FORMAT;
DECLARE @logical TABLE (LogicalName NVARCHAR(128), PhysicalName NVARCHAR(260), [Type] CHAR(1), FileGroupName NVARCHAR(128), Size NUMERIC(20,0), MaxSize NUMERIC(20,0), FileId BIGINT, CreateLSN NUMERIC(25,0), DropLSN NUMERIC(25,0), UniqueId UNIQUEIDENTIFIER, ReadOnlyLSN NUMERIC(25,0), ReadWriteLSN NUMERIC(25,0), BackupSizeInBytes BIGINT, SourceBlockSize INT, FileGroupId INT, LogGroupGUID UNIQUEIDENTIFIER, DifferentialBaseLSN NUMERIC(25,0), DifferentialBaseGUID UNIQUEIDENTIFIER, IsReadOnly BIT, IsPresent BIT, TDEThumbprint VARBINARY(32), SnapshotURL NVARCHAR(360));
INSERT INTO @logical EXEC('RESTORE FILELISTONLY FROM DISK = ''' + @bak + '''');
DECLARE @dataName NVARCHAR(128) = (SELECT TOP 1 LogicalName FROM @logical WHERE [Type] = 'D');
DECLARE @logName NVARCHAR(128) = (SELECT TOP 1 LogicalName FROM @logical WHERE [Type] = 'L');
DECLARE @mdf NVARCHAR(4000) = @data + N'TallerAutomotrizDB_Pruebas.mdf';
DECLARE @ldf NVARCHAR(4000) = @data + N'TallerAutomotrizDB_Pruebas_log.ldf';
RESTORE DATABASE TallerAutomotrizDB_Pruebas FROM DISK = @bak
WITH MOVE @dataName TO @mdf, MOVE @logName TO @ldf, RECOVERY;
SELECT name FROM sys.databases WHERE name LIKE 'TallerAutomotrizDB%';
