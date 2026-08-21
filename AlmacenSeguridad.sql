

CREATE DATABASE AlmacenSeguridadCiudadana;
GO

USE AlmacenSeguridadCiudadana;
GO

USE AlmacenSeguridadCiudadana;
GO

   -- 1. TABLA ROL

CREATE TABLE Rol (
    IdRol INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(150),
    Estado BIT NOT NULL DEFAULT 1
);
GO


 -- 2. TABLA USUARIO
 
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Apellido VARCHAR(100) NOT NULL,
    Usuario VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    IdRol INT NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Usuario_Rol
        FOREIGN KEY (IdRol)
        REFERENCES Rol(IdRol)
);
GO


-- 3. TABLA CATEGORIA


CREATE TABLE Categoria (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(200),
    Estado BIT NOT NULL DEFAULT 1
);
GO



--4. TABLA UBICACION


CREATE TABLE Ubicacion (
    IdUbicacion INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(200),
    Estado BIT NOT NULL DEFAULT 1
);
GO



  -- 5. TABLA BIEN

CREATE TABLE Bien (
    IdBien INT IDENTITY(1,1) PRIMARY KEY,
    Codigo VARCHAR(50) NOT NULL UNIQUE,
    Nombre VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(250),
    Marca VARCHAR(100),
    Modelo VARCHAR(100),
    IdCategoria INT NOT NULL,
    IdUbicacion INT NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    Estado VARCHAR(50) NOT NULL DEFAULT 'Disponible',

    CONSTRAINT FK_Bien_Categoria
        FOREIGN KEY (IdCategoria)
        REFERENCES Categoria(IdCategoria),

    CONSTRAINT FK_Bien_Ubicacion
        FOREIGN KEY (IdUbicacion)
        REFERENCES Ubicacion(IdUbicacion),

    CONSTRAINT CK_Bien_Stock
        CHECK (Stock >= 0)
);
GO


   -- 6. TABLA MOVIMIENTO


CREATE TABLE Movimiento (
    IdMovimiento INT IDENTITY(1,1) PRIMARY KEY,
    TipoMovimiento VARCHAR(20) NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    IdUsuario INT NOT NULL,
    Observacion VARCHAR(250),

    CONSTRAINT FK_Movimiento_Usuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT CK_Movimiento_Tipo
        CHECK (TipoMovimiento IN ('ENTRADA', 'SALIDA'))
);
GO



   -- 7. TABLA DETALLE_MOVIMIENTO


CREATE TABLE Detalle_Movimiento (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdMovimiento INT NOT NULL,
    IdBien INT NOT NULL,
    Cantidad INT NOT NULL,

    CONSTRAINT FK_DetalleMovimiento_Movimiento
        FOREIGN KEY (IdMovimiento)
        REFERENCES Movimiento(IdMovimiento),

    CONSTRAINT FK_DetalleMovimiento_Bien
        FOREIGN KEY (IdBien)
        REFERENCES Bien(IdBien),

    CONSTRAINT CK_DetalleMovimiento_Cantidad
        CHECK (Cantidad > 0)
);
GO



   --8. TABLA REQUERIMIENTO

CREATE TABLE Requerimiento (
    IdRequerimiento INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    IdUsuario INT NOT NULL,
    Estado VARCHAR(20) NOT NULL DEFAULT 'PENDIENTE',
    Observacion VARCHAR(250),

    CONSTRAINT FK_Requerimiento_Usuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT CK_Requerimiento_Estado
        CHECK (Estado IN ('PENDIENTE', 'ATENDIDO', 'RECHAZADO'))
);
GO


   -- 9. TABLA DETALLE_REQUERIMIENTO


CREATE TABLE Detalle_Requerimiento (
    IdDetalleReq INT IDENTITY(1,1) PRIMARY KEY,
    IdRequerimiento INT NOT NULL,
    IdBien INT NOT NULL,
    Cantidad INT NOT NULL,

    CONSTRAINT FK_DetalleRequerimiento_Requerimiento
        FOREIGN KEY (IdRequerimiento)
        REFERENCES Requerimiento(IdRequerimiento),

    CONSTRAINT FK_DetalleRequerimiento_Bien
        FOREIGN KEY (IdBien)
        REFERENCES Bien(IdBien),

    CONSTRAINT CK_DetalleRequerimiento_Cantidad
        CHECK (Cantidad > 0)
);
GO



   -- REGISTROS



