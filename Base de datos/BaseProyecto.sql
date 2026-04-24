use PRYBD;
--CREACION DE ROLES Y PERMISOS
-- Crear el rol de administrador
/*CREATE ROLE Administrador;
GRANT SELECT, INSERT, UPDATE, DELETE ON Usuarios TO Administrador;
-- Crear el rol de estudiante
CREATE ROLE Estudiante;
GRANT SELECT ON Usuarios TO Estudiante;
GRANT SELECT ON Candidatas TO Estudiante;
GRANT SELECT ON Galeria TO Estudiante;
-- Crear el rol de gestor 
CREATE ROLE Gestor;
GRANT SELECT, UPDATE ON Usuarios TO Gestor;
GRANT SELECT, INSERT, UPDATE, DELETE ON Candidatas TO Gestor;
GRANT SELECT, INSERT, UPDATE, DELETE ON Galeria TO Gestor;
GRANT SELECT, INSERT, UPDATE, DELETE ON Fotos TO dbo;*/



CREATE TABLE Estudiante (
   Matricula INT PRIMARY KEY,
    Nombres VARCHAR(100) NOT NULL,
Apellidos VARCHAR(100) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
 Constrasena VARCHAR(50) NOT NULL,
    Mail VARCHAR(100) NOT NULL,
    Perfil VARCHAR(20) NOT NULL,
    Estado VARCHAR(20) NOT NULL,
	Genero VARCHAR(50) NULL
);
drop TABLE Estudiante

begin transaction
ALTER TABLE Estudiante
ADD Estado CHAR(1) NULL;
commit transaction;

select*from Estudiante


create TABLE Administrador (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Nombres VARCHAR(100) NOT NULL,
Apellidos VARCHAR(100) NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
 Constrasena NVARCHAR(50) NOT NULL,
    Perfil VARCHAR(20) NOT NULL
   
);

INSERT INTO Administrador (Nombres, Apellidos, Username, Constrasena, Perfil)
VALUES ('Administrador1', 'xxxxx', 'admin1', '123456', 'Administrador')
/*select*from Administrador
delete from Administrador where ID =1;*/
--tabla de candidatas
CREATE TABLE Candidatas (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Nombres NVARCHAR(100) NOT NULL,
Apellidos VARCHAR(100) NOT NULL,
    Mail VARCHAR(100) NOT NULL,
	Usuario NVARCHAR(50)  NULL Unique,
    Contrasena NVARCHAR(20)  NULL,
	
    Foto VARBINARY(MAX),
    InformacionAcademica NVARCHAR(MAX),
    Pasatiempos NVARCHAR(MAX),
    Habilidades NVARCHAR(MAX),
    Intereses NVARCHAR(MAX),
    AspiracionesFuturas NVARCHAR(MAX),
	Rol NVARCHAR(20) NOT NULL,
	 Candidatura NVARCHAR(50)  NULL
);




--------------------------
/*
select*from Candidatas
UPDATE Candidatas
SET Candidatura = 'Miss Fotogenia'
WHERE ID=1;


INSERT INTO Candidatas (Nombres, Apellidos, Mail, Usuario,Contrasena,Foto, InformacionAcademica, Pasatiempos, Habilidades, Intereses, AspiracionesFuturas, Rol)
VALUES ('Luisa', 'xx', 'correo@ejemplo.com',  'luisa','123456',null,'Información Académica', 'Pasatiempos', 'Habilidades', 'Intereses', 'Aspiraciones Futuras', 'Gestor');
*/
/*
select*from Candidatas
delete from Candidatas where ID=3;
*/


/*
begin transaction
ALTER TABLE Candidatas
ADD Rol NVARCHAR(20)  NULL;
commit transaction;


ALTER TABLE Candidatas
ADD Usuario NVARCHAR(50)  NULL Unique,
    Contrasena NVARCHAR(20)  NULL;
	ALTER TABLE Candidatas
alter column
    Contrasena NVARCHAR(30)  NULL;

	UPDATE Candidatas
SET Usuario = 'Josefina',
    Contrasena = '123456'

	UPDATE Candidatas
SET Rol = 'Gestor'
WHERE ID=1; -- Agregar una condición para especificar qué registros actualizar

begin transaction
UPDATE Candidatas
SET Rol = 'Gestor'
commit transaction;
-- Modificar columnas para que no admitan valores NULL
ALTER TABLE Candidatas
ALTER COLUMN Usuario NVARCHAR(50) NOT NULL;

    Contrasena NVARCHAR(30) NOT NULL;
	begin transaction
	ALTER TABLE Candidatas
ALTER COLUMN Perfil NVARCHAR(20) NOT NULL;
begin transaction
ALTER TABLE Candidatas
ALTER COLUMN Rol NVARCHAR(20)  NULL;
commit transaction;
commit transaction;
ALTER TABLE Candidatas
DROP COLUMN Rol;
select * from Candidatas;*/


-------inscrita
CREATE TABLE InscripcionConcurso (
    ID INT PRIMARY KEY IDENTITY(1, 1),
    CandidataID INT NOT NULL,
   Inscripcion  bit default 0,
    CONSTRAINT FK_Inscripciones_Candidatas FOREIGN KEY (CandidataID) REFERENCES Candidatas (ID)
);/*
select*from Candidatas
delete from InscripcionConcurso where  CandidataID=3;
select*from InscripcionConcurso

INSERT INTO InscripcionConcurso (CandidataID, Inscripcion)
VALUES (1, 1);*/




