START TRANSACTION;

ALTER TABLE `TrabajosInstalacion` ADD `CierreAprobado` tinyint(1) NOT NULL DEFAULT FALSE;

ALTER TABLE `TrabajosInstalacion` ADD `CierreAprobadoPor` varchar(120) CHARACTER SET utf8mb4 NULL;

ALTER TABLE `TrabajosInstalacion` ADD `FechaCierreAprobado` datetime(6) NULL;

CREATE TABLE `AnalisisMateriales` (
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
    CONSTRAINT `FK_AnalisisMateriales_SolicitudesCotizacion_SolicitudCotizacion~` FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `SolicitudesCotizacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `InstalacionEtapas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `TrabajoInstalacionId` int NOT NULL,
    `Clave` varchar(40) CHARACTER SET utf8mb4 NOT NULL,
    `Estado` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `FechaActualizacion` datetime(6) NOT NULL,
    CONSTRAINT `PK_InstalacionEtapas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_InstalacionEtapas_TrabajosInstalacion_TrabajoInstalacionId` FOREIGN KEY (`TrabajoInstalacionId`) REFERENCES `TrabajosInstalacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `InstalacionEvidencias` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `TrabajoInstalacionId` int NOT NULL,
    `RutaArchivo` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `NombreOriginal` varchar(255) CHARACTER SET utf8mb4 NULL,
    `TipoContenido` varchar(100) CHARACTER SET utf8mb4 NULL,
    `CargadaPor` varchar(120) CHARACTER SET utf8mb4 NULL,
    `FechaCarga` datetime(6) NOT NULL,
    CONSTRAINT `PK_InstalacionEvidencias` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_InstalacionEvidencias_TrabajosInstalacion_TrabajoInstalacion~` FOREIGN KEY (`TrabajoInstalacionId`) REFERENCES `TrabajosInstalacion` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `IX_AnalisisMateriales_SolicitudCotizacionId` ON `AnalisisMateriales` (`SolicitudCotizacionId`);

CREATE UNIQUE INDEX `IX_InstalacionEtapas_TrabajoInstalacionId_Clave` ON `InstalacionEtapas` (`TrabajoInstalacionId`, `Clave`);

CREATE INDEX `IX_InstalacionEvidencias_TrabajoInstalacionId` ON `InstalacionEvidencias` (`TrabajoInstalacionId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261129042538_Sprint4_M19_M22A', '8.0.13');

COMMIT;

