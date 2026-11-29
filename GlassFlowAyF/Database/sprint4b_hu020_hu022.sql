-- Sprint 4B: seguimiento y control de proyectos (HU-020) y apoyo a HU-022.
-- Se aplica sobre una base de datos que YA contiene las tablas de Sprint 4A.
-- No altera tablas existentes; solo crea las tres tablas nuevas de forma idempotente.

START TRANSACTION;

-- ------------------------------------------------------------------
-- Precondición: esta instalación no tenía aplicado el script Sprint 4A.
-- Se crean solo las tablas/columnas que falten; no se modifica ningún dato.
-- ------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `AnalisisMateriales` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `FechaCalculo` datetime(6) NOT NULL,
    `CalculadoPor` varchar(120) CHARACTER SET utf8mb4 NULL,
    `AnchoPiezaM` decimal(10,3) NOT NULL,
    `AltoPiezaM` decimal(10,3) NOT NULL,
    `Cantidad` int NOT NULL,
    `GrosorMm` decimal(8,2) NULL,
    `AreaNetaM2` decimal(12,3) NOT NULL,
    `LaminaLargoM` decimal(8,2) NOT NULL,
    `LaminaAnchoM` decimal(8,2) NOT NULL,
    `PiezaSobreLargoM` decimal(10,3) NOT NULL,
    `PiezaSobreAnchoM` decimal(10,3) NOT NULL,
    `ColumnasPorLamina` int NOT NULL,
    `FilasPorLamina` int NOT NULL,
    `PiezasPorLamina` int NOT NULL,
    `LaminasNecesarias` int NOT NULL,
    `AreaConsumidaM2` decimal(12,3) NOT NULL,
    `RetazoReutilizableM2` decimal(12,3) NOT NULL,
    `DesperdicioM2` decimal(12,3) NOT NULL,
    `PorcentajeDesperdicio` decimal(5,2) NOT NULL,
    `PesoEstimadoKg` decimal(12,2) NULL,
    `PerimetroTotalM` decimal(12,2) NOT NULL,
    `BarrasPerfil` int NOT NULL,
    `SobrantePerfilM` decimal(12,2) NOT NULL,
    `PorcentajeDesperdicioPerfil` decimal(5,2) NOT NULL,
    `Advertencias` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Recomendaciones` varchar(3000) CHARACTER SET utf8mb4 NULL,
    `FechaRecomendaciones` datetime(6) NULL,
    CONSTRAINT `PK_AnalisisMateriales` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_AnalisisMateriales_SolicitudCotizacionId` (`SolicitudCotizacionId`),
    CONSTRAINT `FK_AnalisisMateriales_SolicitudesCotizacion_SolicitudCotizacion~`
        FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `InstalacionEtapas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `TrabajoInstalacionId` int NOT NULL,
    `Clave` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `Estado` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `FechaActualizacion` datetime(6) NOT NULL,
    CONSTRAINT `PK_InstalacionEtapas` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_InstalacionEtapas_TrabajoInstalacionId_Clave` (`TrabajoInstalacionId`, `Clave`),
    CONSTRAINT `FK_InstalacionEtapas_TrabajosInstalacion_TrabajoInstalacionId`
        FOREIGN KEY (`TrabajoInstalacionId`) REFERENCES `TrabajosInstalacion` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `InstalacionEvidencias` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `TrabajoInstalacionId` int NOT NULL,
    `RutaArchivo` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `NombreOriginal` varchar(255) CHARACTER SET utf8mb4 NULL,
    `TipoContenido` varchar(100) CHARACTER SET utf8mb4 NULL,
    `CargadaPor` varchar(120) CHARACTER SET utf8mb4 NULL,
    `FechaCarga` datetime(6) NOT NULL,
    CONSTRAINT `PK_InstalacionEvidencias` PRIMARY KEY (`Id`),
    INDEX `IX_InstalacionEvidencias_TrabajoInstalacionId` (`TrabajoInstalacionId`),
    CONSTRAINT `FK_InstalacionEvidencias_TrabajosInstalacion_TrabajoInstalacion~`
        FOREIGN KEY (`TrabajoInstalacionId`) REFERENCES `TrabajosInstalacion` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

