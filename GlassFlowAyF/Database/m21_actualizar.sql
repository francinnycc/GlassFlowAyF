START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    ALTER TABLE `PropuestasVisuales` ADD `Modelo3DUrl` varchar(500) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    ALTER TABLE `Productos` ADD `Modelo3DUrl` varchar(500) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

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

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    UPDATE `Productos` SET `Modelo3DUrl` = NULL
    WHERE `Id` = 1;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    UPDATE `Productos` SET `Modelo3DUrl` = NULL
    WHERE `Id` = 2;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    UPDATE `Productos` SET `Modelo3DUrl` = NULL
    WHERE `Id` = 3;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    UPDATE `Productos` SET `Modelo3DUrl` = NULL
    WHERE `Id` = 4;
    SELECT ROW_COUNT();


    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    CREATE INDEX `IX_SesionesRA_Estado_UltimaActividadUtc` ON `SesionesRA` (`Estado`, `UltimaActividadUtc`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    CREATE INDEX `IX_SesionesRA_InicioUtc` ON `SesionesRA` (`InicioUtc`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    CREATE INDEX `IX_SesionesRA_PropuestaVisualId` ON `SesionesRA` (`PropuestaVisualId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    CREATE INDEX `IX_SesionesRA_SolicitudCotizacionId` ON `SesionesRA` (`SolicitudCotizacionId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    CREATE INDEX `IX_SesionesRA_UsuarioId` ON `SesionesRA` (`UsuarioId`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261129003143_Modulo21RealidadAumentada') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261129003143_Modulo21RealidadAumentada', '8.0.13');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;
