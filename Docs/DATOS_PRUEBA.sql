-- ==========================================================
-- SCRIPT DE INSERCIÓN DE DATOS DE PRUEBA (SUGAR EVE SYSTEM)
-- Base de Datos Objetivo: Authentication (según appsettings)
-- ==========================================================
USE Authentication;
GO

-- 1. Insertar Usuarios
INSERT INTO Usuarios (Nombre, Password, Rol) VALUES 
('Administrador Principal', '123456', 'Admin'),
('Vendedor 1', '123456', 'Ventas'),
('Soporte Tecnico', '123456', 'Soporte'),
('Samy', '123456', 'Admin');

-- 2. Insertar Inventario
INSERT INTO Inventario (Codigo, Descripcion, Tipo, Cantidad, Foto) VALUES 
('INV-001', 'Mesa de Dulces Vintage 1', 'Mobiliario', 2, '/img/inventario/mesa1.jpg'),
('INV-002', 'Cilindro Blanco para Bases', 'Mobiliario', 5, '/img/inventario/cilindro.jpg'),
('INV-003', 'Máquina de Palomitas', 'Equipo', 1, '/img/inventario/palomitas.jpg'),
('INV-004', 'Máquina Algodonera', 'Equipo', 2, '/img/inventario/algodones.jpg'),
('INV-005', 'Set de Letras LOVE Neón', 'Decoración', 1, '/img/inventario/love.jpg');

-- 3. Insertar Servicios
INSERT INTO Servicios (Nombre, Descripcion, Icono) VALUES 
('Barra de Snacks', 'Servicio completo de barra de snacks salados y dulces', 'fas fa-hamburger'),
('Mesa de Dulces', 'Mesa de dulces decorada para eventos sociales', 'fas fa-candy-cane'),
('Mini Feria', 'Múltiples puestos de feria para fiestas infantiles', 'fas fa-ticket-alt'),
('Decoración con Globos', 'Arcos, torres y arreglos con globos', 'fas fa-balloon'),
('Alquiler de Mobiliario', 'Renta de mesas, sillas, bases y fondos (Backdrops)', 'fas fa-chair');

-- 4. Insertar Checklists
-- Se asume que el ID de 'Barra de Snacks' es 1, 'Mesa de Dulces' es 2, etc. (según los inserts anteriores)
INSERT INTO Checklists (ServicioId, Nombre, Descripcion) VALUES 
(1, 'Checklist Barra Snacks', 'Elementos básicos y comestibles para la barra de snacks'),
(1, 'Equipo Barra Snacks', 'Máquinas y mobiliario a cargar'),
(2, 'Checklist Mesa Dulces', 'Lista de dulces empacados y a granel para la mesa'),
(2, 'Bases y Cristalería', 'Jarrones, bases y cristalería fina para adornar'),
(4, 'Materiales Globos', 'Tanque de Helio, infladoras, cintas y calibradores');

-- 5. Insertar Clientes
INSERT INTO Clientes (Nombre, Telefono, Email) VALUES 
('Juan Pérez', '555-123-4567', 'juan.perez@email.com'),
('María García', '555-987-6543', 'maria.garcia@email.com'),
('Corporativo S.A.', '555-000-1111', 'eventos@corporativo.com'),
('Elena Torres', '555-222-3333', 'elena.t@email.com');

-- 6. Insertar Cotizaciones
-- Se asume Clientes IDs: 1, 2. Servicios IDs: 1, 2, 4.
INSERT INTO Cotizaciones (ClienteId, Evento, ServicioId, FechaEvento, Monto, Estado, FechaCreacion) VALUES 
(1, 'Boda Juan y Ana', 2, '2026-06-15', 5500.00, 'Aprobada', GETDATE()),
(2, 'XV Años Sofía', 4, '2026-05-20', 3200.00, 'Pendiente', GETDATE()),
(3, 'Fiesta Fin de Año', 3, '2026-12-10', 12000.00, 'Pendiente', GETDATE()),
(4, 'Bautizo Santi', 1, '2026-04-05', 4500.00, 'Aprobada', GETDATE());

-- 7. Insertar Detalle Cotizacion
-- Se desgloza el precio para algunas cotizaciones (CotizacionId 1 y 2)
INSERT INTO DetalleCotizacion (CotizacionId, ServicioId, Precio) VALUES 
(1, 2, 4000.00), -- Servicio de Mesa de dulces
(1, 5, 1500.00), -- Alquiler de mobiliario asociado
(2, 4, 3200.00); -- Decoración con Globos

-- 8. Insertar Productos (Globos y Bases)
-- TIPOS PERMITIDOS: 'Globo' o 'Base'
INSERT INTO Productos (tipo_producto, nombre, foto_url) VALUES 
('Globo', 'Globo Látex Standard 12"', '/img/productos/globo1.jpg'),
('Globo', 'Globo Cromo 10"', '/img/productos/globo2.jpg'),
('Base', 'Estructura Aro Metálico 2m', '/img/productos/aro_metal.jpg'),
('Base', 'Mampara de Madera Blanca 2x1m', '/img/productos/mampara.jpg');

-- 9. Insertar Detalles de Productos Globos (Ids 1 y 2)
INSERT INTO Producto_Globos (id_producto, color, tamano, marca) VALUES 
(1, 'Azul Rey', '12 pulgadas', 'Qualatex'),
(2, 'Dorado', '10 pulgadas', 'Sempertex');

-- 10. Insertar Detalles de Productos Bases (Ids 3 y 4)
INSERT INTO Producto_Bases (id_producto, material, tipo_base) VALUES 
(3, 'Metal', 'Aro Circular'),
(4, 'Madera (MDF)', 'Mampara Cuadrada');

-- 11. Insertar Seriales de Bases Disponibles en Inventario
INSERT INTO Bases_Seriales (unicodigo, id_producto, estado) VALUES 
('SN-ARO-001', 3, 'Disponible'),
('SN-ARO-002', 3, 'En Mantenimiento'),
('SN-MAM-001', 4, 'Ocupado'),
('SN-MAM-002', 4, 'Disponible');
