-- =====================================================================
--  TechStock - Script de creación de la base de datos (MySQL 8.0+)
--  Materia: Tecnologías de Programación
--  Maestría en Sistemas Computacionales - ITS de Teziutlán
--
--  Tablas:
--    categorias  1 ──< N  productos  1 ──< N  movimientos_inventario
--
--  ADVERTENCIA: el script elimina y vuelve a crear la base de datos
--  "techstock" para dejarla en un estado inicial conocido.
-- =====================================================================

DROP DATABASE IF EXISTS techstock;
CREATE DATABASE techstock
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE techstock;

-- ---------------------------------------------------------------------
-- 1. CATEGORIAS
-- ---------------------------------------------------------------------
CREATE TABLE categorias (
    id              INT           NOT NULL AUTO_INCREMENT,
    nombre          VARCHAR(80)   NOT NULL,
    descripcion     VARCHAR(250)  NULL,
    fecha_creacion  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_categorias        PRIMARY KEY (id),
    CONSTRAINT uq_categorias_nombre UNIQUE (nombre)
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------
-- 2. PRODUCTOS
--    Guarda la jerarquía de herencia de la aplicación (tabla por
--    jerarquía): la columna "tipo" indica la clase derivada y cada
--    clase usa su propia columna específica.
--      ELECTRONICO -> garantia_meses
--      ACCESORIO   -> compatibilidad
--      COMPONENTE  -> especificacion_tecnica
-- ---------------------------------------------------------------------
CREATE TABLE productos (
    id                      INT            NOT NULL AUTO_INCREMENT,
    categoria_id            INT            NOT NULL,
    tipo                    VARCHAR(20)    NOT NULL,
    nombre                  VARCHAR(120)   NOT NULL,
    descripcion             VARCHAR(500)   NULL,
    precio                  DECIMAL(10,2)  NOT NULL,
    existencias             INT            NOT NULL DEFAULT 0,
    garantia_meses          INT            NULL,
    compatibilidad          VARCHAR(120)   NULL,
    especificacion_tecnica  VARCHAR(120)   NULL,
    fecha_creacion          DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_productos PRIMARY KEY (id),
    CONSTRAINT fk_productos_categorias
        FOREIGN KEY (categoria_id) REFERENCES categorias (id)
        ON DELETE RESTRICT          -- no se borra una categoría con productos
        ON UPDATE CASCADE,
    CONSTRAINT chk_productos_tipo
        CHECK (tipo IN ('ELECTRONICO', 'ACCESORIO', 'COMPONENTE')),
    CONSTRAINT chk_productos_precio      CHECK (precio > 0),
    CONSTRAINT chk_productos_existencias CHECK (existencias >= 0),
    CONSTRAINT chk_productos_garantia
        CHECK (garantia_meses IS NULL OR garantia_meses BETWEEN 0 AND 60),
    INDEX ix_productos_categoria (categoria_id),
    INDEX ix_productos_nombre (nombre)
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------
-- 3. MOVIMIENTOS DE INVENTARIO
--    Historial de entradas y salidas de cada producto.
-- ---------------------------------------------------------------------
CREATE TABLE movimientos_inventario (
    id           INT           NOT NULL AUTO_INCREMENT,
    producto_id  INT           NOT NULL,
    tipo         VARCHAR(10)   NOT NULL,
    cantidad     INT           NOT NULL,
    motivo       VARCHAR(150)  NULL,
    fecha        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_movimientos_inventario PRIMARY KEY (id),
    CONSTRAINT fk_movimientos_productos
        FOREIGN KEY (producto_id) REFERENCES productos (id)
        ON DELETE CASCADE           -- al borrar un producto se borra su historial
        ON UPDATE CASCADE,
    CONSTRAINT chk_movimientos_tipo     CHECK (tipo IN ('ENTRADA', 'SALIDA')),
    CONSTRAINT chk_movimientos_cantidad CHECK (cantidad > 0),
    INDEX ix_movimientos_producto (producto_id),
    INDEX ix_movimientos_fecha (fecha)
) ENGINE = InnoDB;

-- =====================================================================
--  DATOS INICIALES DE PRUEBA
-- =====================================================================

INSERT INTO categorias (id, nombre, descripcion) VALUES
    (1, 'Laptops',      'Computadoras portátiles para hogar, oficina y estudio'),
    (2, 'Periféricos',  'Teclados, mouse y otros dispositivos de entrada'),
    (3, 'Monitores',    'Pantallas y monitores para escritorio'),
    (4, 'Audio',        'Audífonos y dispositivos de audio'),
    (5, 'Componentes',  'Piezas internas para armar o actualizar equipos');

INSERT INTO productos
    (id, categoria_id, tipo, nombre, descripcion, precio, existencias,
     garantia_meses, compatibilidad, especificacion_tecnica)
VALUES
    -- Electrónicos
    ( 1, 1, 'ELECTRONICO', 'Laptop Lenovo IdeaPad 5',   'Ryzen 7, 16 GB RAM, SSD 512 GB, pantalla 15.6"', 15999.00,  8, 12, NULL, NULL),
    ( 2, 1, 'ELECTRONICO', 'Laptop HP Pavilion 15',     'Core i5, 8 GB RAM, SSD 512 GB',                  13499.00,  3, 12, NULL, NULL),
    ( 3, 1, 'ELECTRONICO', 'MacBook Air M3',            '13 pulgadas, 8 GB RAM, SSD 256 GB',              23999.00,  4, 12, NULL, NULL),
    ( 4, 3, 'ELECTRONICO', 'Monitor Samsung 24" FHD',   'Panel IPS, 75 Hz, HDMI',                          2799.00, 10, 24, NULL, NULL),
    ( 5, 3, 'ELECTRONICO', 'Monitor LG UltraWide 29"',  'Resolución 2560x1080, HDR10',                     4999.00,  2, 12, NULL, NULL),
    ( 6, 4, 'ELECTRONICO', 'Audífonos Sony WH-1000XM5', 'Inalámbricos con cancelación de ruido',           6999.00,  6, 12, NULL, NULL),
    -- Accesorios
    ( 7, 2, 'ACCESORIO',   'Teclado mecánico Redragon Kumara', 'Switches rojos, retroiluminado',             899.00, 25, NULL, 'Windows, macOS y Linux', NULL),
    ( 8, 2, 'ACCESORIO',   'Mouse inalámbrico Logitech M185',  'Receptor USB nano, 1000 DPI',                299.00, 40, NULL, 'USB-A',                  NULL),
    ( 9, 2, 'ACCESORIO',   'Mouse gamer Razer DeathAdder',     'Sensor óptico de 6400 DPI',                  799.00, 12, NULL, 'Windows y macOS',        NULL),
    (10, 4, 'ACCESORIO',   'Audífonos HyperX Cloud Stinger',   'Alámbricos con micrófono',                   899.00, 18, NULL, 'PC, PS5 y Xbox',         NULL),
    -- Componentes
    (11, 5, 'COMPONENTE',  'SSD Kingston NV2 1 TB',            'Unidad de estado sólido',                   1199.00, 20, NULL, NULL, 'PCIe 4.0 NVMe M.2'),
    (12, 5, 'COMPONENTE',  'Memoria RAM Corsair Vengeance 16 GB', 'Módulo de 16 GB',                         999.00,  6, NULL, NULL, 'DDR4 3200 MHz'),
    (13, 5, 'COMPONENTE',  'Tarjeta gráfica RTX 4060',         'Tarjeta de video para juegos y diseño',     6499.00,  5, NULL, NULL, 'GDDR6 de 8 GB'),
    (14, 5, 'COMPONENTE',  'Fuente de poder EVGA 600 W',       'Fuente ATX',                                1099.00,  9, NULL, NULL, '80 Plus Bronze');

-- Historial coherente con las existencias actuales (entradas - salidas)
INSERT INTO movimientos_inventario (producto_id, tipo, cantidad, motivo, fecha) VALUES
    ( 1, 'ENTRADA',  8, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 2, 'ENTRADA',  5, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 2, 'SALIDA',   2, 'Venta en mostrador', '2026-11-10 13:20:00'),
    ( 3, 'ENTRADA',  4, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 4, 'ENTRADA', 10, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 5, 'ENTRADA',  4, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 5, 'SALIDA',   2, 'Venta en línea',     '2026-11-15 17:45:00'),
    ( 6, 'ENTRADA',  6, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 7, 'ENTRADA', 25, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 8, 'ENTRADA', 40, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 9, 'ENTRADA', 15, 'Inventario inicial', '2026-11-03 09:00:00'),
    ( 9, 'SALIDA',   3, 'Venta en mostrador', '2026-11-12 11:05:00'),
    (10, 'ENTRADA', 18, 'Inventario inicial', '2026-11-03 09:00:00'),
    (11, 'ENTRADA', 20, 'Inventario inicial', '2026-11-03 09:00:00'),
    (12, 'ENTRADA', 10, 'Inventario inicial', '2026-11-03 09:00:00'),
    (12, 'SALIDA',   4, 'Armado de equipo',   '2026-11-20 16:30:00'),
    (13, 'ENTRADA',  5, 'Inventario inicial', '2026-11-03 09:00:00'),
    (14, 'ENTRADA',  9, 'Inventario inicial', '2026-11-03 09:00:00');
