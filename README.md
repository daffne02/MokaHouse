# ☕ MokaHouse – Coffee & More

> **Tu café, tu momento ♡**

MokaHouse es un sistema web de pedidos para una cafetería. El cliente crea su cuenta, elige productos, personaliza su bebida, confirma el pedido, sigue su estado y revisa estadísticas de sus compras.

---

## 👩‍💻 Datos del proyecto

| | |
|---|---|
| **Estudiante** | [Tu nombre completo] |
| **Carrera** | Ingeniería de Sistemas |
| **Universidad** | [Nombre de la universidad] |
| **Docente** | [Nombre del docente] |
| **Materias** | Base de Datos, Programación II y Estadística |
| **Video demostrativo** | [Pega aquí el enlace] |

---

## 🎯 Objetivo

Desarrollar un sistema de pedidos aplicando el patrón MVC, una base de datos relacional y estadística descriptiva.

---

## ✨ Funciones

| Pantalla | Qué permite |
|---|---|
| **Acceso** | Crear cuenta e iniciar sesión con correo o celular |
| **Inicio** | Bienvenida, categorías y productos destacados |
| **Menú** | Buscar y filtrar productos, ver descripciones y precios |
| **Personalizar** | Elegir cantidad, tamaño, endulzante, leche, extras y notas |
| **Tu pedido** | Cambiar cantidades, quitar productos, elegir pago y entrega |
| **Seguimiento** | Ver número, productos, total, método de pago y estado |
| **Mis pedidos** | Revisar el historial y repetir un pedido |
| **Estadísticas** | Ver gasto total, favorito, gráfico y medidas estadísticas |
| **Configuración** | Editar perfil, contraseña, notificaciones, pago, direcciones y preferencias |
| **Cocina** | El administrador cambia el estado de los pedidos |

Estados del pedido: `Pendiente → Preparando → Listo → Entregado`

---

## 🛠️ Tecnologías

- **Lenguaje:** C#
- **Framework:** ASP.NET Core MVC (.NET 10)
- **Base de datos:** MariaDB / MySQL (XAMPP)
- **Conector:** MySqlConnector
- **Interfaz:** HTML, CSS y JavaScript
- **Editor:** Visual Studio Code
- **Control de versiones:** Git y GitHub

---

## 🚀 Instalación y ejecución

### Requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/es-es/download/dotnet/10.0)
- [XAMPP](https://www.apachefriends.org/es/download.html)
- [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/downloads)
- Conexión a internet la primera vez, para descargar el conector

### Pasos

**1. Clonar el repositorio**
```bash
git clone [URL de tu repositorio]
```

**2. Encender la base de datos**  
Abrir XAMPP y pulsar **Start** en **Apache** y **MySQL**.

**3. Crear la base de datos**  
Entrar a http://localhost/phpmyadmin, abrir **Importar** y seleccionar `BaseDeDatos/01_mokahouse.sql`.

> ⚠️ Este archivo borra y vuelve a crear la base `mokahouse`.

**4. Revisar la conexión**  
En `MokaHouse/appsettings.json` se usa el usuario `root` sin contraseña, como viene XAMPP.

**5. Ejecutar**  
Abrir la carpeta del proyecto en VS Code y escribir en la terminal:
```bash
dotnet run --project MokaHouse
```

**6. Abrir en el navegador**  
http://localhost:5080

---

## 📖 Cómo usar el sistema

1. Crear una cuenta e iniciar sesión.
2. Entrar al **Menú** y elegir un producto.
3. Personalizarlo e indicar la cantidad.
4. Revisar **Tu pedido** y confirmarlo.
5. Ver el seguimiento.
6. Revisar **Estadísticas**.

### Cuenta de administrador (solo para pruebas locales)
- **Correo:** `admin@mokahouse.com`
- **Contraseña:** `Admin123*`

---

## 🗄️ Base de datos

### Tablas

| Tabla | Guarda |
|---|---|
| `usuarios` | Cuentas y preferencias |
| `direcciones` | Direcciones de cada usuario |
|
