# GestionPesajeQ 🚚⚖️

**GestionPesajeQ** es una solución integral para la gestión, pesaje y despacho de mercaderías, diseñada para entornos industriales que requieren precisión y trazabilidad.

## 🚀 Características Principales

### 🔐 Seguridad de Vanguardia
*   **Login Seguro**: Autenticación de usuarios con hashing de contraseñas.
*   **Visibilidad de Contraseña**: Toggle de seguridad en el inicio de sesión con enmascaramiento dinámico.
*   **Control de Accesos**: Sistema de roles (Administrador, Gerente, Operador) para restringir funciones críticas.

### 📋 Gestión de Remitos
*   **Armado Inteligente**: Integración con balanzas (simulación disponible) para pesaje directo.
*   **Control de Remitos**: Pantalla de control para supervisar los últimos 50 despachos generados.
*   **Trazabilidad**: Registro detallado de productos, lotes, vencimientos, choferes y unidades de transporte.

### 🏢 Estructura Organizativa
*   **Sucursales y Puntos de Emisión**: Configuración flexible de múltiples centros de despacho.
*   **Gestión de Logística**: Catálogo de camiones y conductores.

### 📊 Reportes y Auditoría
*   **Logs de Auditoría**: Registro automático de cada acción importante en el sistema.
*   **Mantenimiento**: Herramientas integradas para copias de seguridad de la base de datos.

## 🛠️ Stack Tecnológico
*   **Lenguaje**: C# / .NET 8
*   **Interfaz**: WPF (Windows Presentation Foundation) con patrón MVVM.
*   **Base de Datos**: Microsoft SQL Server Express.
*   **Toolkit**: CommunityToolkit.Mvvm para una arquitectura reactiva y limpia.

## ⚙️ Configuración del Entorno
1.  Asegúrese de tener una instancia de **SQL Server Express** llamada `Casa\SQLEXPRESS`.
2.  La base de datos se llamará `PesajeQ`.
3.  Utilice las credenciales configuradas en `App.xaml.cs` o actualice la cadena de conexión.

## 👨‍💻 Desarrollo
Desarrollado con ❤️ para optimizar la logística industrial.