-- ROLES 

INSERT INTO Rol (Nombre, Descripcion)
VALUES
('Administrador', 'Administrador general del sistema'),
('Encargado de Almacén', 'Responsable de gestionar el almacén'),
('Supervisor', 'Responsable de supervisar y consultar información');
GO


--USUARIOS 

INSERT INTO Usuario
    (Nombre, Apellido, Usuario, Password, IdRol)
VALUES
('Administrador', 'Sistema', 'admin', '123456', 1),
('Juan', 'Perez', 'jperez', '123456', 2),
('Carlos', 'Gomez', 'cgomez', '123456', 3);
GO


-- CATEGORIAS 

INSERT INTO Categoria (Nombre, Descripcion)
VALUES
('Equipos Tecnológicos', 'Equipos electrónicos y tecnológicos'),
('Herramientas', 'Herramientas utilizadas para trabajos de mantenimiento'),
('Equipos de Protección', 'Elementos utilizados para protección del personal'),
('Repuestos', 'Repuestos destinados al mantenimiento de equipos y vehículos'),
('Materiales', 'Materiales de uso general del almacén');
GO


-- UBICACIONES 

INSERT INTO Ubicacion (Nombre, Descripcion)
VALUES
('Estante A-01', 'Estante principal del almacén'),
('Estante A-02', 'Estante secundario del almacén'),
('Gabinete B-01', 'Gabinete para equipos tecnológicos'),
('Depósito Principal', 'Zona principal de almacenamiento'),
('Gabinete B-02', 'Gabinete para equipos pequeños');
GO


 -- BIENES 

INSERT INTO Bien
    (Codigo, Nombre, Descripcion, Marca, Modelo, IdCategoria, IdUbicacion, Stock, Estado)
VALUES
('B001', 'Radio Portátil', 'Radio portátil para comunicación', 'Motorola', 'DEP450', 1, 3, 15, 'Disponible'),
('B002', 'Laptop', 'Equipo portátil para uso administrativo', 'Lenovo', 'ThinkPad E14', 1, 3, 8, 'Disponible'),
('B003', 'Taladro', 'Taladro eléctrico para mantenimiento', 'Bosch', 'GBM 350', 2, 2, 5, 'Disponible'),
('B004', 'Chaleco de Seguridad', 'Chaleco para personal operativo', '3M', 'Reflectivo', 3, 1, 30, 'Disponible'),
('B005', 'Linterna', 'Linterna portátil de uso operativo', 'Energizer', 'LED Pro', 3, 5, 20, 'Disponible'),
('B006', 'Batería Vehicular', 'Batería para vehículos institucionales', 'Bosch', 'S4', 4, 4, 10, 'Disponible');
GO



  -- MOVIMIENTOS DE PRUEBA
   

INSERT INTO Movimiento
    (TipoMovimiento, Fecha, IdUsuario, Observacion)
VALUES
('ENTRADA', GETDATE(), 2, 'Ingreso inicial de bienes'),
('SALIDA', GETDATE(), 2, 'Entrega de bienes al personal operativo');
GO


-- DETALLE DE MOVIMIENTOS 

INSERT INTO Detalle_Movimiento
    (IdMovimiento, IdBien, Cantidad)
VALUES
(1, 1, 5),
(1, 4, 10),
(1, 5, 8),
(2, 1, 2),
(2, 4, 5);
GO



   -- REQUERIMIENTOS DE PRUEBA
  
INSERT INTO Requerimiento
    (Fecha, IdUsuario, Estado, Observacion)
VALUES
(GETDATE(), 2, 'PENDIENTE', 'Solicitud de equipos para personal operativo'),
(GETDATE(), 3, 'ATENDIDO', 'Solicitud atendida por el almacén');
GO


-- DETALLE DE REQUERIMIENTOS 

INSERT INTO Detalle_Requerimiento
    (IdRequerimiento, IdBien, Cantidad)
VALUES
(1, 1, 3),
(1, 4, 5),
(2, 5, 4);
GO

SELECT * FROM Rol;
SELECT * FROM Usuario;
SELECT * FROM Categoria;
SELECT * FROM Ubicacion;
SELECT * FROM Bien;
SELECT * FROM Movimiento;
SELECT * FROM Detalle_Movimiento;
SELECT * FROM Requerimiento;
SELECT * FROM Detalle_Requerimiento;

