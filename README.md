# 1. Creación del Proyecto Web

1.	En Visual Studio, selecciona Crear un nuevo proyecto.
2.	Elige Aplicación Blazor WebAssembly (o Blazor Web App).
3.	Nombre del proyecto: BancoWebUI.
4.	Asegúrate de que esté marcada la opción "Configurar para HTTPS".


# 2. Definición del Modelo (DTO)
Para recibir los datos del microservicio, necesitamos una clase que coincida con la estructura JSON. Crea una carpeta llamada Models y dentro el archivo Cuenta.cs:


# 3. Registro del Cliente HTTP (Program.cs)
Debemos configurar la URL base donde está corriendo tu microservicio (por ejemplo, https://localhost:7001).


# 4. Creación de la Interfaz Gráfica (Cuentas.razor)
En la carpeta Pages, crea un archivo llamado Cuentas.razor. Este archivo contendrá el HTML y la lógica para consumir el microservicio.


# 5. Configuración de CORS (Paso Crítico)
Por seguridad, los navegadores bloquean peticiones entre diferentes dominios (el microservicio está en un puerto y la web en otro). Debes volver al proyecto BancoService y en su Program.cs añadir:
C#
// En el Microservicio (BancoService)
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors(); // Debe ir antes de MapControllers

# Referencias

https://learn.microsoft.com/en-us/dotnet/architecture/microservices/secure-net-microservices-web-applications/

https://learn.microsoft.com/es-es/aspnet/core/tutorials/razor-pages/razor-pages-start?view=aspnetcore-10.0&tabs=visual-studio



