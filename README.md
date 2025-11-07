# Ejercicio 2 - Análisis de Requerimientos con IA

Aplicación web que utiliza **Inteligencia Artificial (OpenRouter API)** para analizar requerimientos de software y generar automáticamente procesos, subprocesos y casos de uso, almacenándolos en una base de datos SQL Server.

## 📋 Descripción

Sistema full stack que permite:
1. Ingresar descripción de requerimientos en lenguaje natural
2. Analizar automáticamente con IA (DeepSeek via OpenRouter)
3. Generar estructura jerárquica: Procesos → Subprocesos → Casos de Uso
4. Almacenar resultados en SQL Server LocalDB
5. Visualizar y gestionar los resultados generados

## 🚀 Tecnologías Utilizadas

### Backend
- **.NET 8 Web API** - Framework backend
- **Entity Framework Core 9** - ORM para acceso a datos
- **SQL Server LocalDB** - Base de datos local
- **OpenRouter API** - Servicio de IA (modelo DeepSeek)

### Frontend
- **Vue.js 3** - Framework JavaScript (via CDN)
- **Bootstrap 5** - Framework CSS
- **Font Awesome** - Iconos

## ✨ Funcionalidades

- ✅ Análisis de requerimientos con IA
- ✅ Generación automática de procesos
- ✅ Generación de subprocesos y casos de uso
- ✅ Clasificación de casos de uso (CRUD, Consulta, Proceso)
- ✅ Almacenamiento en base de datos SQL Server
- ✅ Visualización jerárquica de resultados
- ✅ Eliminación de procesos
- ✅ Interfaz responsive y moderna
- ✅ API REST documentada con Swagger

## 🛠️ Instalación y Configuración