INSERT INTO Rol (Nombre, Descripcion)
VALUES
('Usuario/Área Usuaria', 'Usuario responsable de registrar requerimientos de bienes');
GO

SELECT * FROM Rol;
INSERT INTO Usuario
(
    Nombre,
    Apellido,
    Usuario,
    Password,
    IdRol
)
VALUES
(
    'Pedro',
    'Quispe',
    'pquispe',
    '123456',
    4
);
GO

SELECT 
    U.IdUsuario,
    U.Nombre,
    U.Apellido,
    U.Usuario,
    R.Nombre AS Rol,
    U.Estado
FROM Usuario U
INNER JOIN Rol R
    ON U.IdRol = R.IdRol;
GO

CREATE PROCEDURE sp_ListarCategorias
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdCategoria,
        Nombre,
        Descripcion,
        Estado
    FROM Categoria
    WHERE Estado = 1
    ORDER BY Nombre;
END;
GO
CREATE PROCEDURE sp_RegistrarCategoria
    @Nombre VARCHAR(100),
    @Descripcion VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Categoria
    (
        Nombre,
        Descripcion,
        Estado
    )
    VALUES
    (
        @Nombre,
        @Descripcion,
        1
    );
END;
GO

CREATE PROCEDURE sp_ActualizarCategoria
    @IdCategoria INT,
    @Nombre VARCHAR(100),
    @Descripcion VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Categoria
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion
    WHERE IdCategoria = @IdCategoria;
END;
GO
EXEC sp_ListarCategorias;
EXEC sp_RegistrarCategoria
    'Vehículos',
    'Bienes relacionados con vehículos institucionales';

EXEC sp_ListarCategorias;
EXEC sp_ActualizarCategoria
    6,
    'Vehículos Institucionales',
    'Vehículos y accesorios institucionales';
    EXEC sp_ListarCategorias;

EXEC sp_ListarCategorias;

SELECT 
    name AS Procedimiento
FROM sys.procedures
WHERE name LIKE 'sp_%Categoria%'
ORDER BY name;
EXEC sp_helptext 'sp_RegistrarCategoria';
GO

EXEC sp_helptext 'sp_ActualizarCategoria';
GO

SELECT *
FROM Categoria
ORDER BY IdCategoria;
SELECT *
FROM Categoria
WHERE IdCategoria = 7;
EXEC sp_ActualizarCategoria
    @IdCategoria = 7,
    @Nombre = 'Uniformes de Seguridad',
    @Descripcion = 'Uniformes destinados al personal operativo de Seguridad Ciudadana';
GO
SELECT *
FROM Categoria
WHERE IdCategoria = 7;

SELECT name AS Procedimiento
FROM sys.procedures
WHERE name LIKE 'sp_%Ubicacion%'
ORDER BY name;

USE AlmacenSeguridadCiudadana;
GO

-- =============================================
-- 1. LISTAR UBICACIONES
-- =============================================

CREATE OR ALTER PROCEDURE sp_ListarUbicaciones
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdUbicacion,
        Nombre,
        Descripcion,
        Estado
    FROM Ubicacion
    WHERE Estado = 1
    ORDER BY IdUbicacion;
END;
GO


-- =============================================
-- 2. REGISTRAR UBICACIÓN
-- =============================================

CREATE OR ALTER PROCEDURE sp_RegistrarUbicacion
    @Nombre VARCHAR(100),
    @Descripcion VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Ubicacion
    (
        Nombre,
        Descripcion,
        Estado
    )
    VALUES
    (
        @Nombre,
        @Descripcion,
        1
    );
END;
GO


-- =============================================
-- 3. ACTUALIZAR UBICACIÓN
-- =============================================

CREATE OR ALTER PROCEDURE sp_ActualizarUbicacion
    @IdUbicacion INT,
    @Nombre VARCHAR(100),
    @Descripcion VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Ubicacion
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion
    WHERE IdUbicacion = @IdUbicacion;
END;
GO
SELECT *
FROM Ubicacion
ORDER BY IdUbicacion;
EXEC sp_ListarUbicaciones;
SELECT name AS Procedimiento
FROM sys.procedures
WHERE name LIKE 'sp_%Ubicacion%'
ORDER BY name;

SELECT *
FROM Ubicacion
ORDER BY IdUbicacion;

USE AlmacenSeguridadCiudadana;
GO

