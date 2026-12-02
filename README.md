# TechStock

Aplicación **.NET MAUI** (Windows y Android) para administrar el inventario de una tienda de tecnología: productos, categorías, movimientos de inventario y reportes con consultas JOIN sobre **MySQL**.

Proyecto final de *Tecnologías de Programación*, Maestría en Sistemas Computacionales, Instituto Tecnológico Superior de Teziutlán.

## Tecnologías

| Componente | Versión |
|---|---|
| .NET / .NET MAUI | 10 (LTS) |
| Lenguaje e interfaz | C# 14, XAML |
| Patrón | MVVM (sin librerías externas) |
| Base de datos | MySQL 8.0.16 o superior |
| Acceso a datos | [MySqlConnector](https://mysqlconnector.net/) 2.6.2 (ADO.NET, consultas SQL con parámetros) |

La app se conecta **directamente** a MySQL con MySqlConnector. Se eligió este conector en lugar de EF Core porque es más sencillo, funciona igual en Windows y Android, y deja visibles las consultas SQL con JOIN.

## Estructura

```
TechStock/
├── TechStock.sln
├── README.md
├── database/
│   ├── 01_techstock.sql        Base de datos, tablas, relaciones y datos de prueba
│   ├── 02_usuario_app.sql      Usuario de MySQL con permisos solo sobre techstock
│   └── 03_consultas_join.sql   Consultas JOIN de los reportes
├── docs/
│   └── MatrizTrazabilidad.md   Los 12 criterios: implementación, archivos y demostración
└── TechStock/                  Proyecto .NET MAUI
    ├── Models/        EntidadBase y ElementoInventario (abstractas), ProductoElectronico,
    │                  Accesorio, Componente, Categoria, MovimientoInventario, reportes
    ├── Interfaces/    IValidable, IInventariable, IRepositorio<T>
    ├── Data/          BaseDatos, RepositorioBase<T>, repositorios y consultas JOIN
    ├── Services/      Diálogos, navegación y procesamiento concurrente
    ├── ViewModels/    Un ViewModel por página + BaseViewModel
    ├── Views/         7 páginas XAML
    ├── Helpers/       Configuración de BD, validación genérica, rutas, conversores
    └── Resources/     Estilos, colores y Raw/dbconfig.json
```

### Modelo de datos

```
categorias (id PK, nombre UNIQUE, descripcion, fecha_creacion)
    │ 1
    │ N  FK categoria_id  ON DELETE RESTRICT
productos (id PK, categoria_id FK, tipo, nombre, descripcion, precio, existencias,
           garantia_meses, compatibilidad, especificacion_tecnica, fecha_creacion)
    │ 1
    │ N  FK producto_id   ON DELETE CASCADE
movimientos_inventario (id PK, producto_id FK, tipo ENTRADA/SALIDA, cantidad, motivo, fecha)
```

La columna `productos.tipo` guarda la clase derivada (herencia *tabla por jerarquía*).

## 1. Requisitos previos

1. **Visual Studio 2026** (o 2022 17.14+) con la carga de trabajo *Desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET*. También sirve el SDK de **.NET 10** con `dotnet workload install maui`.
2. **MySQL Server 8.0** y **MySQL Workbench** (o el cliente `mysql`).
3. Para Android: un emulador creado en *Android Device Manager*.

> ⚠️ **Ruta sin acentos.** Las herramientas de Android no compilan si la ruta del proyecto tiene caracteres como `ó` o `ñ` (error `APT2265`). Coloque el proyecto, por ejemplo, en `C:\Proyectos\TechStock`. Windows sí compila en cualquier ruta.

## 2. Crear la base de datos

En MySQL Workbench, conectado como `root`, abra y ejecute **en orden** (botón del rayo):

1. `database/01_techstock.sql`: crea `techstock`, las 3 tablas y los datos de prueba.
2. `database/02_usuario_app.sql`: crea el usuario `techstock_app`. **Cambie la contraseña** antes de ejecutarlo si lo desea.

Con la consola:

```bash
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p < database/01_techstock.sql
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p < database/02_usuario_app.sql
```

## 3. Configurar la conexión

La conexión se lee del archivo externo `TechStock/Resources/Raw/dbconfig.json`, que **no se sube a GitHub** porque está en `.gitignore`. Para crearlo:

```bash
copy TechStock\Resources\Raw\dbconfig.example.json TechStock\Resources\Raw\dbconfig.json
```

```json
{
  "Servidor": "localhost",
  "ServidorAndroid": "10.0.2.2",
  "Puerto": 3306,
  "BaseDatos": "techstock",
  "Usuario": "techstock_app",
  "Contrasena": "TechStock_2026"
}
```

- `Servidor`: se usa en Windows.
- `ServidorAndroid`: `10.0.2.2` es el equipo anfitrión visto desde el emulador. En un teléfono físico, escriba la IP de la PC en la red local (por ejemplo `192.168.1.50`), cree el usuario para ese host y permita el puerto 3306 en el firewall.

## 4. Ejecutar

**Visual Studio:** abra `TechStock.sln`, elija *Windows Machine* (o un emulador Android) y pulse ▶.

**Consola:**

```bash
# Restaurar paquetes NuGet
dotnet restore

# Windows
dotnet build TechStock/TechStock.csproj -f net10.0-windows10.0.19041.0 -t:Run

# Android (con el emulador abierto)
dotnet build TechStock/TechStock.csproj -f net10.0-android -t:Run
```

Si todo está bien, la página **Inicio** muestra «Conectado a MySQL 8.0.x · base de datos techstock».

## 5. Páginas

| Página | Función |
|---|---|
| Inicio | Indicadores del inventario, estado de la conexión, accesos rápidos y productos con stock bajo |
| Productos | Listado en tarjetas, búsqueda y acceso a ver, editar y eliminar |
| Detalle del producto | Información completa, entradas/salidas de inventario e historial |
| Formulario de producto | Alta y edición con validación; los campos cambian según el tipo |
| Categorías | CRUD completo; no permite borrar categorías con productos |
| Reportes | 3 consultas JOIN con el SQL ejecutado visible |
| Procesamiento | Revisión concurrente con barra de progreso, cancelación e indicadores de sincronización |

## 6. Evidencias de la rúbrica

La matriz completa, con implementación, archivos y pasos de demostración por criterio, está en [`docs/MatrizTrazabilidad.md`](docs/MatrizTrazabilidad.md).

## 7. Publicar en GitHub

```bash
git init
git add .
git commit -m "TechStock: proyecto final"
git branch -M main
git remote add origin https://github.com/<usuario>/TechStock.git
git push -u origin main
```

Quien clone el repositorio debe ejecutar los scripts de `database/` y crear su propio `dbconfig.json` a partir de `dbconfig.example.json` (pasos 2 y 3).

## Solución de problemas

| Mensaje | Causa / solución |
|---|---|
| «No se pudo conectar con el servidor MySQL» | El servicio `MySQL80` está detenido, o el servidor o puerto de `dbconfig.json` es incorrecto. |
| «MySQL rechazó el usuario o la contraseña» | No se ejecutó `02_usuario_app.sql`, o la contraseña no coincide con `dbconfig.json`. |
| «No existe la base de datos 'techstock'» | Ejecute `01_techstock.sql`. |
| «No se encontró dbconfig.json» | Copie `dbconfig.example.json` como `dbconfig.json` y vuelva a compilar. |
| Error `APT2265` al compilar Android | La ruta del proyecto tiene acentos. Muévalo a una ruta sin acentos. |
