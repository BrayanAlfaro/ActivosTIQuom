CREATE TABLE Proveedor (
Id INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50) NOT NULL
);

CREATE TABLE Status (
Id INT IDENTITY(1,1) PRIMARY KEY,
Estado VARCHAR(50) NOT NULL
);
INSERT INTO Status (Estado)
VALUES 
('Disponible'),
('Asignado'),
('Mantenimiento'),
('Retirado');

CREATE TABLE Perfil(
id INT IDENTITY(1,1) PRIMARY KEY,
Descripcion VARCHAR(50) NOT NULL,
)

INSERT INTO Perfil (Descripcion)
VALUES
('Administrador'),
('Operador')

CREATE TABLE Lugares(
Id INT IDENTITY(1,1) PRIMARY KEY,
Descripcion VARCHAR(50) NOT NULL,
)

INSERT INTO Lugares(Descripcion)
VALUES 
('Taller'),
('Almacen'),
('Piso 2'),
('Piso 3'),
('Piso 4'),
('Piso 5')

CREATE TABLE ActivoCategoria(
Id INT IDENTITY(1,1) PRIMARY KEY, 
Descripcion VARCHAR(50)
)

INSERT INTO ActivoCategoria(Descripcion)
VALUES 
('Laptop'),
('Celular'),
('Monitor')


CREATE TABLE Usuarios (
Id INT IDENTITY(1,1) PRIMARY KEY,
NumEmpleado AS (RIGHT('00000' + CAST(Id AS VARCHAR(5)), 5)) PERSISTED,
Nombre VARCHAR(100) NOT NULL,
Email VARCHAR(50) NOT NULL,
Perfil INT NOT NULL REFERENCES Perfil(id),
Contrasena VARBINARY(64) NOT NULL,
Salt UNIQUEIDENTIFIER NOT NULL,
Status BIT NOT NULL DEFAULT 1
)

CREATE TABLE Activos (
Id INT IDENTITY(1,1) PRIMARY KEY,
AssetCode AS ('ACT-' + RIGHT('00000' + CAST(Id AS VARCHAR(5)), 5)) PERSISTED,
SerialNumber VARCHAR(100),
CategoryId INT NOT NULL REFERENCES ActivoCategoria(Id),
Brand VARCHAR(100),
Model VARCHAR(100),
OwnershipType BIT NOT NULL,
SupplierId INT NOT NULL REFERENCES Proveedor(Id),
StatusId INT NOT NULL REFERENCES Status(Id),
CurrentLocation INT NOT NULL REFERENCES Lugares(Id),
PurchaseDate DATE,
RentalEndDate DATE,
CreatedAt DATETIME DEFAULT GETDATE(),
UpdatedAt DATETIME DEFAULT GETDATE()
)

CREATE UNIQUE INDEX UX_Activos_SerialNumber
ON Activos(SerialNumber)
WHERE SerialNumber IS NOT NULL;

CREATE TABLE Asignacion(
Id INT IDENTITY(1,1) PRIMARY KEY,
ActivoId INT NOT NULL REFERENCES Activos(Id),
UsuarioId INT NOT NULL REFERENCES Usuarios(Id),
FechaAsignado DATETIME DEFAULT GETDATE(),
AsigandoPorId int NOT NULL REFERENCES Usuarios(Id),
FechaDevuelto DATETIME NULL,
DevueltoPorId INT NULL REFERENCES Usuarios(Id),
Notas VARCHAR(500) NULL
)

CREATE TABLE Historial(
Id INT identity(1,1) PRIMARY KEY,
ActivoId INT NOT NULL REFERENCES Activos(Id),
TipoMovimiento VARCHAR(50) NOT NULL,
EstatusAnetrior INT NOT NULL,
EstatusNuevo INT NOT NULL,
UbicacionAnterior INT NOT NULL REFERENCES Lugares(Id),
UbicacionNueva INT NOT NULL REFERENCES Lugares(Id),
UsuarioId INT NOT NULL REFERENCES Usuarios(Id),
Fecha DATETIME DEFAULT GETDATE(),
Observacón VARCHAR(500) NULL,
)

GO


CREATE PROCEDURE AltaUsuario
@Nombre VARCHAR (100),
@Email VARCHAR(50),
@Perfil INT,
@Contrasena VARCHAR(20)
AS
DECLARE @Salt UNIQUEIDENTIFIER = NEWID()
INSERT INTO Usuarios(
Nombre,
Email,
Perfil,
Contrasena,
Salt)
OUTPUT INSERTED.NumEmpleado
VALUES(
@Nombre,
@Email,
@Perfil,
HASHBYTES('SHA2_512', CAST(@Salt AS NVARCHAR(36)) + @Contrasena),
@Salt
)
GO

EXEC AltaUsuario 'Brayan Alfaro', 'Brayan.Alfaro@gmail.com', 1, 'JoseTorres'

GO

CREATE PROCEDURE ConsultaUsuario 
@NumEmpleado VARCHAR(5) = NULL
AS
SELECT 
U.Id,
U.NumEmpleado,
U.Nombre,
U.Email,
U.Perfil AS PerfilId,
P.Descripcion,
U.Status
FROM 
Usuarios AS U
INNER JOIN Perfil AS P ON U.Perfil = P.id
WHERE @NumEmpleado IS NULL 
OR NumEmpleado = @NumEmpleado

GO

EXEC ConsultaUsuario '01001'
GO