CREATE OR ALTER PROCEDURE sp_ListarBienes
AS
BEGIN
    SELECT
        IdBien,
        Codigo,
        Nombre,
        Descripcion,
        Marca,
        Modelo,
        IdCategoria,
        IdUbicacion,
        Stock,
        Estado
    FROM Bien
    ORDER BY IdBien;
END;
GO

CREATE OR ALTER PROCEDURE sp_RegistrarBien
    @Codigo VARCHAR(50),
    @Nombre VARCHAR(150),
    @Descripcion VARCHAR(250),
    @Marca VARCHAR(100),
    @Modelo VARCHAR(100),
    @IdCategoria INT,
    @IdUbicacion INT,
    @Stock INT,
    @Estado VARCHAR(50)
AS
BEGIN
    INSERT INTO Bien
    (
        Codigo,
        Nombre,
        Descripcion,
        Marca,
        Modelo,
        IdCategoria,
        IdUbicacion,
        Stock,
        Estado
    )
    VALUES
    (
        @Codigo,
        @Nombre,
        @Descripcion,
        @Marca,
        @Modelo,
        @IdCategoria,
        @IdUbicacion,
        @Stock,
        @Estado
    );
END;
GO

CREATE OR ALTER PROCEDURE sp_ActualizarBien
    @IdBien INT,
    @Codigo VARCHAR(50),
    @Nombre VARCHAR(150),
    @Descripcion VARCHAR(250),
    @Marca VARCHAR(100),
    @Modelo VARCHAR(100),
    @IdCategoria INT,
    @IdUbicacion INT,
    @Stock INT,
    @Estado VARCHAR(50)
AS
BEGIN
    UPDATE Bien
    SET
        Codigo = @Codigo,
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        Marca = @Marca,
        Modelo = @Modelo,
        IdCategoria = @IdCategoria,
        IdUbicacion = @IdUbicacion,
        Stock = @Stock,
        Estado = @Estado
    WHERE IdBien = @IdBien;
END;
GO
EXEC sp_ListarBienes;

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
SELECT name
FROM sys.procedures
WHERE name LIKE '%Movimiento%';

EXEC sp_help 'Movimiento';
EXEC sp_help 'Detalle_Movimiento';

SELECT * 
FROM Movimiento;
SELECT * 
FROM Detalle_Movimiento;
SELECT
    fk.name AS ForeignKey,
    tp.name AS Tabla,
    cp.name AS Columna,
    tr.name AS TablaReferenciada,
    cr.name AS ColumnaReferenciada
FROM sys.foreign_keys fk
INNER JOIN sys.tables tp
    ON fk.parent_object_id = tp.object_id
INNER JOIN sys.tables tr
    ON fk.referenced_object_id = tr.object_id
INNER JOIN sys.foreign_key_columns fkc
    ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.columns cp
    ON fkc.parent_object_id = cp.object_id
    AND fkc.parent_column_id = cp.column_id
INNER JOIN sys.columns cr
    ON fkc.referenced_object_id = cr.object_id
    AND fkc.referenced_column_id = cr.column_id
WHERE tp.name IN ('Movimiento', 'Detalle_Movimiento')
   OR tr.name IN ('Movimiento', 'Detalle_Movimiento');

   SELECT 
    cc.name AS Restriccion,
    cc.definition AS Regla
FROM sys.check_constraints cc
WHERE cc.name = 'CK_Movimiento_Tipo';

USE AlmacenSeguridadCiudadana;
GO

-- =============================================
-- LISTAR MOVIMIENTOS
-- =============================================
CREATE OR ALTER PROCEDURE sp_ListarMovimientos
AS
BEGIN
    SELECT
        IdMovimiento,
        TipoMovimiento,
        Fecha,
        IdUsuario,
        Observacion
    FROM Movimiento
    ORDER BY IdMovimiento;
END;
GO


-- =============================================
-- REGISTRAR MOVIMIENTO
-- =============================================
CREATE OR ALTER PROCEDURE sp_RegistrarMovimiento
    @TipoMovimiento VARCHAR(20),
    @IdUsuario INT,
    @Observacion VARCHAR(250) = NULL
AS
BEGIN
    INSERT INTO Movimiento
    (
        TipoMovimiento,
        IdUsuario,
        Observacion
    )
    VALUES
    (
        @TipoMovimiento,
        @IdUsuario,
        @Observacion
    );