### Prerrequisitos
- .NET 8 SDK
- SQL Server LocalDB
- Cuenta en OpenRouter (https://openrouter.ai)

### Paso 1: Configurar API Key de OpenRouter

1. Crea una cuenta en https://openrouter.ai
2. Obtén tu API Key gratuita
3. Copia el archivo de ejemplo:
   ```bash
   cp appsettings.Example.json appsettings.json
   ```
4. Edita el archivo `appsettings.json` y reemplaza `TU_API_KEY_DE_OPENROUTER_AQUI` con tu API Key real:

```json
{
  "OpenRouter": {
    "ApiKey": "sk-or-v1-tu-api-key-real-aqui",
    "BaseUrl": "https://openrouter.ai/api/v1"
  }
}
```

**IMPORTANTE:** El archivo `appsettings.json` está en `.gitignore` para proteger tu API Key.

### Paso 2: Crear la Base de Datos

Desde PowerShell en el directorio del proyecto:

```powershell
# Instalar herramienta dotnet-ef (si no está instalada)
dotnet tool install --global dotnet-ef

# Crear migración inicial
dotnet ef migrations add InitialCreate

# Aplicar migración a la base de datos
dotnet ef database update
```

### Paso 3: Ejecutar la Aplicación

```powershell
dotnet run
```

La aplicación estará disponible en:
- **Frontend:** https://localhost:7190
- **API:** https://localhost:7190/api
- **Swagger:** https://localhost:7190/swagger

## 📁 Estructura del Proyecto

```
ejercicio2-ia/
├── Controllers/
│   └── AnalisisController.cs    # Endpoints de la API
├── Data/
│   └── ApplicationDbContext.cs  # Contexto de EF Core
├── Models/
│   ├── Proceso.cs               # Entidad Proceso
│   ├── Subproceso.cs            # Entidad Subproceso
│   └── CasoUso.cs               # Entidad Caso de Uso
├── Services/
│   ├── IOpenRouterService.cs    # Interface del servicio IA
│   └── OpenRouterService.cs     # Implementación OpenRouter
├── wwwroot/
│   └── index.html               # Aplicación Vue.js
├── Migrations/                  # Migraciones de EF Core
├── Program.cs                   # Configuración de la app
└── appsettings.json             # Configuración
```

## 🗄️ Esquema de Base de Datos

### Tabla: proceso
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id_proceso | INT (PK) | ID autoincremental |
| nombre | NVARCHAR(150) | Nombre del proceso |
| descripcion | NVARCHAR(MAX) | Descripción detallada |

### Tabla: subproceso
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id_subproceso | INT (PK) | ID autoincremental |
| id_proceso | INT (FK) | Referencia al proceso |
| nombre | NVARCHAR(150) | Nombre del subproceso |
| descripcion | NVARCHAR(MAX) | Descripción detallada |

### Tabla: caso_uso
| Campo | Tipo | Descripción |
|-------|------|-------------|
| id_caso_uso | INT (PK) | ID autoincremental |
| id_subproceso | INT (FK) | Referencia al subproceso |
| nombre | NVARCHAR(150) | Nombre del caso de uso |
| descripcion | NVARCHAR(MAX) | Descripción detallada |
| actor_principal | NVARCHAR(150) | Actor principal |
| tipo_caso_uso | SMALLINT | 1=CRUD, 2=Consulta, 3=Proceso |
| precondiciones | NVARCHAR(MAX) | Precondiciones |
| postcondiciones | NVARCHAR(MAX) | Postcondiciones |
| criterios_de_aceptacion | NVARCHAR(MAX) | Criterios de aceptación |

## 🌐 API Endpoints

### POST /api/analisis/analizar
Analiza requerimientos con IA y genera procesos

**Request:**
```json
{
  "texto": "Sistema de gestión de biblioteca..."
}
```

**Response:**
```json
{
  "mensaje": "Análisis completado exitosamente",
  "procesos": 2
}
```

### GET /api/analisis/procesos
Obtiene todos los procesos con sus subprocesos y casos de uso

**Response:**
```json
[
  {
    "idProceso": 1,
    "nombre": "Gestión de Préstamos",
    "descripcion": "...",
    "subprocesos": [...]
  }
]
```

### DELETE /api/analisis/procesos/{id}
Elimina un proceso y sus dependencias

## 🎯 Desarrollo con Vibe Coding

Este proyecto fue desarrollado utilizando **Claude Code** como herramienta de Vibe Coding.

### Tiempo de Desarrollo
Aproximadamente 45 minutos

### Prompts Principales Utilizados
1. "arranquemos con el ejercicio 2 - opcion A"
2. "Crear proyecto .NET 8 Web API con Entity Framework Core"
3. "Crear modelos según el esquema SQL proporcionado"
4. "Implementar servicio de OpenRouter API"
5. "Crear controlador para análisis de requerimientos"
6. "Crear frontend con Vue.js"

## 👨‍💻 Ejemplo de Uso

1. Abre la aplicación en https://localhost:7190
2. Ingresa requerimientos en lenguaje natural:
   ```
   Sistema de gestión de biblioteca que permita:
   - Registrar libros con ISBN, título, autor y editorial
   - Gestionar usuarios (estudiantes y profesores)
   - Realizar préstamos con fecha de préstamo y devolución
   - Generar multas por retraso en devolución
   - Consultar disponibilidad de libros
   ```
3. Haz clic en "Analizar con IA"
4. La IA generará automáticamente los procesos, subprocesos y casos de uso
5. Visualiza los resultados en el panel derecho

## 📝 Notas Importantes

- La aplicación requiere conexión a internet para acceder a OpenRouter API
- El modelo utilizado es **DeepSeek** (gratuito en OpenRouter)
- Los resultados pueden variar según la calidad de los requerimientos ingresados
- Se recomienda ingresar requerimientos claros y estructurados
- La base de datos se crea automáticamente al ejecutar las migraciones

## 🔧 Troubleshooting

### Error: "No se encontró dotnet-ef"
```powershell
dotnet tool install --global dotnet-ef
```

### Error: "Cannot connect to SQL Server LocalDB"
Verifica que SQL Server LocalDB esté instalado:
```powershell
sqllocaldb info
```

### Error: "OpenRouter API Key no configurada"
Asegúrate de haber configurado tu API Key en `appsettings.json`

## 👨‍💻 Autor

Desarrollado como parte del examen técnico - Enero 2025

## 📄 Licencia

Este proyecto fue creado con fines educativos y de evaluación técnica.
