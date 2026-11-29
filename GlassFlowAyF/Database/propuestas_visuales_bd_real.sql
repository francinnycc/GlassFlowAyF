START TRANSACTION;

CREATE TABLE IF NOT EXISTS `propuestasvisuales` (
    `Id` int NOT NULL AUTO_INCREMENT,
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
    `RowVersion` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
    CONSTRAINT `PK_PropuestasVisuales` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_PropuestasVisuales_Codigo` (`Codigo`),
    INDEX `IX_PropuestasVisuales_DisenoIAId` (`DisenoIAId`),
    INDEX `IX_PropuestasVisuales_SolicitudCotizacionId` (`SolicitudCotizacionId`),
    CONSTRAINT `FK_PropuestasVisuales_DisenosIA_DisenoIAId`
        FOREIGN KEY (`DisenoIAId`) REFERENCES `disenosia` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_PropuestasVisuales_SolicitudesCotizacion_SolicitudCotizacion~`
        FOREIGN KEY (`SolicitudCotizacionId`) REFERENCES `solicitudescotizacion` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `propuestavisualarchivos` (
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
    INDEX `IX_PropuestaVisualArchivos_PropuestaVisualId` (`PropuestaVisualId`),
    CONSTRAINT `FK_PropuestaVisualArchivos_PropuestasVisuales_PropuestaVisualId`
        FOREIGN KEY (`PropuestaVisualId`) REFERENCES `propuestasvisuales` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `propuestavisualbitacoras` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `PropuestaVisualId` int NOT NULL,
    `Accion` varchar(60) CHARACTER SET utf8mb4 NOT NULL,
    `Detalle` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Usuario` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
    `Fecha` datetime(6) NOT NULL,
    CONSTRAINT `PK_PropuestaVisualBitacoras` PRIMARY KEY (`Id`),
    INDEX `IX_PropuestaVisualBitacoras_PropuestaVisualId` (`PropuestaVisualId`),
    CONSTRAINT `FK_PropuestaVisualBitacoras_PropuestasVisuales_PropuestaVisualId`
        FOREIGN KEY (`PropuestaVisualId`) REFERENCES `propuestasvisuales` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
SELECT '20261103001030_AgregarPropuestaVisual', '8.0.3'
WHERE NOT EXISTS (
    SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261103001030_AgregarPropuestaVisual'
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
SELECT '20261126023216_SincronizarSnapshot', '8.0.3'
WHERE NOT EXISTS (
    SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261126023216_SincronizarSnapshot'
);

COMMIT;