END;
GO
-- =============================================
-- ACTUALIZAR MOVIMIENTO
-- =============================================
CREATE OR ALTER PROCEDURE sp_ActualizarMovimiento
    @IdMovimiento INT,
    @TipoMovimiento VARCHAR(20),
    @IdUsuario INT,
    @Observacion VARCHAR(250) = NULL
AS
BEGIN
    UPDATE Movimiento
    SET
        TipoMovimiento = @TipoMovimiento,
        IdUsuario = @IdUsuario,
        Observacion = @Observacion
    WHERE IdMovimiento = @IdMovimiento;
END;
GO

SELECT name AS Procedimiento
FROM sys.procedures
WHERE name LIKE 'sp_%Movimiento%'
ORDER BY name;

USE AlmacenSeguridadCiudadana;
GO

-- LISTAR
CREATE OR ALTER PROCEDURE sp_ListarDetalleMovimientos
AS
BEGIN
    SELECT
        IdDetalle,
        IdMovimiento,
        IdBien,
        Cantidad
    FROM Detalle_Movimiento
    ORDER BY IdDetalle;
END;
GO

-- REGISTRAR
CREATE OR ALTER PROCEDURE sp_RegistrarDetalleMovimiento
    @IdMovimiento INT,
    @IdBien INT,
    @Cantidad INT
AS
BEGIN
    INSERT INTO Detalle_Movimiento
    (
        IdMovimiento,
        IdBien,
        Cantidad
    )
    VALUES
    (
        @IdMovimiento,
        @IdBien,
        @Cantidad
    );
END;
GO

-- ACTUALIZAR
CREATE OR ALTER PROCEDURE sp_ActualizarDetalleMovimiento
    @IdDetalle INT,
    @IdMovimiento INT,
    @IdBien INT,
    @Cantidad INT
AS
BEGIN
    UPDATE Detalle_Movimiento
    SET
        IdMovimiento = @IdMovimiento,
        IdBien = @IdBien,
        Cantidad = @Cantidad
    WHERE IdDetalle = @IdDetalle;
END;
GO

SELECT name AS Procedimiento
FROM sys.procedures
WHERE name LIKE 'sp_%DetalleMovimiento%'
ORDER BY name;

SELECT *
FROM Detalle_Movimiento
ORDER BY IdDetalle;

SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Usuario'
ORDER BY ORDINAL_POSITION;

SELECT 
    name
FROM sys.procedures
WHERE name LIKE '%Usuario%'
ORDER BY name;

SELECT *
FROM Usuario;

USE AlmacenSeguridadCiudadana;
GO

CREATE PROCEDURE sp_ListarUsuarios
AS
BEGIN
    SELECT
        IdUsuario,
        Nombre,
        Apellido,
        Usuario,
        Password,
        IdRol,
        FechaRegistro,
        Estado
    FROM Usuario;
END;
GO

CREATE PROCEDURE sp_RegistrarUsuario
    @Nombre VARCHAR(100),
    @Apellido VARCHAR(100),
    @Usuario VARCHAR(50),
    @Password VARCHAR(100),
    @IdRol INT
AS
BEGIN
    INSERT INTO Usuario
    (
        Nombre,
        Apellido,
        Usuario,
        Password,
        IdRol,
        FechaRegistro,
        Estado
    )
    VALUES
    (
        @Nombre,
        @Apellido,
        @Usuario,
        @Password,
        @IdRol,
        GETDATE(),
        1
    );
END;
GO

CREATE PROCEDURE sp_ActualizarUsuario
    @IdUsuario INT,
    @Nombre VARCHAR(100),
    @Apellido VARCHAR(100),
    @Usuario VARCHAR(50),
    @Password VARCHAR(100),
    @IdRol INT,
    @Estado BIT
AS
BEGIN
    UPDATE Usuario
    SET
        Nombre = @Nombre,
        Apellido = @Apellido,
        Usuario = @Usuario,
        Password = @Password,
        IdRol = @IdRol,
        Estado = @Estado
    WHERE IdUsuario = @IdUsuario;
END;
GO

SELECT name
FROM sys.procedures
WHERE name LIKE '%Usuario%'
ORDER BY name;


-- =====================================================================
-- PARTE 2: Procedimientos_Fase2_Rubrica.sql (Rol, Login, Movimiento, AtenderRequerimiento)
-- =====================================================================

USE AlmacenSeguridadCiudadana;
GO

-- =============================================
-- MODULO ROL (faltaba completar) - RF03 / CU03
-- =============================================

