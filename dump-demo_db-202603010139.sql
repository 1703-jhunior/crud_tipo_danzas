-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: demo_db
-- ------------------------------------------------------
-- Server version	5.5.5-10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `danza`
--

DROP TABLE IF EXISTS `danza`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `danza` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_tipo` int(11) NOT NULL,
  `nombre` varchar(100) NOT NULL,
  `origen` varchar(100) DEFAULT NULL,
  `ritmo` varchar(100) DEFAULT NULL,
  `vestimenta` varchar(200) DEFAULT NULL,
  `descripcion` varchar(300) DEFAULT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `fk_danza_tipo` (`id_tipo`),
  CONSTRAINT `fk_danza_tipo` FOREIGN KEY (`id_tipo`) REFERENCES `danza_tipo` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `danza`
--

LOCK TABLES `danza` WRITE;
/*!40000 ALTER TABLE `danza` DISABLE KEYS */;
INSERT INTO `danza` VALUES (1,1,'Marinera','Perú','Vals','Vestido largo y pañuelo','Danza nacional del Perú',1,NULL,'2026-03-01 06:16:48',NULL),(2,1,'Huayno','Andes','Rápido','Pollera y sombrero','Danza andina tradicional',1,NULL,'2026-03-01 06:16:48',NULL),(3,3,'Ballet','Francia','Clásico','Tutú y zapatillas de punta','Danza clásica europea',1,NULL,'2026-03-01 06:16:48',NULL);
/*!40000 ALTER TABLE `danza` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `danza_tipo`
--

DROP TABLE IF EXISTS `danza_tipo`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `danza_tipo` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `codigo` varchar(20) NOT NULL,
  `descripcion` varchar(50) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `danza_tipo`
--

LOCK TABLES `danza_tipo` WRITE;
/*!40000 ALTER TABLE `danza_tipo` DISABLE KEYS */;
INSERT INTO `danza_tipo` VALUES (1,'TRA','Tradicional',1,NULL,'2026-03-01 06:16:44',NULL),(2,'MOD','Moderna',1,NULL,'2026-03-01 06:16:44',NULL),(3,'CLA','Clásica',1,NULL,'2026-03-01 06:16:44',NULL),(4,'URB','Urbana',1,NULL,'2026-03-01 06:16:44',NULL);
/*!40000 ALTER TABLE `danza_tipo` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'demo_db'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-01  1:39:35
