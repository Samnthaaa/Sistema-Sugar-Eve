CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Password NVARCHAR(200),
    Rol NVARCHAR(50)
);

SELECT * FROM Usuarios
---------------------------

CREATE TABLE Inventario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(20),
    Descripcion NVARCHAR(200),
    Tipo NVARCHAR(50),
    Cantidad INT,
    Foto NVARCHAR(200)
);

SELECT * FROM Inventario
---------------------------

CREATE TABLE Servicios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Descripcion NVARCHAR(200),
    Icono NVARCHAR(100)
);

SELECT * FROM Servicios
---------------------------

CREATE TABLE Checklists (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ServicioId INT,
    Nombre NVARCHAR(100),
    Descripcion NVARCHAR(200),

    FOREIGN KEY (ServicioId) REFERENCES Servicios(Id)
);

SELECT * FROM Checklists
---------------------------

CREATE TABLE Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Telefono NVARCHAR(20),
    Email NVARCHAR(100)
);

SELECT * FROM Clientes

----------------------------------------------

CREATE TABLE Cotizaciones (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId INT,
    Evento NVARCHAR(100),
    ServicioId INT,
    FechaEvento DATE,
    Monto DECIMAL(10,2),
    Estado NVARCHAR(50),
    FechaCreacion DATE,

    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id),
    FOREIGN KEY (ServicioId) REFERENCES Servicios(Id)
);

SELECT * FROM Cotizaciones
----------------------------------

CREATE TABLE DetalleCotizacion (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CotizacionId INT,
    ServicioId INT,
    Precio DECIMAL(10,2),

    FOREIGN KEY (CotizacionId) REFERENCES Cotizaciones(Id),
    FOREIGN KEY (ServicioId) REFERENCES Servicios(Id)
);

SELECT * FROM DetalleCotizacion







-------------------------------------------------------------------

/*INVENTARIO GLOBOS Y BASES*/
CREATE TABLE Productos (
    id_producto INT IDENTITY PRIMARY KEY,
    tipo_producto NVARCHAR(20) NOT NULL,
    nombre NVARCHAR(150) NOT NULL,
    foto_url NVARCHAR(255),

    CONSTRAINT CK_Productos_Tipo
    CHECK (tipo_producto IN ('Globo', 'Base'))
);
SELECT * FROM Productos
-----------------------------------------------------
CREATE TABLE Producto_Globos (
    id_producto INT PRIMARY KEY,
    color NVARCHAR(50),
    tamano NVARCHAR(50),
    marca NVARCHAR(50),

    FOREIGN KEY (id_producto)
        REFERENCES Productos(id_producto)
);

CREATE TABLE Producto_Bases (
    id_producto INT PRIMARY KEY,
    material NVARCHAR(50),
    tipo_base NVARCHAR(50),

    FOREIGN KEY (id_producto)
        REFERENCES Productos(id_producto)
);


CREATE TABLE Bases_Seriales (
    unicodigo NVARCHAR(50) PRIMARY KEY,
    id_producto INT NOT NULL,
    estado NVARCHAR(20) DEFAULT 'Disponible',

    FOREIGN KEY (id_producto)
        REFERENCES Productos(id_producto)
);