CREATE OR ALTER PROCEDURE sp_ListarRoles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdRol,
        Nombre,
        Descripcion,
        Estado
    FROM Rol
    WHERE Estado = 1
    ORDER BY Nombre;
END;
GO

CREATE OR ALTER PROCEDURE sp_RegistrarRol
    @Nombre VARCHAR(50),
    @Descripcion VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Rol
    (
        Nombre,
        Descripcion,
        Estado
    )
    VALUES
    (
        @Nombre,
        @Descripcion,
        1
    );
END;
GO

CREATE OR ALTER PROCEDURE sp_ActualizarRol
    @IdRol INT,
    @Nombre VARCHAR(50),
    @Descripcion VARCHAR(150) = NULL,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Rol
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        Estado = @Estado
    WHERE IdRol = @IdRol;
END;
GO


-- =============================================
-- LOGIN DE USUARIO - RF01 / CU01 / RNF01
-- =============================================

CREATE OR ALTER PROCEDURE sp_LoginUsuario
    @Usuario VARCHAR(50),
    @Password VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.IdUsuario,
        U.Nombre,
        U.Apellido,
        U.Usuario,
        U.IdRol,
        R.Nombre AS Rol
    FROM Usuario U
    INNER JOIN Rol R
        ON U.IdRol = R.IdRol
    WHERE U.Usuario = @Usuario
      AND U.Password = @Password
      AND U.Estado = 1;
END;
GO


-- =============================================
-- CONTROL DE STOCK EN MOVIMIENTOS - RN13 / RN14 / RN15 / CU08 / CU09
-- Se reemplaza el procedimiento para que, ademas de registrar el
-- detalle, actualice el Stock del bien segun el tipo de movimiento
-- (ENTRADA suma, SALIDA resta) y valide que exista stock suficiente
-- antes de permitir una salida.
-- =============================================

CREATE OR ALTER PROCEDURE sp_RegistrarDetalleMovimiento
    @IdMovimiento INT,
    @IdBien INT,
    @Cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Tipo VARCHAR(20);
    DECLARE @StockActual INT;

    SELECT @Tipo = TipoMovimiento
    FROM Movimiento
    WHERE IdMovimiento = @IdMovimiento;

    IF @Tipo IS NULL
    BEGIN
        RAISERROR('El movimiento indicado no existe.', 16, 1);
        RETURN;
    END

    IF @Tipo = 'SALIDA'
    BEGIN
        SELECT @StockActual = Stock
        FROM Bien
        WHERE IdBien = @IdBien;

        IF @StockActual IS NULL OR @StockActual < @Cantidad
        BEGIN
            RAISERROR('No hay stock suficiente para registrar la salida.', 16, 1);
            RETURN;
        END
    END

    INSERT INTO Detalle_Movimiento
    (
        IdMovimiento,
        IdBien,
        Cantidad
    )
    VALUES
    (
        @IdMovimiento,
        @IdBien,
        @Cantidad
    );

    IF @Tipo = 'ENTRADA'
    BEGIN
        UPDATE Bien
        SET Stock = Stock + @Cantidad
        WHERE IdBien = @IdBien;
    END
    ELSE IF @Tipo = 'SALIDA'
    BEGIN
        UPDATE Bien
        SET Stock = Stock - @Cantidad
        WHERE IdBien = @IdBien;
    END
END;
GO


-- =============================================
-- ATENDER REQUERIMIENTO - RN19 / CU13 / CP-09 / CP-10
-- Valida que exista stock suficiente para TODOS los bienes
-- solicitados en el requerimiento; si es asi, descuenta el
-- stock de cada bien y marca el requerimiento como ATENDIDO.
-- Si no hay stock suficiente, rechaza la operacion y el
-- requerimiento se mantiene en su estado actual.
-- =============================================

CREATE OR ALTER PROCEDURE sp_AtenderRequerimiento
    @IdRequerimiento INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM Requerimiento
        WHERE IdRequerimiento = @IdRequerimiento
          AND Estado = 'PENDIENTE'
    )
    BEGIN
        RAISERROR('El requerimiento no existe o ya fue procesado.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM Detalle_Requerimiento DR
        INNER JOIN Bien B
            ON DR.IdBien = B.IdBien
        WHERE DR.IdRequerimiento = @IdRequerimiento
          AND B.Stock < DR.Cantidad
    )
    BEGIN
        RAISERROR('No hay stock suficiente para atender el requerimiento.', 16, 1);
        RETURN;
    END

    UPDATE B
    SET B.Stock = B.Stock - DR.Cantidad
    FROM Bien B
    INNER JOIN Detalle_Requerimiento DR
        ON B.IdBien = DR.IdBien
    WHERE DR.IdRequerimiento = @IdRequerimiento;

    UPDATE Requerimiento
    SET Estado = 'ATENDIDO'
    WHERE IdRequerimiento = @IdRequerimiento;
