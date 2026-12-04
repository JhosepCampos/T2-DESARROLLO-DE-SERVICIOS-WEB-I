USE BDPASAJESAEROPUERTO;
GO

INSERT INTO Pasajeros (nombres, apellidos, dni, telefono) VALUES
('Carlos', 'Mendoza Silva', '71234561', '987654321'),
('Ana', 'Torres Quispe', '72345672', '987654322'),
('Luis', 'Fernández Rojas', '73456783', '987654323'),
('María', 'Gómez Paredes', '74567894', '987654324'),
('Jorge', 'Castillo Vega', '75678905', '987654325'),
('Sofía', 'Ramírez Díaz', '76789016', '987654326');
GO

INSERT INTO Vuelos (ruta, aerolinea, fecha_salida) VALUES
('Lima - Cusco', 'LATAM Airlines', '2026-12-10 08:30:00'),
('Lima - Arequipa', 'Sky Airline', '2026-12-11 10:15:00'),
('Lima - Piura', 'JetSMART', '2026-12-12 14:00:00'),
('Cusco - Lima', 'LATAM Airlines', '2026-12-15 18:45:00');
GO

INSERT INTO Pasajes (id_pasajero, id_vuelo, fecha_compra, precio_pagado, estado) VALUES
(1, 1, '2026-12-01', 320.50, 'Confirmado'),
(2, 2, '2026-12-01', 210.00, 'Confirmado'),
(3, 3, '2026-12-02', 185.00, 'Pendiente'),
(4, 4, '2026-12-02', 340.00, 'Confirmado'),
(5, 1, '2026-12-03', 310.00, 'Confirmado'),
(6, 2, '2026-12-03', 225.00, 'Cancelado'),
(1, 3, '2026-12-03', 190.00, 'Confirmado'),
(2, 4, '2026-12-03', 350.00, 'Confirmado');
GO