--Galeria de todas la imagenes vinculadas con el ID de cada candidata
CREATE TABLE Galeria (
    ID INT PRIMARY KEY IDENTITY(1, 1),
    CandidataID INT NOT NULL,
    Titulo NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(MAX),
	Confotos bit default 0
    CONSTRAINT FK_AlbumesFotos_Candidatas FOREIGN KEY (CandidataID) REFERENCES Candidatas (ID)
);
/*
select*from Galeria;
delete from Galeria where ID=12;

ALTER TABLE Galeria
ADD Confotos bit  default 0;
*/
/*
select*from Galeria;
delete from Galeria where CandidataID=1;
DBCC CHECKIDENT ('Galeria', RESEED, 1);*/
--Todas las fotos separadas
CREATE TABLE Fotos (
    ID INT PRIMARY KEY IDENTITY(1, 1),
    AlbumID INT NOT NULL,
    Titulo NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(MAX),
    Foto VARBINARY(MAX),
    CONSTRAINT FK_Fotos_AlbumesFotos FOREIGN KEY (AlbumID) REFERENCES Galeria (ID)

);
/*
SELECT ID
    FROM Galeria
    WHERE CandidataID = 1;
	select * from Fotos;
	delete from Fotos where AlbumID=12;*/
	/*
select * from Fotos;
delete from Fotos where AlbumID=3;
DBCC CHECKIDENT ('Fotos', RESEED, 1);*/
--Comentarios ligados a cada estudiante,foto,candidata

create TABLE Comentarios (
    ID INT PRIMARY KEY IDENTITY(1, 1),
    MatriculaEst INT NOT NULL,
    CandidataID INT NOT NULL,
    FotoID INT NOT NULL,
    Comentario NVARCHAR(MAX),
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Comentarios_Estudiantes FOREIGN KEY (MatriculaEst) REFERENCES Estudiante (Matricula),
    CONSTRAINT FK_Comentarios_Candidatas FOREIGN KEY (CandidataID) REFERENCES Candidatas (ID),
    CONSTRAINT FK_Comentarios_Fotos FOREIGN KEY (FotoID) REFERENCES Fotos (ID)
);
select*from Comentarios;
/*
select*from Comentarios;
select*from Candidatas
alter table Comentarios
drop  CONSTRAINT FK_Comentarios_Estudiantes
alter table Comentarios
drop  CONSTRAINT  FK_Comentarios_Candidatas 
alter table Comentarios
drop  CONSTRAINT  FK_Comentarios_Fotos  */


--Votaciones MisSFOTOGENICA
CREATE TABLE MissFotogenica (
    ID INT PRIMARY KEY IDENTITY(1, 1),
   MatriculaEstudiante INT NOT NULL,
    CandidataID INT NOT NULL,
    CONSTRAINT FK_MissFotogenica_Estudiantes FOREIGN KEY ( MatriculaEstudiante) REFERENCES Estudiante (Matricula),
    CONSTRAINT FK_MissFotogenica_Candidatas FOREIGN KEY (CandidataID) REFERENCES Candidatas (ID)
);
/*
delete from  MissFotogenica where CandidataID=1;
select*from MissFotogenica

select*from Estudiante
select*from Candidatas*/
--Votaciones MissFCMF
CREATE TABLE MissFCMF (
    ID INT PRIMARY KEY IDENTITY(1, 1),
    MatriculaEstudiante INT NOT NULL,
    CandidataID INT NOT NULL,
    CONSTRAINT FK_MissFCMF_Estudiantes FOREIGN KEY ( MatriculaEstudiante) REFERENCES Estudiante (Matricula),
    CONSTRAINT FK_MissFCMF_Candidatas FOREIGN KEY (CandidataID) REFERENCES Candidatas (ID)
);
select*from MissFCMF
select*from MissFotogenica
select*from Candidatas
select*from Estudiante
/*
select*from MissFCMF
select*from MissFotogenica


drop table MissFCMF
drop table MissFotogenica
alter table MissFCMF
drop  CONSTRAINT  FK_MissFCMF_Candidatas 
alter table MissFotogenica
drop  CONSTRAINT  FK_MissFotogenica_Candidatas
alter table MissFCMF
drop  CONSTRAINT FK_MissFCMF_Estudiantes
alter table MissFotogenica
drop  CONSTRAINT  FK_MissFotogenica_Estudiantes

*/
-- CONTAR VOTOS
SELECT CandidataID, COUNT(*) AS VotosMissFotogenica
FROM MissFotogenica
GROUP BY CandidataID;

SELECT CandidataID, COUNT(*) AS VotosMissFCMF
FROM MissFCMF
GROUP BY CandidataID;

--Ganadoras
SELECT TOP 1 CandidataID, COUNT(*) AS VotosMissFotogenica
FROM MissFotogenica
GROUP BY CandidataID
ORDER BY VotosMissFotogenica DESC;

SELECT TOP 1 CandidataID, COUNT(*) AS VotosMissFCMF
FROM MissFCMF
GROUP BY CandidataID
ORDER BY VotosMissFCMF DESC;
