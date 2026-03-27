------------------ MOSTRAR ------------------------

--GLOBOS
SELECT p.nombre, g.color, g.tamano, g.marca
FROM Productos p
JOIN Producto_Globos g 
ON p.id_producto = g.id_producto
WHERE p.tipo_producto = 'Globo';

--BASES
SELECT p.nombre, b.material, b.tipo_base
FROM Productos p
JOIN Producto_Bases b
ON p.id_producto = b.id_producto
WHERE p.tipo_producto = 'Base';

----------------------------------------------------------------

--REGISTRO

INSERT INTO Productos (tipo_producto, nombre)
VALUES ('Globo','Globo latex azul');

SELECT * FROM PRODUCTOS

INSERT INTO Producto_Globos (id_producto, color, tamano, marca)
VALUES (1,'Azul','12','Sempertex');

SELECT * FROM Producto_Globos