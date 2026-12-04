USE BDPASAJESAEROPUERTO;
GO

CREATE OR ALTER PROCEDURE usp_ListarPasajes
AS
BEGIN
    SELECT 
        p.id_pasaje AS id_pasaje,
        p.fecha_compra AS fecha_compra,
        p.precio_pagado AS precio_pagado,
        p.estado AS estado,
        p.id_pasajero AS id_pasajero,
        (pa.nombres + ' ' + pa.apellidos) AS nompasajero,
        p.id_vuelo AS id_vuelo,
        v.ruta AS ruta,
        v.aerolinea AS aerolinea,
        v.fecha_salida AS fecha_salida
    FROM Pasajes p
    INNER JOIN Pasajeros pa ON p.id_pasajero = pa.id_pasajero
    INNER JOIN Vuelos v ON p.id_vuelo = v.id_vuelo
    ORDER BY nompasajero ASC;
END
GO

CREATE OR ALTER PROCEDURE usp_ListarPasajeros
AS
BEGIN
    SELECT 
        id_pasajero,
        (nombres + ' ' + apellidos) AS nompasajero
    FROM Pasajeros
    ORDER BY nompasajero ASC;
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerPasaje
    @id_pasaje INT
AS
BEGIN
    SELECT 
        p.id_pasaje AS id_pasaje,
        p.fecha_compra AS fecha_compra,
        p.precio_pagado AS precio_pagado,
        p.estado AS estado,
        p.id_pasajero AS id_pasajero,
        (pa.nombres + ' ' + pa.apellidos) AS nompasajero,
        p.id_vuelo AS id_vuelo,
        v.ruta AS ruta,
        v.aerolinea AS aerolinea,
        v.fecha_salida AS fecha_salida
    FROM Pasajes p
    INNER JOIN Pasajeros pa ON p.id_pasajero = pa.id_pasajero
    INNER JOIN Vuelos v ON p.id_vuelo = v.id_vuelo
    WHERE p.id_pasaje = @id_pasaje;
END
GO

CREATE OR ALTER PROCEDURE usp_ActualizarPasaje
    @id_pasaje INT,
    @id_pasajero INT,
    @id_vuelo INT,
    @fecha_compra DATE,
    @precio_pagado DECIMAL(10, 2),
    @estado VARCHAR(20)
AS
BEGIN
    UPDATE Pasajes
    SET 
        id_pasajero = @id_pasajero,
        id_vuelo = @id_vuelo,
        fecha_compra = @fecha_compra,
        precio_pagado = @precio_pagado,
        estado = @estado
    WHERE id_pasaje = @id_pasaje;
END
GO