END;
GO


-- Verificacion rapida
SELECT name AS Procedimiento
FROM sys.procedures
WHERE name IN (
    'sp_ListarRoles',
    'sp_RegistrarRol',
    'sp_ActualizarRol',
    'sp_LoginUsuario',
    'sp_RegistrarDetalleMovimiento',
    'sp_AtenderRequerimiento'
)
ORDER BY name;


-- =====================================================================
-- PARTE 3: Procedimientos_Requerimientos.sql (Requerimiento, DetalleRequerimiento)
-- =====================================================================

USE AlmacenSeguridadCiudadana;
GO

-- =============================================
-- MODULO REQUERIMIENTO (faltaba completar)
-- =============================================

-- 1. LISTAR REQUERIMIENTOS
CREATE OR ALTER PROCEDURE sp_ListarRequerimientos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdRequerimiento,
        Fecha,
        IdUsuario,
        Estado,
        Observacion
    FROM Requerimiento
    ORDER BY IdRequerimiento;
END;
GO

-- 2. REGISTRAR REQUERIMIENTO
CREATE OR ALTER PROCEDURE sp_RegistrarRequerimiento
    @IdUsuario INT,
    @Observacion VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Requerimiento
    (
        IdUsuario,
        Estado,
        Observacion
    )
    VALUES
    (
        @IdUsuario,
        'PENDIENTE',
        @Observacion
    );
END;
GO

-- 3. ACTUALIZAR REQUERIMIENTO (cambio de estado / observacion)
CREATE OR ALTER PROCEDURE sp_ActualizarRequerimiento
    @IdRequerimiento INT,
    @Estado VARCHAR(20),
    @Observacion VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Requerimiento
    SET
        Estado = @Estado,
        Observacion = @Observacion
    WHERE IdRequerimiento = @IdRequerimiento;
END;
GO


-- =============================================
-- MODULO DETALLE_REQUERIMIENTO (faltaba completar)
-- =============================================

-- 1. LISTAR DETALLE DE REQUERIMIENTOS
CREATE OR ALTER PROCEDURE sp_ListarDetalleRequerimientos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdDetalleReq,
        IdRequerimiento,
        IdBien,
        Cantidad
    FROM Detalle_Requerimiento
    ORDER BY IdDetalleReq;
END;
GO

-- 2. REGISTRAR DETALLE DE REQUERIMIENTO
CREATE OR ALTER PROCEDURE sp_RegistrarDetalleRequerimiento
    @IdRequerimiento INT,
    @IdBien INT,
    @Cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Detalle_Requerimiento
    (
        IdRequerimiento,
        IdBien,
        Cantidad
    )
    VALUES
    (
        @IdRequerimiento,
        @IdBien,
        @Cantidad
    );
END;
GO

-- 3. ACTUALIZAR DETALLE DE REQUERIMIENTO
CREATE OR ALTER PROCEDURE sp_ActualizarDetalleRequerimiento
    @IdDetalleReq INT,
    @IdRequerimiento INT,
    @IdBien INT,
    @Cantidad INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Detalle_Requerimiento
    SET
        IdRequerimiento = @IdRequerimiento,
        IdBien = @IdBien,
        Cantidad = @Cantidad
    WHERE IdDetalleReq = @IdDetalleReq;
END;
GO

-- Verificacion rapida
SELECT name AS Procedimiento
FROM sys.procedures
WHERE name LIKE 'sp_%Requerimiento%'
ORDER BY name;
-- Verificacion final: deben salir 9 tablas y 29 procedimientos
SELECT COUNT(*) AS TotalTablas FROM sys.tables;
SELECT COUNT(*) AS TotalProcedimientos FROM sys.procedures;


USE AlmacenSeguridadCiudadana;
SELECT COUNT(*) AS TotalTablas FROM sys.tables;
SELECT COUNT(*) AS TotalProcedimientos FROM sys.procedures;