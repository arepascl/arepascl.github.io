namespace Portfolio.Datos;

// Todo el contenido del portfolio está aquí: para actualizarlo solo hay que tocar este archivo.

public record Tecnologia(string Nombre, string Icono);
public record GrupoHabilidades(string Titulo, string Emoji, Tecnologia[] Tecnologias);
public record Experiencia(string Empresa, string Puesto, string Fechas, string Descripcion, string[] Etiquetas);
public record Proyecto(string Nombre, string Descripcion, string Imagen, string[] Etiquetas, string? Demo, string? Codigo, string Estado);
public record Estudio(string Titulo, string Centro, string Fechas);
public record Idioma(string Nombre, string Nivel);

public static class MisDatos
{
    public const string Nombre = "Frank Clemente";
    public const string NombreCompleto = "Frank Clemente Perret-Gentil";
    public const string Puesto = "Estudiante de DAM · Desarrollo full stack: backend y frontend";
    public const string Ubicacion = "Córdoba, España";
    public const string Email = "clemengb181@gmail.com";
    public const string LinkedIn = "https://www.linkedin.com/in/frank-clemente-perret-gentil-163a05228/";
    public const string GitHub = "https://github.com/arepascl";
    public const string Cv = "cv/CV-Frank-Clemente.pdf";

    public const string Intro =
        "Desarrollo full stack, backend y frontend: aplicaciones completas, de la base de datos a la interfaz, sobre todo con C# y .NET.";

    public static readonly string[] SobreMi =
    [
        "Soy estudiante de Desarrollo de Aplicaciones Multiplataforma (DAM) con prácticas en desarrollo de software. Trabajo sobre todo con C# y el ecosistema .NET, " +
        "aunque también he desarrollado con Java, Spring Boot y PHP.",
        "Me gusta construir aplicaciones de principio a fin: base de datos, API, seguridad, interfaz y pruebas. " +
        "He hecho mis prácticas de desarrollo backend con C# y .NET, creando APIs, en Tandem Software Management.",
        "Además he trabajado varios años en recepción de hotel, lo que me ha dado trato con clientes, " +
        "trabajo en equipo y saber cómo se usa el software en el día a día."
    ];

    private const string Devicon = "https://cdn.jsdelivr.net/gh/devicons/devicon/icons";

    public static readonly GrupoHabilidades[] Habilidades =
    [
        new("Lenguajes", "💬",
        [
            new("C#", $"{Devicon}/csharp/csharp-original.svg"),
            new("Java", $"{Devicon}/java/java-original.svg"),
            new("PHP", $"{Devicon}/php/php-original.svg"),
            new("HTML", $"{Devicon}/html5/html5-original.svg"),
            new("CSS", $"{Devicon}/css3/css3-original.svg"),
        ]),
        new("Backend", "⚙️",
        [
            new(".NET / ASP.NET Core", $"{Devicon}/dotnetcore/dotnetcore-original.svg"),
            new("Spring Boot", $"{Devicon}/spring/spring-original.svg"),
            new("EF Core", $"{Devicon}/entityframeworkcore/entityframeworkcore-original.svg"),
            new("Hibernate", $"{Devicon}/hibernate/hibernate-original.svg"),
            new("API REST", $"{Devicon}/swagger/swagger-original.svg"),
        ]),
        new("Frontend", "🎨",
        [
            new("Blazor", $"{Devicon}/blazor/blazor-original.svg"),
            new("React", $"{Devicon}/react/react-original.svg"),
            new("Vue", $"{Devicon}/vuejs/vuejs-original.svg"),
            new("Bootstrap", $"{Devicon}/bootstrap/bootstrap-original.svg"),
        ]),
        new("Bases de datos", "🗄️",
        [
            new("SQL Server", $"{Devicon}/microsoftsqlserver/microsoftsqlserver-original.svg"),
            new("MySQL", $"{Devicon}/mysql/mysql-original.svg"),
            new("MongoDB", $"{Devicon}/mongodb/mongodb-original.svg"),
        ]),
        new("Herramientas", "🧰",
        [
            new("Git", $"{Devicon}/git/git-original.svg"),
            new("Visual Studio", $"{Devicon}/visualstudio/visualstudio-original.svg"),
            new("Odoo", "https://cdn.simpleicons.org/odoo/714B67"),
        ]),
    ];

    public static readonly Experiencia[] Desarrollo =
    [
        new("Tandem Software Management", "Estudiante de prácticas · Desarrollo", "Oct. 2026 – Dic. 2026",
            "Desarrollo backend con C# y .NET y desarrollo de APIs.",
            ["C#", ".NET", "API REST"]),
    ];

    public static readonly Experiencia[] Hosteleria =
    [
        new("Hotel Mezquita", "Recepcionista", "Abr. 2025 – Actualidad",
            "Gestión administrativa, control de reservas y atención a los huéspedes con distintas aplicaciones turísticas.",
            []),
        new("Atmosfera Gastrobar", "Camarero", "Ene. 2024 – Mar. 2025",
            "Servicio en barra y sala, uso de PDA, montaje de mesas y cierre de caja.",
            []),
        new("AC Hotel Córdoba", "Recepcionista", "Jun. 2023 – Ago. 2023",
            "Check-in y check-out, atención en recepción y teléfono, arqueo de caja y turnos rotativos.",
            ["Opera"]),
        new("Hostal La Fuente", "Recepcionista", "Oct. 2022 – May. 2023",
            "Check-in y check-out, arqueo de caja y gestión de emails y reservas de Booking.com.",
            ["Hotel AM", "Booking.com"]),
    ];

    public static readonly Experiencia[] OtrosSectores =
    [
        new("ANTICIMEX Córdoba", "Técnico en Control de Plagas (prácticas)", "Mar. 2023 – Jun. 2023",
            "Desratización, desinsectación y desinfección, trampas de monitoreo y captura, y uso de herramientas informáticas en la nube.",
            []),
    ];

    public static readonly Proyecto[] Proyectos =
    [
        new("Recepción 360",
            "Aplicación web para la recepción de hoteles pequeños. El huésped hace el pre-check-in desde el móvil " +
            "y el personal trabaja con roles (administración, recepción y limpieza). Objetivo: que el check-in " +
            "pase de 5–8 minutos a unos 2. Incluye login con JWT, gestión de usuarios, pruebas automáticas y versión instalable en el móvil (PWA).",
            "img/recepcion360.png",
            ["Blazor", "ASP.NET Core", "Identity + JWT", "EF Core", "SQL Server", "xUnit"],
            "https://recepcion360.runasp.net",
            null,
            "En desarrollo · Proyecto final de DAM"),
    ];

    public static readonly Estudio[] Formacion =
    [
        new("Técnico Superior en Desarrollo de Aplicaciones Multiplataforma", "IES Trassierra · Córdoba", "2023 – en curso"),
        new("Técnico Superior en Química y Salud Ambiental", "Colegio Diocesano Sansueña · Córdoba", "2021 – 2023"),
        new("Técnico Superior en Empresas Turísticas", "Instituto Universitario de Nuevas Profesiones (IUNP)", "2018 – 2020"),
    ];

    public static readonly Idioma[] Idiomas =
    [
        new("Español", "Nativo"),
        new("Inglés", "B2"),
    ];
}