SET @columna = (SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'trabajosinstalacion' AND COLUMN_NAME = 'CierreAprobado');
SET @sql = IF(@columna = 0,
    'ALTER TABLE `TrabajosInstalacion` ADD `CierreAprobado` tinyint(1) NOT NULL DEFAULT FALSE', 'SELECT 1');
PREPARE sentencia FROM @sql; EXECUTE sentencia; DEALLOCATE PREPARE sentencia;

SET @columna = (SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'trabajosinstalacion' AND COLUMN_NAME = 'CierreAprobadoPor');
SET @sql = IF(@columna = 0,
    'ALTER TABLE `TrabajosInstalacion` ADD `CierreAprobadoPor` varchar(120) CHARACTER SET utf8mb4 NULL', 'SELECT 1');
PREPARE sentencia FROM @sql; EXECUTE sentencia; DEALLOCATE PREPARE sentencia;

SET @columna = (SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'trabajosinstalacion' AND COLUMN_NAME = 'FechaCierreAprobado');
SET @sql = IF(@columna = 0,
    'ALTER TABLE `TrabajosInstalacion` ADD `FechaCierreAprobado` datetime(6) NULL', 'SELECT 1');
PREPARE sentencia FROM @sql; EXECUTE sentencia; DEALLOCATE PREPARE sentencia;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
SELECT '20261129042538_Sprint4_M19_M22A', '8.0.13'
WHERE NOT EXISTS (
    SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129042538_Sprint4_M19_M22A'
);

CREATE TABLE IF NOT EXISTS `HistorialEstadosProyecto` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `EstadoAnterior` varchar(40) CHARACTER SET utf8mb4 NULL,
    `EstadoNuevo` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `FechaCambio` datetime(6) NOT NULL,
    `Usuario` varchar(120) CHARACTER SET utf8mb4 NULL,
    `Origen` varchar(120) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_HistorialEstadosProyecto` PRIMARY KEY (`Id`),
    INDEX `IX_HistorialEstadosProyecto_SolicitudCotizacionId_FechaCambio` (`SolicitudCotizacionId`, `FechaCambio`),
    CONSTRAINT `FK_HistorialEstadosProyecto_SolicitudesCotizacion_SolicitudCoti~`
        FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `ConfigPlazosEstado` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `HorasMaximas` int NOT NULL,
    `Activo` tinyint(1) NOT NULL DEFAULT TRUE,
    `Descripcion` varchar(500) CHARACTER SET utf8mb4 NULL,
    `FechaActualizacion` datetime(6) NOT NULL,
    `ActualizadoPor` varchar(120) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_ConfigPlazosEstado` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_ConfigPlazosEstado_Estado` (`Estado`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `AlertasRetraso` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SolicitudCotizacionId` int NOT NULL,
    `Estado` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `FechaInicioEstado` datetime(6) NOT NULL,
    `HorasMaximas` int NOT NULL,
    `HorasTranscurridas` int NOT NULL,
    `FechaDeteccion` datetime(6) NOT NULL,
    `EstadoAlerta` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    `FechaResolucion` datetime(6) NULL,
    `ResueltaPor` varchar(120) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AlertasRetraso` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_AlertasRetraso_SolicitudCotizacionId_Estado_FechaInicioEstado`
        (`SolicitudCotizacionId`, `Estado`, `FechaInicioEstado`),
    INDEX `IX_AlertasRetraso_EstadoAlerta_FechaDeteccion` (`EstadoAlerta`, `FechaDeteccion`),
    CONSTRAINT `FK_AlertasRetraso_SolicitudesCotizacion_SolicitudCotizacionId`
        FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
SELECT '20261129182529_SeguimientoProyectosSprint4B', '8.0.3'
WHERE NOT EXISTS (
    SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129182529_SeguimientoProyectosSprint4B'
);

COMMIT;
