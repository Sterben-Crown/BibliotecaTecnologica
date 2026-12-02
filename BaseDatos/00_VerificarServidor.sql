SELECT
    SERVERPROPERTY('ServerName') AS Servidor,
    SERVERPROPERTY('ProductVersion') AS VersionSQL,
    SERVERPROPERTY('Edition') AS Edicion,
    CASE SERVERPROPERTY('IsIntegratedSecurityOnly')
        WHEN 1 THEN 'Solo Windows'
        WHEN 0 THEN 'Windows y SQL Server'
    END AS AutenticacionPermitida;