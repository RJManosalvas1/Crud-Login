#  CRUD + Login 
##  Tecnologías utilizadas

* ASP.NET MVC (.NET 8)
* Entity Framework Core
* Base de datos en memoria (InMemory)
* C#
* HTML / CSS

---

##  Funcionalidades

### Autenticación

* Inicio de sesión con usuario y contraseña
* Manejo de sesión con `HttpContext.Session`
* Redirección automática al login si no está autenticado
* Cierre de sesión (Logout)

### Seguridad

* Protección de rutas mediante filtro personalizado (`AuthFilter`)
* Las URLs del CRUD no son accesibles sin autenticación

### CRUD de Productos

* Crear productos
* Listar productos
* Editar productos
* Eliminar productos

---

##  Usuario de prueba

Para acceder al sistema:

* **Usuario:** admin
* **Contraseña:** 1234

---

##  Cómo ejecutar el proyecto

1. Clonar el repositorio:

```bash
git clone https://github.com/tu-usuario/tu-repo.git
```

2. Abrir el proyecto en Visual Studio 2022

3. Ejecutar el proyecto:

```bash
dotnet run
```

4. Abrir en el navegador:

```bash
https://localhost:xxxx/Auth/Login
```

---

##  Flujo de uso

1. El usuario accede a la pantalla de login
2. Ingresa credenciales válidas
3. Accede a la sección protegida (CRUD)
4. Puede crear, editar y eliminar productos
5. Si intenta acceder sin login, es redirigido automáticamente

---

##  Video demostrativo

https://youtu.be/Hn8Ty5Cgfzw

---

##  Estructura del proyecto

```
/Controllers
    AuthController.cs
    ProductController.cs

/Models
    User.cs
    Product.cs

/Data
    AppDbContext.cs

/Filters
    AuthFilter.cs

/Views
    /Auth
        Login.cshtml
    /Product
        Index.cshtml
        Create.cshtml
        Edit.cshtml
```

---

##  Consideraciones

* Se utilizó una base de datos en memoria para simplificar la ejecución
* Las contraseñas están en texto plano únicamente con fines académicos
* El sistema es escalable para usar SQL Server en producción

---

##  Autor

Roberto Manosalvas
