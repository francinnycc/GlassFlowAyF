ALTER DATABASE CHARACTER SET utf8mb4;


CREATE TABLE `AspNetRoles` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `AspNetUsers` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `NombreCompleto` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Direccion` varchar(300) CHARACTER SET utf8mb4 NULL,
    `FechaRegistro` datetime(6) NOT NULL,
    `Activo` tinyint(1) NOT NULL,
    `Cedula` varchar(15) CHARACTER SET utf8mb4 NOT NULL,
    `NumeroContactoEmergencia` varchar(30) CHARACTER SET utf8mb4 NULL,
    `AlergiasMedicamentos` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `PadecimientosEnfermedades` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `Medicamentos` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `UserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
    `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumber` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_AspNetUsers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `Materiales` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nombre` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Tipo` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
    `Color` varchar(80) CHARACTER SET utf8mb4 NULL,
    `Perfil` varchar(100) CHARACTER SET utf8mb4 NULL,
    `Acabado` varchar(100) CHARACTER SET utf8mb4 NULL,
    `Grosor` decimal(8,2) NULL,
    `PrecioAdicional` decimal(12,2) NOT NULL,
    `Descripcion` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Activo` tinyint(1) NOT NULL,
    CONSTRAINT `PK_Materiales` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `Notificaciones` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `DestinatarioRol` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `Titulo` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Mensaje` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `Url` varchar(300) CHARACTER SET utf8mb4 NULL,
    `Tipo` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `SolicitudCotizacionId` int NULL,
    `Leida` tinyint(1) NOT NULL,
    `Fecha` datetime(6) NOT NULL,
    CONSTRAINT `PK_Notificaciones` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `Productos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Modelo3DUrl` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Nombre` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Categoria` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
    `Descripcion` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `PrecioBase` decimal(12,2) NOT NULL,
    `ImagenUrl` varchar(500) CHARACTER SET utf8mb4 NULL,
    `PermiteInstalacion` tinyint(1) NOT NULL,
    `Activo` tinyint(1) NOT NULL,
    `FechaCreacion` datetime(6) NOT NULL,
    CONSTRAINT `PK_Productos` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;


CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Value` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `SolicitudesSoporte` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UsuarioId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Tipo` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `Categoria` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
    `Asunto` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Mensaje` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `Estado` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `FechaCreacion` datetime(6) NOT NULL,
    `FechaRespuesta` datetime(6) NULL,
    `Respuesta` varchar(3000) CHARACTER SET utf8mb4 NULL,
    `RespondidoPorId` longtext CHARACTER SET utf8mb4 NULL,
    `Calificacion` int NULL,
    `ComentarioCalificacion` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `FechaCalificacion` datetime(6) NULL,
    CONSTRAINT `PK_SolicitudesSoporte` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SolicitudesSoporte_AspNetUsers_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `ProductoMateriales` (
    `ProductoId` int NOT NULL,
    `MaterialId` int NOT NULL,
    CONSTRAINT `PK_ProductoMateriales` PRIMARY KEY (`ProductoId`, `MaterialId`),
    CONSTRAINT `FK_ProductoMateriales_Materiales_MaterialId` FOREIGN KEY (`MaterialId`) REFERENCES `Materiales` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_ProductoMateriales_Productos_ProductoId` FOREIGN KEY (`ProductoId`) REFERENCES `Productos` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `SolicitudesCotizacion` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `NombreCliente` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Correo` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Telefono` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `ProductoId` int NULL,
    `TipoProducto` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `MaterialId` int NULL,
    `Descripcion` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `Ancho` decimal(10,2) NULL,
    `Alto` decimal(10,2) NULL,
    `Profundidad` decimal(10,2) NULL,
    `Cantidad` int NOT NULL,
    `UnidadMedida` varchar(2) CHARACTER SET utf8mb4 NOT NULL,
    `UbicacionInstalacion` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `UbicacionPersonalizada` varchar(100) CHARACTER SET utf8mb4 NULL,
    `RequiereInstalacion` tinyint(1) NOT NULL,
    `Direccion` varchar(300) CHARACTER SET utf8mb4 NULL,
    `Observaciones` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `FechaSolicitud` datetime(6) NOT NULL,
    `MontoEstimado` decimal(12,2) NULL,
    CONSTRAINT `PK_SolicitudesCotizacion` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SolicitudesCotizacion_Materiales_MaterialId` FOREIGN KEY (`MaterialId`) REFERENCES `Materiales` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_SolicitudesCotizacion_Productos_ProductoId` FOREIGN KEY (`ProductoId`) REFERENCES `Productos` (`Id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;


CREATE TABLE `HistorialMedidas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `Ancho` decimal(10,2) NULL,
    `Alto` decimal(10,2) NULL,
    `Profundidad` decimal(10,2) NULL,
    `Cantidad` int NOT NULL,
    `UsuarioRegistro` varchar(100) CHARACTER SET utf8mb4 NULL,
    `FechaRegistro` datetime(6) NOT NULL,
    `Observaciones` varchar(500) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_HistorialMedidas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_HistorialMedidas_SolicitudesCotizacion_SolicitudCotizacionId` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `SolicitudFotografias` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `RutaArchivo` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `NombreOriginal` varchar(255) CHARACTER SET utf8mb4 NULL,
    `TipoContenido` varchar(100) CHARACTER SET utf8mb4 NULL,
    `FechaCarga` datetime(6) NOT NULL,
    CONSTRAINT `PK_SolicitudFotografias` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SolicitudFotografias_SolicitudesCotizacion_SolicitudCotizaci~` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `ValidacionesTecnicas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `Autor` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
    `Fecha` datetime(6) NOT NULL,
    `Resultado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `Complejidad` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `Observaciones` varchar(1500) CHARACTER SET utf8mb4 NOT NULL,
    `RecomiendaVisita` tinyint(1) NOT NULL,
    `InformacionSolicitada` varchar(1500) CHARACTER SET utf8mb4 NULL,
    `RespuestaCliente` varchar(2000) CHARACTER SET utf8mb4 NULL,
    `FechaRespuesta` datetime(6) NULL,
    `Version` char(36) COLLATE ascii_general_ci NOT NULL,
    CONSTRAINT `PK_ValidacionesTecnicas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_ValidacionesTecnicas_SolicitudesCotizacion_SolicitudCotizaci~` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `VisitasTecnicas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `TecnicoId` varchar(255) CHARACTER SET utf8mb4 NULL,
    `SolicitudCotizacionId` int NOT NULL,
    `FechaHora` datetime(6) NOT NULL,
    `TecnicoAsignado` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Direccion` varchar(300) CHARACTER SET utf8mb4 NOT NULL,
    `Observaciones` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `VisitaCompletada` tinyint(1) NOT NULL,
    `ResultadoVisita` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `FechaFinalizacion` datetime(6) NULL,
    CONSTRAINT `PK_VisitasTecnicas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_VisitasTecnicas_AspNetUsers_TecnicoId` FOREIGN KEY (`TecnicoId`) REFERENCES `AspNetUsers` (`Id`),
    CONSTRAINT `FK_VisitasTecnicas_SolicitudesCotizacion_SolicitudCotizacionId` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `DisenosIA` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `FotografiaBaseId` int NULL,
    `Estilo` varchar(60) CHARACTER SET utf8mb4 NOT NULL,
    `ColorPerfil` varchar(60) CHARACTER SET utf8mb4 NULL,
    `Ambiente` varchar(80) CHARACTER SET utf8mb4 NULL,
    `Preferencias` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `Recomendacion` varchar(5000) CHARACTER SET utf8mb4 NULL,
    `PromptGeneracion` varchar(5000) CHARACTER SET utf8mb4 NULL,
    `RutaImagenGenerada` varchar(500) CHARACTER SET utf8mb4 NULL,
    `ModeloTexto` varchar(100) CHARACTER SET utf8mb4 NULL,
    `ModeloImagen` varchar(100) CHARACTER SET utf8mb4 NULL,
    `EsFavorito` tinyint(1) NOT NULL,
    `FechaGeneracion` datetime(6) NOT NULL,
    CONSTRAINT `PK_DisenosIA` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_DisenosIA_SolicitudFotografias_FotografiaBaseId` FOREIGN KEY (`FotografiaBaseId`) REFERENCES `SolicitudFotografias` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_DisenosIA_SolicitudesCotizacion_SolicitudCotizacionId` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `RevisionesFotografias` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudFotografiaId` int NOT NULL,
    `Estado` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `Observaciones` varchar(1500) CHARACTER SET utf8mb4 NULL,
    `Autor` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `FechaRevision` datetime(6) NOT NULL,
    `AnalisisIA` varchar(5000) CHARACTER SET utf8mb4 NULL,
    `ModeloIA` varchar(100) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_RevisionesFotografias` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RevisionesFotografias_SolicitudFotografias_SolicitudFotograf~` FOREIGN KEY (`SolicitudFotografiaId`) REFERENCES `SolicitudFotografias` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `VisitaTecnicaFotografias` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `VisitaTecnicaId` int NOT NULL,
    `RutaArchivo` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `NombreOriginal` varchar(255) CHARACTER SET utf8mb4 NULL,
    `TipoContenido` varchar(100) CHARACTER SET utf8mb4 NULL,
    `FechaCarga` datetime(6) NOT NULL,
    CONSTRAINT `PK_VisitaTecnicaFotografias` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_VisitaTecnicaFotografias_VisitasTecnicas_VisitaTecnicaId` FOREIGN KEY (`VisitaTecnicaId`) REFERENCES `VisitasTecnicas` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `Cotizaciones` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Version` char(36) COLLATE ascii_general_ci NOT NULL,
    `SolicitudCotizacionId` int NOT NULL,
    `CostoMateriales` decimal(12,2) NOT NULL,
    `ManoObra` decimal(12,2) NOT NULL,
    `CostoInstalacion` decimal(12,2) NOT NULL,
    `OtrosCostos` decimal(12,2) NOT NULL,
    `Subtotal` decimal(12,2) NOT NULL,
    `PorcentajeImpuesto` decimal(5,2) NOT NULL,
    `Impuesto` decimal(12,2) NOT NULL,
    `Descuento` decimal(12,2) NOT NULL,
    `Total` decimal(12,2) NOT NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `DetalleTecnico` varchar(1500) CHARACTER SET utf8mb4 NULL,
    `Condiciones` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `ComentarioCliente` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `FechaCreacion` datetime(6) NOT NULL,
    `FechaVencimiento` datetime(6) NOT NULL,
    `FechaRespuestaCliente` datetime(6) NULL,
    `Congelada` tinyint(1) NOT NULL,
    `FechaCongelacion` datetime(6) NULL,
    `Activa` tinyint(1) NOT NULL,
    `DisenoIAId` int NULL,
    `SnapshotHash` varchar(64) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_Cotizaciones` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Cotizaciones_DisenosIA_DisenoIAId` FOREIGN KEY (`DisenoIAId`) REFERENCES `DisenosIA` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_Cotizaciones_SolicitudesCotizacion_SolicitudCotizacionId` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `PropuestasVisuales` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Modelo3DUrl` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Codigo` varchar(20) CHARACTER SET utf8mb4 NULL,
    `SolicitudCotizacionId` int NOT NULL,
    `DisenoIAId` int NULL,
    `Titulo` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Descripcion` varchar(2000) CHARACTER SET utf8mb4 NOT NULL,
    `RutaImagenPrincipal` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `VersionMayor` int NOT NULL,
    `VersionMenor` int NOT NULL,
    `CreadaPor` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
    `FechaCreacion` datetime(6) NOT NULL,
    `FechaActualizacion` datetime(6) NULL,
    `RowVersion` char(36) COLLATE ascii_general_ci NOT NULL,
    CONSTRAINT `PK_PropuestasVisuales` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PropuestasVisuales_DisenosIA_DisenoIAId` FOREIGN KEY (`DisenoIAId`) REFERENCES `DisenosIA` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_PropuestasVisuales_SolicitudesCotizacion_SolicitudCotizacion~` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `Compras` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CotizacionId` int NOT NULL,
    `ClienteId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `NumeroOrden` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `MetodoPago` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `Total` decimal(12,2) NOT NULL,
    `FechaCompra` datetime(6) NOT NULL,
    `FechaPago` datetime(6) NULL,
    `Observaciones` varchar(500) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_Compras` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Compras_AspNetUsers_ClienteId` FOREIGN KEY (`ClienteId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Compras_Cotizaciones_CotizacionId` FOREIGN KEY (`CotizacionId`) REFERENCES `Cotizaciones` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;


CREATE TABLE `OrdenesPreliminares` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CotizacionId` int NOT NULL,
    `SolicitudCotizacionId` int NOT NULL,
    `Numero` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `FechaCreacion` datetime(6) NOT NULL,
    CONSTRAINT `PK_OrdenesPreliminares` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_OrdenesPreliminares_Cotizaciones_CotizacionId` FOREIGN KEY (`CotizacionId`) REFERENCES `Cotizaciones` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_OrdenesPreliminares_SolicitudesCotizacion_SolicitudCotizacio~` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;


CREATE TABLE `RevisionesCliente` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CotizacionId` int NOT NULL,
    `SolicitudCotizacionId` int NOT NULL,
    `DisenoIAId` int NULL,
    `UsuarioId` varchar(450) CHARACTER SET utf8mb4 NOT NULL,
    `Decision` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `Comentario` varchar(2000) CHARACTER SET utf8mb4 NULL,
    `EstadoSolicitudAnterior` varchar(40) CHARACTER SET utf8mb4 NULL,
    `EstadoSolicitudNuevo` varchar(40) CHARACTER SET utf8mb4 NULL,
    `EstadoCotizacionAnterior` varchar(40) CHARACTER SET utf8mb4 NULL,
    `EstadoCotizacionNuevo` varchar(40) CHARACTER SET utf8mb4 NULL,
    `VersionCotizacion` char(36) COLLATE ascii_general_ci NOT NULL,
    `AceptoTerminos` tinyint(1) NOT NULL,
    `DireccionIp` varchar(45) CHARACTER SET utf8mb4 NULL,
    `UserAgent` varchar(300) CHARACTER SET utf8mb4 NULL,
    `FechaUtc` datetime(6) NOT NULL,
    `SnapshotJson` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_RevisionesCliente` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RevisionesCliente_AspNetUsers_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RevisionesCliente_Cotizaciones_CotizacionId` FOREIGN KEY (`CotizacionId`) REFERENCES `Cotizaciones` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_RevisionesCliente_DisenosIA_DisenoIAId` FOREIGN KEY (`DisenoIAId`) REFERENCES `DisenosIA` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_RevisionesCliente_SolicitudesCotizacion_SolicitudCotizacionId` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;


CREATE TABLE `PropuestaVisualArchivos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `PropuestaVisualId` int NOT NULL,
    `RutaArchivo` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `NombreOriginal` varchar(255) CHARACTER SET utf8mb4 NULL,
    `TipoContenido` varchar(100) CHARACTER SET utf8mb4 NULL,
    `Extension` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `TamanoBytes` bigint NOT NULL,
    `SubidoPor` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
    `FechaCarga` datetime(6) NOT NULL,
    CONSTRAINT `PK_PropuestaVisualArchivos` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PropuestaVisualArchivos_PropuestasVisuales_PropuestaVisualId` FOREIGN KEY (`PropuestaVisualId`) REFERENCES `PropuestasVisuales` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `PropuestaVisualBitacoras` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `PropuestaVisualId` int NOT NULL,
    `Accion` varchar(60) CHARACTER SET utf8mb4 NOT NULL,
    `Detalle` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Usuario` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
    `Fecha` datetime(6) NOT NULL,
    CONSTRAINT `PK_PropuestaVisualBitacoras` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PropuestaVisualBitacoras_PropuestasVisuales_PropuestaVisualId` FOREIGN KEY (`PropuestaVisualId`) REFERENCES `PropuestasVisuales` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `SesionesRA` (
    `Id` char(36) COLLATE ascii_general_ci NOT NULL,
    `SolicitudCotizacionId` int NOT NULL,
    `PropuestaVisualId` int NOT NULL,
    `UsuarioId` varchar(450) CHARACTER SET utf8mb4 NOT NULL,
    `InicioUtc` datetime(6) NOT NULL,
    `UltimaActividadUtc` datetime(6) NOT NULL,
    `FinUtc` datetime(6) NULL,
    `Estado` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `Variante` varchar(120) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_SesionesRA` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SesionesRA_AspNetUsers_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SesionesRA_PropuestasVisuales_PropuestaVisualId` FOREIGN KEY (`PropuestaVisualId`) REFERENCES `PropuestasVisuales` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SesionesRA_SolicitudesCotizacion_SolicitudCotizacionId` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;


CREATE TABLE `Facturas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CompraId` int NOT NULL,
    `NumeroFactura` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `FechaEmision` datetime(6) NOT NULL,
    `Subtotal` decimal(12,2) NOT NULL,
    `Impuesto` decimal(12,2) NOT NULL,
    `Descuento` decimal(12,2) NOT NULL,
    `Total` decimal(12,2) NOT NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Facturas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Facturas_Compras_CompraId` FOREIGN KEY (`CompraId`) REFERENCES `Compras` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;


CREATE TABLE `TrabajosInstalacion` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CompraId` int NULL,
    `SolicitudCotizacionId` int NULL,
    `Cliente` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Producto` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Direccion` varchar(300) CHARACTER SET utf8mb4 NOT NULL,
    `FechaInstalacion` datetime(6) NOT NULL,
    `InstaladorId` varchar(255) CHARACTER SET utf8mb4 NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `MedidasConfirmadas` tinyint(1) NOT NULL,
    `MaterialListo` tinyint(1) NOT NULL,
    `InstalacionIniciada` tinyint(1) NOT NULL,
    `InstalacionRealizada` tinyint(1) NOT NULL,
    `RevisionAcabados` tinyint(1) NOT NULL,
    `LimpiezaFinal` tinyint(1) NOT NULL,
    `Observaciones` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `FechaFinalizacion` datetime(6) NULL,
    CONSTRAINT `PK_TrabajosInstalacion` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_TrabajosInstalacion_AspNetUsers_InstaladorId` FOREIGN KEY (`InstaladorId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_TrabajosInstalacion_Compras_CompraId` FOREIGN KEY (`CompraId`) REFERENCES `Compras` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_TrabajosInstalacion_SolicitudesCotizacion_SolicitudCotizacio~` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;


INSERT INTO `Materiales` (`Id`, `Acabado`, `Activo`, `Color`, `Descripcion`, `Grosor`, `Nombre`, `Perfil`, `PrecioAdicional`, `Tipo`)
VALUES (1, 'Brillante', TRUE, 'Transparente', NULL, 10.0, 'Vidrio templado claro 10 mm', 'Aluminio negro', 0.0, 'Vidrio templado'),
(2, 'Brillante', TRUE, 'Bronce', NULL, 10.0, 'Vidrio templado bronce 10 mm', 'Aluminio negro', 25000.0, 'Vidrio templado'),
(3, 'Natural', TRUE, 'Transparente', NULL, 12.0, 'Vidrio laminado 12 mm', 'Aluminio natural', 35000.0, 'Vidrio laminado'),
(4, 'Mate', TRUE, 'Esmerilado', NULL, 8.0, 'Vidrio esmerilado 8 mm', 'Aluminio negro', 30000.0, 'Vidrio templado');


INSERT INTO `Productos` (`Id`, `Activo`, `Categoria`, `Descripcion`, `FechaCreacion`, `ImagenUrl`, `Modelo3DUrl`, `Nombre`, `PermiteInstalacion`, `PrecioBase`)
VALUES (1, TRUE, 'Divisiones de baño', 'Sistema corredizo en vidrio templado para baño.', TIMESTAMP '2026-01-01 00:00:00', NULL, NULL, 'Puerta de baño corrediza', TRUE, 185000.0),
(2, TRUE, 'Ventanas', 'Ventana corrediza fabricada a medida.', TIMESTAMP '2026-01-01 00:00:00', NULL, NULL, 'Ventana corrediza en aluminio y vidrio', TRUE, 95000.0),
(3, TRUE, 'Espejos', 'Espejo elaborado según las medidas del espacio.', TIMESTAMP '2026-01-01 00:00:00', NULL, NULL, 'Espejo personalizado', TRUE, 65000.0),
(4, TRUE, 'Barandas', 'Baranda moderna en vidrio templado de seguridad.', TIMESTAMP '2026-01-01 00:00:00', NULL, NULL, 'Baranda de vidrio templado', TRUE, 190000.0);


INSERT INTO `ProductoMateriales` (`MaterialId`, `ProductoId`)
VALUES (1, 1),
(2, 1),
(4, 1),
(1, 2),
(2, 2),
(3, 2),
(1, 3),
(4, 3),
(1, 4),
(3, 4);


CREATE INDEX `IX_AspNetRoleClaims_RoleId` ON `AspNetRoleClaims` (`RoleId`);


CREATE UNIQUE INDEX `RoleNameIndex` ON `AspNetRoles` (`NormalizedName`);


CREATE INDEX `IX_AspNetUserClaims_UserId` ON `AspNetUserClaims` (`UserId`);


CREATE INDEX `IX_AspNetUserLogins_UserId` ON `AspNetUserLogins` (`UserId`);


CREATE INDEX `IX_AspNetUserRoles_RoleId` ON `AspNetUserRoles` (`RoleId`);


CREATE INDEX `EmailIndex` ON `AspNetUsers` (`NormalizedEmail`);


CREATE UNIQUE INDEX `UserNameIndex` ON `AspNetUsers` (`NormalizedUserName`);


CREATE INDEX `IX_Compras_ClienteId` ON `Compras` (`ClienteId`);


CREATE UNIQUE INDEX `IX_Compras_CotizacionId` ON `Compras` (`CotizacionId`);


CREATE INDEX `IX_Cotizaciones_DisenoIAId` ON `Cotizaciones` (`DisenoIAId`);


CREATE INDEX `IX_Cotizaciones_SolicitudCotizacionId` ON `Cotizaciones` (`SolicitudCotizacionId`);


CREATE INDEX `IX_DisenosIA_FotografiaBaseId` ON `DisenosIA` (`FotografiaBaseId`);


CREATE INDEX `IX_DisenosIA_SolicitudCotizacionId` ON `DisenosIA` (`SolicitudCotizacionId`);


CREATE UNIQUE INDEX `IX_Facturas_CompraId` ON `Facturas` (`CompraId`);


CREATE INDEX `IX_HistorialMedidas_SolicitudCotizacionId` ON `HistorialMedidas` (`SolicitudCotizacionId`);


CREATE INDEX `IX_Notificaciones_DestinatarioRol_Leida` ON `Notificaciones` (`DestinatarioRol`, `Leida`);


CREATE UNIQUE INDEX `IX_OrdenesPreliminares_CotizacionId` ON `OrdenesPreliminares` (`CotizacionId`);


CREATE UNIQUE INDEX `IX_OrdenesPreliminares_Numero` ON `OrdenesPreliminares` (`Numero`);


CREATE INDEX `IX_OrdenesPreliminares_SolicitudCotizacionId` ON `OrdenesPreliminares` (`SolicitudCotizacionId`);


CREATE INDEX `IX_ProductoMateriales_MaterialId` ON `ProductoMateriales` (`MaterialId`);


CREATE UNIQUE INDEX `IX_PropuestasVisuales_Codigo` ON `PropuestasVisuales` (`Codigo`);


CREATE INDEX `IX_PropuestasVisuales_DisenoIAId` ON `PropuestasVisuales` (`DisenoIAId`);


CREATE INDEX `IX_PropuestasVisuales_SolicitudCotizacionId` ON `PropuestasVisuales` (`SolicitudCotizacionId`);


CREATE INDEX `IX_PropuestaVisualArchivos_PropuestaVisualId` ON `PropuestaVisualArchivos` (`PropuestaVisualId`);


CREATE INDEX `IX_PropuestaVisualBitacoras_PropuestaVisualId` ON `PropuestaVisualBitacoras` (`PropuestaVisualId`);


CREATE UNIQUE INDEX `IX_RevisionesCliente_CotizacionId_VersionCotizacion` ON `RevisionesCliente` (`CotizacionId`, `VersionCotizacion`);


CREATE INDEX `IX_RevisionesCliente_DisenoIAId` ON `RevisionesCliente` (`DisenoIAId`);


CREATE INDEX `IX_RevisionesCliente_FechaUtc` ON `RevisionesCliente` (`FechaUtc`);


CREATE INDEX `IX_RevisionesCliente_SolicitudCotizacionId` ON `RevisionesCliente` (`SolicitudCotizacionId`);


CREATE INDEX `IX_RevisionesCliente_UsuarioId` ON `RevisionesCliente` (`UsuarioId`);


CREATE INDEX `IX_RevisionesFotografias_SolicitudFotografiaId` ON `RevisionesFotografias` (`SolicitudFotografiaId`);


CREATE INDEX `IX_SesionesRA_Estado_UltimaActividadUtc` ON `SesionesRA` (`Estado`, `UltimaActividadUtc`);


CREATE INDEX `IX_SesionesRA_InicioUtc` ON `SesionesRA` (`InicioUtc`);


CREATE INDEX `IX_SesionesRA_PropuestaVisualId` ON `SesionesRA` (`PropuestaVisualId`);


CREATE INDEX `IX_SesionesRA_SolicitudCotizacionId` ON `SesionesRA` (`SolicitudCotizacionId`);


CREATE INDEX `IX_SesionesRA_UsuarioId` ON `SesionesRA` (`UsuarioId`);


CREATE INDEX `IX_SolicitudesCotizacion_MaterialId` ON `SolicitudesCotizacion` (`MaterialId`);


CREATE INDEX `IX_SolicitudesCotizacion_ProductoId` ON `SolicitudesCotizacion` (`ProductoId`);


CREATE INDEX `IX_SolicitudesSoporte_UsuarioId` ON `SolicitudesSoporte` (`UsuarioId`);


CREATE INDEX `IX_SolicitudFotografias_SolicitudCotizacionId` ON `SolicitudFotografias` (`SolicitudCotizacionId`);


CREATE UNIQUE INDEX `IX_TrabajosInstalacion_CompraId` ON `TrabajosInstalacion` (`CompraId`);


CREATE INDEX `IX_TrabajosInstalacion_InstaladorId` ON `TrabajosInstalacion` (`InstaladorId`);


CREATE INDEX `IX_TrabajosInstalacion_SolicitudCotizacionId` ON `TrabajosInstalacion` (`SolicitudCotizacionId`);


CREATE INDEX `IX_ValidacionesTecnicas_SolicitudCotizacionId` ON `ValidacionesTecnicas` (`SolicitudCotizacionId`);


CREATE INDEX `IX_VisitasTecnicas_SolicitudCotizacionId` ON `VisitasTecnicas` (`SolicitudCotizacionId`);


CREATE INDEX `IX_VisitasTecnicas_TecnicoId` ON `VisitasTecnicas` (`TecnicoId`);


CREATE INDEX `IX_VisitaTecnicaFotografias_VisitaTecnicaId` ON `VisitaTecnicaFotografias` (`VisitaTecnicaId`);




CREATE TABLE `__EFMigrationsHistory` (`MigrationId` varchar(150) NOT NULL, `ProductVersion` varchar(32) NOT NULL, PRIMARY KEY (`MigrationId`));
INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES
('20260807041350_InitialCreate', '8.0.13'),
('20260807053520_AddIdentityUsuarios', '8.0.13'),
('20260808211447_ProductosMaterialesFotografias', '8.0.13'),
('20260811032810_ComprasFacturacionEInstaladores', '8.0.13'),
('20260811051935_AgregarDisenosIA', '8.0.13'),
('20260928223357_AgregarModuloSoporte', '8.0.13'),
('20261005030136_ValidacionTecnicaYAjustesCotizacion', '8.0.13'),
('20261005163008_AgregarDatosSaludYContactoEmergencia', '8.0.13'),
('20261005184229_AgregarHistorialMedidas', '8.0.13'),
('20261005234005_AgregarFechaFinalizacionVisita', '8.0.13'),
('20261007033709_AgregarFotografiasVisitaTecnica', '8.0.13'),
('20261009104708_AgregarTecnicoIdVisita', '8.0.13'),
('20261009141044_AgregarMedidasYUbicacionSolicitud', '8.0.13'),
('20261103001030_AgregarPropuestaVisual', '8.0.13'),
('20261107234002_Modulo15RevisionCliente', '8.0.13'),
('20261126023216_SincronizarSnapshot', '8.0.13'),
('20261129003143_Modulo21RealidadAumentada', '8.0.13');
