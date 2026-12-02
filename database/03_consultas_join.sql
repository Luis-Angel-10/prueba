-- =====================================================================
--  TechStock - Consultas JOIN utilizadas en la página "Reportes"
--  (son las mismas que ejecuta Data/ReporteRepositorio.cs)
-- =====================================================================
USE techstock;

-- ---------------------------------------------------------------------
-- Reporte 1: Productos con su categoría (INNER JOIN)
-- ---------------------------------------------------------------------
SELECT p.id,
       p.nombre                    AS producto,
       p.tipo,
       c.nombre                    AS categoria,
       p.precio,
       p.existencias,
       p.precio * p.existencias    AS valor_inventario
FROM productos p
INNER JOIN categorias c ON c.id = p.categoria_id
ORDER BY c.nombre, p.nombre;

-- ---------------------------------------------------------------------
-- Reporte 2: Resumen de inventario agrupado por categoría
--            (LEFT JOIN + GROUP BY; incluye categorías sin productos)
-- ---------------------------------------------------------------------
SELECT c.id,
       c.nombre                                       AS categoria,
       COUNT(p.id)                                    AS total_productos,
       COALESCE(SUM(p.existencias), 0)                AS total_existencias,
       COALESCE(SUM(p.precio * p.existencias), 0)     AS valor_inventario,
       COALESCE(AVG(p.precio), 0)                     AS precio_promedio
FROM categorias c
LEFT JOIN productos p ON p.categoria_id = c.id
GROUP BY c.id, c.nombre
ORDER BY valor_inventario DESC;

-- ---------------------------------------------------------------------
-- Reporte 3: Movimientos de inventario con producto y categoría
--            (JOIN de tres tablas)
-- ---------------------------------------------------------------------
SELECT m.id,
       m.fecha,
       m.tipo,
       m.cantidad,
       m.motivo,
       p.id      AS producto_id,
       p.nombre  AS producto,
       c.nombre  AS categoria
FROM movimientos_inventario m
INNER JOIN productos  p ON p.id = m.producto_id
INNER JOIN categorias c ON c.id = p.categoria_id
ORDER BY m.fecha DESC, m.id DESC;
