-- =====================================================================
--  TechStock - Usuario de la aplicación (ejecutar como root)
--
--  Crea un usuario con permisos SOLO sobre la base "techstock" para no
--  usar la cuenta root desde la aplicación.
--  Cambia la contraseña y escribe la misma en
--  TechStock/Resources/Raw/dbconfig.json
--
--  'localhost' y '127.0.0.1' cubren Windows y el emulador de Android
--  (el emulador llega a MySQL a través de 10.0.2.2 = 127.0.0.1 del equipo).
-- =====================================================================

CREATE USER IF NOT EXISTS 'techstock_app'@'localhost' IDENTIFIED BY 'TechStock_2026';
CREATE USER IF NOT EXISTS 'techstock_app'@'127.0.0.1' IDENTIFIED BY 'TechStock_2026';

GRANT SELECT, INSERT, UPDATE, DELETE ON techstock.* TO 'techstock_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON techstock.* TO 'techstock_app'@'127.0.0.1';

FLUSH PRIVILEGES;
