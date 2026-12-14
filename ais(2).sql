-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: Dec 14, 2026 at 03:43 PM
-- Server version: 8.4.7
-- PHP Version: 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `ais`
--

-- --------------------------------------------------------

--
-- Table structure for table `administratorius`
--

DROP TABLE IF EXISTS `administratorius`;
CREATE TABLE IF NOT EXISTS `administratorius` (
  `Administratorius ID` int NOT NULL AUTO_INCREMENT,
  `Vardas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Pavardė` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Elektroninis paštas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `Prisijungimas ID` int DEFAULT NULL,
  PRIMARY KEY (`Administratorius ID`),
  KEY `FK_administratorius_Prisijungimas ID2` (`Prisijungimas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=996951 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `administratorius`
--

INSERT INTO `administratorius` (`Administratorius ID`, `Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`) VALUES
(1, 'Milda', 'Butkienė', 'milda.butkiene@ais.lt', 1),
(2, 'Tomas', 'Kairys', 'tomas.kairys@ais.lt', 2),
(3, 'Milda', 'Butkienė', 'milda.butkiene@ais.lt', 1),
(4, 'Tomas', 'Kairys', 'tomas.kairys@ais.lt', 2),
(5, 'Milda', 'Butkienė', 'milda.butkiene@ais.lt', 1),
(6, 'Tomas', 'Kairys', 'tomas.kairys@ais.lt', 2);

-- --------------------------------------------------------

--
-- Table structure for table `dalykas`
--

DROP TABLE IF EXISTS `dalykas`;
CREATE TABLE IF NOT EXISTS `dalykas` (
  `Dalykas ID` int NOT NULL AUTO_INCREMENT,
  `Pavadinimas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Dėstytojas ID` int DEFAULT NULL,
  PRIMARY KEY (`Dalykas ID`),
  KEY `FK_dalykas_Dėstytojas ID2` (`Dėstytojas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=83 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `dalykas`
--

INSERT INTO `dalykas` (`Dalykas ID`, `Pavadinimas`, `Dėstytojas ID`) VALUES
(1, 'Duomenų bazės', 1),
(2, 'Objektinis programavimas', 2),
(3, 'Web technologijos', 3),
(4, 'Operacinės sistemos', 4),
(5, 'Programų testavimas', 1),
(6, 'Duomenų bazės', 1),
(7, 'Objektinis programavimas', 2),
(8, 'Web technologijos', 3),
(9, 'Operacinės sistemos', 4),
(10, 'Programų testavimas', 1);

-- --------------------------------------------------------

--
-- Table structure for table `dėstytojas`
--

DROP TABLE IF EXISTS `dėstytojas`;
CREATE TABLE IF NOT EXISTS `dėstytojas` (
  `Dėstytojas ID` int NOT NULL AUTO_INCREMENT,
  `Vardas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Pavardė` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Elektroninis paštas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Prisijungimas ID` int DEFAULT NULL,
  PRIMARY KEY (`Dėstytojas ID`),
  KEY `FK_dėstytojas_Prisijungimas ID` (`Prisijungimas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=995389 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `dėstytojas`
--

INSERT INTO `dėstytojas` (`Dėstytojas ID`, `Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`) VALUES
(1, 'Laura', 'Savickienė', 'laura.savickiene@ais.lt', 3),
(2, 'Darius', 'Brazaitis', 'darius.brazaitis@ais.lt', 4),
(3, 'Eglė', 'Žemaitytė', 'egle.zemaityte@ais.lt', 5),
(4, 'Mindaugas', 'Urbonas', 'mindaugas.urbonas@ais.lt', 6),
(5, 'Laura', 'Savickienė', 'laura.savickiene@ais.lt', 3),
(6, 'Darius', 'Brazaitis', 'darius.brazaitis@ais.lt', 4),
(7, 'Eglė', 'Žemaitytė', 'egle.zemaityte@ais.lt', 5),
(8, 'Mindaugas', 'Urbonas', 'mindaugas.urbonas@ais.lt', 6),
(9, 'Laura', 'Savickienė', 'laura.savickiene@ais.lt', 3),
(10, 'Darius', 'Brazaitis', 'darius.brazaitis@ais.lt', 4),
(11, 'Eglė', 'Žemaitytė', 'egle.zemaityte@ais.lt', 5),
(12, 'Mindaugas', 'Urbonas', 'mindaugas.urbonas@ais.lt', 6);

-- --------------------------------------------------------

--
-- Table structure for table `grupė`
--

DROP TABLE IF EXISTS `grupė`;
CREATE TABLE IF NOT EXISTS `grupė` (
  `Grupė ID` int NOT NULL AUTO_INCREMENT,
  `Studentas ID` int NOT NULL,
  `Pavadinimas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`Grupė ID`),
  KEY `FK_grupė_Studentas ID` (`Studentas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=48 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `grupė`
--

INSERT INTO `grupė` (`Grupė ID`, `Studentas ID`, `Pavadinimas`) VALUES
(1, 1, 'PI-25A'),
(2, 2, 'PI-25A'),
(3, 3, 'PI-25A'),
(4, 4, 'PI-25A'),
(5, 5, 'IS-25B'),
(6, 6, 'IS-25B'),
(7, 7, 'IS-25B'),
(8, 8, 'IS-25B'),
(9, 9, 'PS-25C'),
(10, 10, 'PS-25C'),
(11, 11, 'PS-25C'),
(12, 12, 'PS-25C'),
(13, 1, 'integration.grupe.atnaujinta'),
(17, 1, 'integration.grupe.command'),
(18, 1, 'integration.grupe.atnaujinta'),
(22, 1, 'integration.grupe.command'),
(23, 1, 'integration.grupe.atnaujinta'),
(27, 1, 'integration.grupe.command'),
(28, 1, 'integration.grupe.atnaujinta'),
(32, 1, 'integration.grupe.command'),
(33, 1, 'integration.grupe.atnaujinta'),
(37, 1, 'integration.grupe.command'),
(38, 1, 'integration.grupe.atnaujinta'),
(42, 1, 'integration.grupe.command'),
(43, 1, 'integration.grupe.atnaujinta'),
(47, 1, 'integration.grupe.command');

-- --------------------------------------------------------

--
-- Table structure for table `grupės sukūrimas`
--

DROP TABLE IF EXISTS `grupės sukūrimas`;
CREATE TABLE IF NOT EXISTS `grupės sukūrimas` (
  `Grupės sukūrimas ID` int NOT NULL AUTO_INCREMENT,
  `Administratorius ID` int NOT NULL,
  `Grupė ID` int NOT NULL,
  PRIMARY KEY (`Grupės sukūrimas ID`),
  KEY `FK_grupės sukūrimas_Administratorius ID2` (`Administratorius ID`),
  KEY `FK_grupės sukūrimas_Grupė ID2` (`Grupė ID`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `grupės sukūrimas`
--

INSERT INTO `grupės sukūrimas` (`Grupės sukūrimas ID`, `Administratorius ID`, `Grupė ID`) VALUES
(1, 1, 1),
(2, 1, 2),
(3, 1, 3),
(4, 1, 4),
(5, 1, 5),
(6, 1, 6),
(7, 1, 7),
(8, 1, 8),
(9, 2, 9),
(10, 2, 10),
(11, 2, 11),
(12, 2, 12);

-- --------------------------------------------------------

--
-- Table structure for table `pažymys`
--

DROP TABLE IF EXISTS `pažymys`;
CREATE TABLE IF NOT EXISTS `pažymys` (
  `Pažymys ID` int NOT NULL AUTO_INCREMENT,
  `Dėstytojo įvestas pažymys` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Dalykas ID` int NOT NULL,
  `Studentas ID` int NOT NULL,
  PRIMARY KEY (`Pažymys ID`),
  KEY `FK_pažymys_Dalykas ID2` (`Dalykas ID`),
  KEY `FK_pažymys_Studentas ID` (`Studentas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=80 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `pažymys`
--

INSERT INTO `pažymys` (`Pažymys ID`, `Dėstytojo įvestas pažymys`, `Dalykas ID`, `Studentas ID`) VALUES
(1, '9', 1, 1),
(2, '8', 2, 1),
(3, '10', 1, 2),
(4, '7', 3, 2),
(5, '8', 1, 3),
(6, '9', 5, 3),
(7, '6', 2, 4),
(8, '8', 4, 4),
(9, '10', 1, 5),
(10, '9', 3, 5),
(11, '7', 2, 6),
(12, '8', 4, 6),
(13, '9', 1, 7),
(14, '9', 5, 7),
(15, '8', 3, 8),
(16, '7', 4, 8),
(17, '10', 2, 9),
(18, '9', 5, 9),
(19, '8', 1, 10),
(20, '7', 2, 10),
(21, '9', 3, 11),
(22, '8', 4, 11),
(23, '7', 1, 12),
(24, '8', 5, 12);

-- --------------------------------------------------------

--
-- Table structure for table `prisijungimas`
--

DROP TABLE IF EXISTS `prisijungimas`;
CREATE TABLE IF NOT EXISTS `prisijungimas` (
  `Prisijungimas ID` int NOT NULL AUTO_INCREMENT,
  `Vardas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Slaptažodis` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Role` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`Prisijungimas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=996955 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `prisijungimas`
--

INSERT INTO `prisijungimas` (`Prisijungimas ID`, `Vardas`, `Slaptažodis`, `Role`) VALUES
(1, 'milda.butkiene', 'AdminPass2026!', 'Administratorius'),
(2, 'tomas.kairys', 'AdminPass2026!', 'Administratorius'),
(3, 'laura.savickiene', 'DestPass2026!', 'Dėstytojas'),
(4, 'darius.brazaitis', 'DestPass2026!', 'Dėstytojas'),
(5, 'egle.zemaityte', 'DestPass2026!', 'Dėstytojas'),
(6, 'mindaugas.urbonas', 'DestPass2026!', 'Dėstytojas'),
(7, 'kamile.jonaitiene', 'StudPass2026!', 'Studentas'),
(8, 'mantas.petraitis', 'StudPass2026!', 'Studentas'),
(9, 'simona.kazlauskaite', 'StudPass2026!', 'Studentas'),
(10, 'lukas.jankauskas', 'StudPass2026!', 'Studentas'),
(11, 'gabija.novickaite', 'StudPass2026!', 'Studentas'),
(12, 'arnoldas.balciunas', 'StudPass2026!', 'Studentas'),
(13, 'greta.rimkute', 'StudPass2026!', 'Studentas'),
(14, 'justas.malinauskas', 'StudPass2026!', 'Studentas'),
(15, 'monika.paulauskaite', 'StudPass2026!', 'Studentas'),
(16, 'domantas.svedas', 'StudPass2026!', 'Studentas'),
(17, 'karolina.vaitkute', 'StudPass2026!', 'Studentas'),
(18, 'edvinas.bieliauskas', 'StudPass2026!', 'Studentas'),
(19, 'milda.butkiene', 'AdminPass2026!', 'Administratorius'),
(20, 'tomas.kairys', 'AdminPass2026!', 'Administratorius'),
(21, 'laura.savickiene', 'DestPass2026!', 'Dėstytojas'),
(22, 'darius.brazaitis', 'DestPass2026!', 'Dėstytojas'),
(23, 'egle.zemaityte', 'DestPass2026!', 'Dėstytojas'),
(24, 'mindaugas.urbonas', 'DestPass2026!', 'Dėstytojas'),
(25, 'kamile.jonaitiene', 'StudPass2026!', 'Studentas'),
(26, 'mantas.petraitis', 'StudPass2026!', 'Studentas'),
(27, 'simona.kazlauskaite', 'StudPass2026!', 'Studentas'),
(28, 'lukas.jankauskas', 'StudPass2026!', 'Studentas'),
(29, 'gabija.novickaite', 'StudPass2026!', 'Studentas'),
(30, 'arnoldas.balciunas', 'StudPass2026!', 'Studentas'),
(31, 'greta.rimkute', 'StudPass2026!', 'Studentas'),
(32, 'justas.malinauskas', 'StudPass2026!', 'Studentas'),
(33, 'monika.paulauskaite', 'StudPass2026!', 'Studentas'),
(34, 'domantas.svedas', 'StudPass2026!', 'Studentas'),
(35, 'karolina.vaitkute', 'StudPass2026!', 'Studentas'),
(36, 'edvinas.bieliauskas', 'StudPass2026!', 'Studentas'),
(37, 'milda.butkiene', 'AdminPass2026!', 'Administratorius'),
(38, 'tomas.kairys', 'AdminPass2026!', 'Administratorius'),
(39, 'laura.savickiene', 'DestPass2026!', 'Dėstytojas'),
(40, 'darius.brazaitis', 'DestPass2026!', 'Dėstytojas'),
(41, 'egle.zemaityte', 'DestPass2026!', 'Dėstytojas'),
(42, 'mindaugas.urbonas', 'DestPass2026!', 'Dėstytojas'),
(43, 'kamile.jonaitiene', 'StudPass2026!', 'Studentas'),
(44, 'mantas.petraitis', 'StudPass2026!', 'Studentas'),
(45, 'simona.kazlauskaite', 'StudPass2026!', 'Studentas'),
(46, 'lukas.jankauskas', 'StudPass2026!', 'Studentas'),
(47, 'gabija.novickaite', 'StudPass2026!', 'Studentas'),
(48, 'arnoldas.balciunas', 'StudPass2026!', 'Studentas'),
(49, 'greta.rimkute', 'StudPass2026!', 'Studentas'),
(50, 'justas.malinauskas', 'StudPass2026!', 'Studentas'),
(51, 'monika.paulauskaite', 'StudPass2026!', 'Studentas'),
(52, 'domantas.svedas', 'StudPass2026!', 'Studentas'),
(53, 'karolina.vaitkute', 'StudPass2026!', 'Studentas'),
(54, 'edvinas.bieliauskas', 'StudPass2026!', 'Studentas');

-- --------------------------------------------------------

--
-- Table structure for table `studentas`
--

DROP TABLE IF EXISTS `studentas`;
CREATE TABLE IF NOT EXISTS `studentas` (
  `Studentas ID` int NOT NULL AUTO_INCREMENT,
  `Vardas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Pavardė` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Elektroninis paštas` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Prisijungimas ID` int NOT NULL DEFAULT '1',
  PRIMARY KEY (`Studentas ID`),
  UNIQUE KEY `uq_studentas_el_pastas` (`Elektroninis paštas`),
  KEY `FK_studentas_Prisijungimas ID2` (`Prisijungimas ID`)
) ENGINE=InnoDB AUTO_INCREMENT=991891 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `studentas`
--

INSERT INTO `studentas` (`Studentas ID`, `Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`) VALUES
(1, 'Kamilė', 'Jonaitienė', 'kamile.jonaitiene@stud.ais.lt', 7),
(2, 'Mantas', 'Petraitis', 'mantas.petraitis@stud.ais.lt', 8),
(3, 'Simona', 'Kazlauskaitė', 'simona.kazlauskaite@stud.ais.lt', 9),
(4, 'Lukas', 'Jankauskas', 'lukas.jankauskas@stud.ais.lt', 10),
(5, 'Gabija', 'Novickaitė', 'gabija.novickaite@stud.ais.lt', 11),
(6, 'Arnoldas', 'Balčiūnas', 'arnoldas.balciunas@stud.ais.lt', 12),
(7, 'Greta', 'Rimkutė', 'greta.rimkute@stud.ais.lt', 13),
(8, 'Justas', 'Malinauskas', 'justas.malinauskas@stud.ais.lt', 14),
(9, 'Monika', 'Paulauskaitė', 'monika.paulauskaite@stud.ais.lt', 15),
(10, 'Domantas', 'Švedas', 'domantas.svedas@stud.ais.lt', 16),
(11, 'Karolina', 'Vaitkutė', 'karolina.vaitkute@stud.ais.lt', 17),
(12, 'Edvinas', 'Bieliauskas', 'edvinas.bieliauskas@stud.ais.lt', 18);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
