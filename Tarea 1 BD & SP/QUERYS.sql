CREATE DATABASE BdiExamen;
GO
USE BdiExamen;
GO
CREATE TABLE tblExamen (
    idExamen INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(255) NULL,
    Descripcion VARCHAR(255) NULL
);
GO
-- SP Agregar
CREATE OR ALTER PROCEDURE dbo.spAgregar
    -- Inputs
    @Nombre              VARCHAR(255) = NULL,   
    @Descripcion         VARCHAR(255) = NULL,  
    -- Outputs
    @CodigoRetorno       INT OUTPUT,            
    @DescripcionRetorno  NVARCHAR(200) OUTPUT,  
    @NuevoId             INT OUTPUT             
AS
BEGIN
    SET NOCOUNT ON;   -- Evitaremos mensajes extra de "x filas afctadas"
    SET XACT_ABORT ON; -- Si hay error, aborta la transaccion
    BEGIN TRY 
        BEGIN TRAN; 
        INSERT INTO dbo.tblExamen (Nombre, Descripcion)
        VALUES (@Nombre, @Descripcion);
        SET @NuevoId = SCOPE_IDENTITY();
        COMMIT; 
        SET @CodigoRetorno = 0;
        SET @DescripcionRetorno = N'Registro insertado satisfactoriamente';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK;
        SET @CodigoRetorno = ERROR_NUMBER();
        SET @DescripcionRetorno = CONCAT(N'Error ', ERROR_NUMBER(), N': ', ERROR_MESSAGE());
        SET @NuevoId = NULL;
    END CATCH
END
GO
-- SP: Actualizar
CREATE OR ALTER PROCEDURE dbo.spActualizar
    -- Inputs
    @IdExamen            INT,                    
    @Nombre              VARCHAR(255) = NULL,    
    @Descripcion         VARCHAR(255) = NULL,    
    -- Outputs
    @CodigoRetorno       INT OUTPUT,
    @DescripcionRetorno  NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        UPDATE dbo.tblExamen
        SET Nombre = @Nombre,
            Descripcion = @Descripcion
        WHERE idExamen = @IdExamen;
        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK;
            SET @CodigoRetorno = 1; 
            SET @DescripcionRetorno = N'No existe un registro con el Id especificado.';
            RETURN;
        END
        COMMIT;
        SET @CodigoRetorno = 0;
        SET @DescripcionRetorno = N'Registro actualizado satisfactoriamente';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK;
        SET @CodigoRetorno = ERROR_NUMBER();
        SET @DescripcionRetorno = CONCAT(N'Error ', ERROR_NUMBER(), N': ', ERROR_MESSAGE());
    END CATCH
END
GO
-- SP: Eliminar
CREATE OR ALTER PROCEDURE dbo.spEliminar
    -- Input
    @IdExamen            INT,     
    -- Outputs
    @CodigoRetorno       INT OUTPUT,       
    @DescripcionRetorno  NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;       
        DELETE FROM dbo.tblExamen
        WHERE idExamen = @IdExamen;
        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK; 
            SET @CodigoRetorno = 1;  
            SET @DescripcionRetorno = N'No existe un registro con el Id especificado.';
            RETURN;
        END
        COMMIT;
        SET @CodigoRetorno = 0;
        SET @DescripcionRetorno = N'Registro eliminado satisfactoriamente';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK;
        SET @CodigoRetorno = ERROR_NUMBER();
        SET @DescripcionRetorno = CONCAT(N'Error ', ERROR_NUMBER(), N': ', ERROR_MESSAGE());
    END CATCH
END
GO
-- SP: Consultar
CREATE OR ALTER PROCEDURE dbo.spConsultar
    -- inputs 
    @IdExamen           INT = NULL,
    @Nombre             VARCHAR(255) = NULL,
    @Descripcion        VARCHAR(255) = NULL,
    -- Outputs
    @CodigoRetorno      INT OUTPUT,
    @DescripcionRetorno NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Normaliza cadenas vacías a NULL (para no filtrar)
        SET @Nombre = NULLIF(LTRIM(RTRIM(@Nombre)), ''); -- quitar espacio izquierda y derecha 
        SET @Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), ''); -- quitar espacio izquierda y derecha 
        SELECT
            idExamen   AS Id,
            Nombre,
            Descripcion
        FROM dbo.tblExamen
        -- Busqueda por 3 o ni un parametro 
        WHERE (@IdExamen  IS NULL OR idExamen = @IdExamen)
          AND (@Nombre    IS NULL OR Nombre      LIKE '%' + @Nombre + '%')
          AND (@Descripcion IS NULL OR Descripcion LIKE '%' + @Descripcion + '%')
        ORDER BY idExamen;
        SET @CodigoRetorno = 0;
        SET @DescripcionRetorno = N'Consulta realizada satisfactoriamente';
    END TRY
    BEGIN CATCH
        SET @CodigoRetorno = ERROR_NUMBER();
        SET @DescripcionRetorno = CONCAT(N'Error ', ERROR_NUMBER(), N': ', ERROR_MESSAGE());
    END CATCH
END
GO