CREATE PROCEDURE BajaUsuario
@NumEmpleado VARCHAR(5)
AS
UPDATE Usuarios 
SET Status = 0
OUTPUT inserted.NumEmpleado
WHERE NumEmpleado = @NumEmpleado


GO

CREATE PROC AltaProveedor
@Nombre VARCHAR(50)
AS
INSERT INTO Proveedor(
Nombre)
OUTPUT inserted.Id, inserted.Nombre
VALUES(
@Nombre
)

GO

exec AltaProveedor 'Prueba'
GO

CREATE PROC ConsultaProveedor
@Id INT = NULL
AS
SELECT
Id,
Nombre
FROM Proveedor
WHERE @Id IS NULL
OR Id = @Id;
GO

EXEC ConsultaProveedor 1
GO

CREATE PROC AltaActivo
@SerialNumber VARCHAR(100),
@CategoryId INT,
@Brand VARCHAR(100),
@Model VARCHAR(100),
@OwnershipType BIT,
@SupplierId INT,
@PurchaseDate DATE = NULL,
@RentalEndDate DATE = NULL
AS
INSERT INTO Activos
(SerialNumber,
CategoryId,
Brand,
Model,
OwnershipType,
SupplierId,
StatusId,
CurrentLocation,
PurchaseDate,
RentalEndDate)
OUTPUT INSERTED.Id
VALUES
(@SerialNumber,
@CategoryId,
@Brand,
@Model,
@OwnershipType,
@SupplierId,
1,
2,
@PurchaseDate,
@RentalEndDate
)
go

DECLARE  @DATE DATETIME = GETDATE()

Exec AltaActivo 'PF4XYZ123', 1, 'Lenovo', 'ThinkPad T14', 1, 1, @DATE

GO

Create PROC ConsultaActivo 
@search varchar(50) = NULL,
@status varchar(50) = NULL,
@category varchar(50) = NULL,
@id int = 0
AS
SELECT 
A.Id,
A.AssetCode,
A.SerialNumber,
A.CategoryId,
AC.Descripcion AS ACDesc,
A.Brand,
A.Model,
A.OwnershipType,
A.SupplierId,
P.Nombre,
A.StatusId,
S.Estado AS StatusDesc,
A.CurrentLocation,
L.Descripcion as LDesc,
A.PurchaseDate,
A.RentalEndDate,
A.CreatedAt,
A.UpdatedAt
FROM Activos AS A
INNER JOIN ActivoCategoria AS AC ON A.CategoryId = AC.id
INNER JOIN Proveedor AS P ON A.SupplierId = P.id
INNER JOIN Status AS S ON A.StatusId = S.Id
INNER JOIN Lugares AS L ON A.CurrentLocation = L.Id
WHERE
	(@id = 0 OR A.Id = @id) 
	AND
    (@search IS NULL OR A.Brand LIKE '%' + @search + '%')
    AND
    (@status IS NULL OR S.Estado LIKE '%' + @status + '%')
    AND
    (@category IS NULL OR AC.Descripcion LIKE '%' + @category + '%')
GO

Exec ConsultaActivo

Go


create proc ActualizaActivo

@Id varchar(50),
@TipoMovimiento varchar(50),
@statusId int,
@locationId int,
@UsuarioId int,
@Notas varchar(500) = ''

AS

DECLARE @EstatusAnterior INT;
DECLARE @UbicacionAnterior INT;


SELECT 
@EstatusAnterior = StatusId,
@UbicacionAnterior = CurrentLocation
FROM Activos
WHERE Id = @Id;

UPDATE Activos
SET 
StatusId = @statusId,
CurrentLocation = @locationId,
UpdatedAt = GetDate()
OUTPUT INSERTED.Id
WHERE Id = @Id

INSERT INTO Historial(
ActivoId,
TipoMovimiento,
EstatusAnetrior,
EstatusNuevo,
UbicacionAnterior,
UbicacionNueva,
UsuarioId,
Observacón)
VALUES(
@Id,
@TipoMovimiento,
@EstatusAnterior,
@statusId,
@UbicacionAnterior,
@locationId,
@UsuarioId,
@Notas)

go


create proc ConsultaAsignacionActivas
@ActivoId int
AS
SELECT 
Id,
ActivoId,
UsuarioId,
FechaAsignado,
AsigandoPorId,
FechaDevuelto,
DevueltoPorId,
Notas
FROM Asignacion 
WHERE ActivoId = @ActivoId and DevueltoPorId IS NULL
go

exec ConsultaAsignacionActivas 1

create proc AsignacionActivo
@ActivoId INT,
@UsuarioId INT,
@AsigandoPorId INT,
@LocationId INT
AS
INSERT INTO Asignacion
(ActivoId,
UsuarioId,
AsigandoPorId)
VALUES(
@ActivoId,
@UsuarioId,
@AsigandoPorId
)

exec ActualizaActivo @ActivoId, 'Asignación', 2, @LocationId, @AsigandoPorId
go

create proc DevolucionActivo
@ActivoId INT,
@DevueltoPorId INT,
@Notas varchar(500),
@AsignacionId INT
AS
UPDATE Asignacion
SET
FechaDevuelto = GETDATE(),
DevueltoPorId = @DevueltoPorId,
Notas = @Notas
WHERE id = @AsignacionId

exec ActualizaActivo @ActivoId, 'Devolucion', 1, 2, @DevueltoPorId, @Notas
Go