-- =============================================
-- CRUD de Citas - Script de base de datos
-- Compatible con SQL Server 2012
-- Ejecutar en la base de datos ServidorVibe
-- =============================================

-- 1. Tabla
IF OBJECT_ID('dbo.Citas', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Citas
    (
        IdCita    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Paciente  NVARCHAR(100)     NOT NULL,
        Fecha     DATE              NOT NULL,
        Hora      TIME(0)           NOT NULL,
        Motivo    NVARCHAR(200)     NULL
    );
END
GO

-- 2. Consultar (todas o una por Id)
IF OBJECT_ID('dbo.sp_Citas_Consultar', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_Citas_Consultar;
GO
CREATE PROCEDURE dbo.sp_Citas_Consultar
    @IdCita INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT C.IdCita, C.Paciente, C.Fecha, C.Hora, C.Motivo
    FROM (
        SELECT IdCita, Paciente, Fecha, Hora, Motivo
        FROM dbo.Citas
        WHERE @IdCita IS NULL OR IdCita = @IdCita
    ) AS C
    ORDER BY C.Fecha, C.Hora;
END
GO

-- 3. Insertar
IF OBJECT_ID('dbo.sp_Citas_Insertar', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_Citas_Insertar;
GO
CREATE PROCEDURE dbo.sp_Citas_Insertar
    @Paciente NVARCHAR(100),
    @Fecha    DATE,
    @Hora     TIME(0),
    @Motivo   NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Citas (Paciente, Fecha, Hora, Motivo)
    VALUES (@Paciente, @Fecha, @Hora, @Motivo);
END
GO

-- 4. Actualizar
IF OBJECT_ID('dbo.sp_Citas_Actualizar', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_Citas_Actualizar;
GO
CREATE PROCEDURE dbo.sp_Citas_Actualizar
    @IdCita   INT,
    @Paciente NVARCHAR(100),
    @Fecha    DATE,
    @Hora     TIME(0),
    @Motivo   NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Citas
    SET Paciente = @Paciente,
        Fecha    = @Fecha,
        Hora     = @Hora,
        Motivo   = @Motivo
    WHERE IdCita = @IdCita;
END
GO

-- 5. Eliminar
IF OBJECT_ID('dbo.sp_Citas_Eliminar', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_Citas_Eliminar;
GO
CREATE PROCEDURE dbo.sp_Citas_Eliminar
    @IdCita INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Citas
    WHERE IdCita = @IdCita;
END
GO
