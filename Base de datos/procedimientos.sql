use PRYBD;
drop PROCEDURE IniciarSesion

  CREATE PROCEDURE IniciarSesion
    @usuario VARCHAR(50),
    @contrasena VARCHAR(100),
    @iniciarSesion BIT,
    @mensaje VARCHAR(100) OUTPUT,
    @rol NVARCHAR(50) OUTPUT,
    @idUsuario INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @iniciarSesion = 1
    BEGIN
        IF EXISTS (SELECT 1 FROM Candidatas WHERE Usuario = @usuario)
        BEGIN
         
            IF EXISTS (SELECT 1 FROM Candidatas WHERE Usuario = @usuario AND Contrasena = @contrasena)
            BEGIN
           
                SELECT @rol = Rol, @idUsuario = ID FROM Candidatas WHERE Usuario = @usuario;
            END
            ELSE
            BEGIN
              
                SELECT @rol = '', @mensaje = 'Contraseña incorrecta';
            END
        END
        ELSE IF EXISTS (SELECT 1 FROM Estudiante WHERE Username = @usuario)
        BEGIN
            DECLARE @estudianteEstado VARCHAR(20);
            SELECT @estudianteEstado = Estado FROM Estudiante WHERE Username = @usuario;

          
            IF @estudianteEstado = 'A'
            BEGIN
                IF EXISTS (SELECT 1 FROM Estudiante WHERE Username = @usuario AND Constrasena = @contrasena)
                BEGIN
                  
                    SELECT @rol = Perfil, @idUsuario = Matricula FROM Estudiante WHERE Username = @usuario;
                END
                ELSE
                BEGIN
                 
                    SELECT @rol = '', @mensaje = 'Contraseña incorrecta';
                END
            END
            ELSE IF @estudianteEstado = 'I'
            BEGIN
               
                SELECT @rol = '', @mensaje = 'Cuenta inactiva';
            END
        END
        ELSE IF EXISTS (SELECT 1 FROM Administrador WHERE Username = @usuario AND Constrasena = @contrasena)
        BEGIN
            
            SELECT @rol = Perfil, @idUsuario = ID FROM Administrador WHERE Username = @usuario;
        END
        ELSE
        BEGIN
            
            SELECT @rol = '', @mensaje = 'Usuario no encontrado';
        END
    END
    ELSE
    BEGIN
       
        SELECT @rol = '';
    END
END;
---



--------------ESTUDIANTE-----------
go
create PROCEDURE RegistrarEstudiante
    @Matricula INT,
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Username VARCHAR(50),
    @Contrasena VARCHAR(50),
    @Mail VARCHAR(100),
    @Perfil VARCHAR(20),
    @Estado VARCHAR(20),
    @Genero VARCHAR(50)
AS
BEGIN
    INSERT INTO Estudiante (Matricula, Nombres, Apellidos, Username, Constrasena, Mail, Perfil, Estado, Genero)
    VALUES (@Matricula, @Nombres, @Apellidos, @Username, @Contrasena, @Mail, @Perfil, @Estado, @Genero);
END;
go


go
CREATE PROCEDURE ConsultarEstudiantes
 as BEGIN
    SELECT * FROM Estudiante;
END 
go


CREATE PROCEDURE VerificarEstudiante
    @Username VARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Estudiante WHERE Username = @Username)
        SELECT 1 AS Result
    ELSE
        SELECT 0 AS Result;
END;
GO


go
drop PROCEDURE VerificarVoto
    @MatriculaEstudiante INT,
    @Existe BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM MissFotogenica WHERE MatriculaEstudiante = @MatriculaEstudiante)
    BEGIN
        SET @Existe = 1;
    END
    ELSE
    BEGIN
        SET @Existe = 0;
    END
END
go


go
CREATE PROCEDURE VerificarVotoMissFCMF
    @MatriculaEstudiante INT,
    @Existe BIT OUTPUT,
    @NombreCandidata NVARCHAR(100) OUTPUT,
    @ApellidoCandidata VARCHAR(100) OUTPUT,
    @CandidaturaCandidata NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM MissFCMF WHERE MatriculaEstudiante = @MatriculaEstudiante)
    BEGIN
        SET @Existe = 1;

        SELECT TOP 1 @NombreCandidata = c.Nombres,
                     @ApellidoCandidata = c.Apellidos,
                     @CandidaturaCandidata = c.Candidatura
        FROM MissFCMF mf
        INNER JOIN Candidatas c ON mf.CandidataID = c.ID
        WHERE mf.MatriculaEstudiante = @MatriculaEstudiante;
    END
    ELSE
    BEGIN
        SET @Existe = 0;
        SET @NombreCandidata = NULL;
        SET @ApellidoCandidata = NULL;
        SET @CandidaturaCandidata = NULL;
    END
END
go

go
CREATE PROCEDURE VerificarVotoMissFotogenia
    @MatriculaEstudiante INT,
    @Existe BIT OUTPUT,
    @NombreCandidata NVARCHAR(100) OUTPUT,
    @ApellidoCandidata VARCHAR(100) OUTPUT,
    @CandidaturaCandidata NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM MissFotogenica WHERE MatriculaEstudiante = @MatriculaEstudiante)
    BEGIN
        SET @Existe = 1;

        SELECT TOP 1 @NombreCandidata = c.Nombres,
                     @ApellidoCandidata = c.Apellidos,
                     @CandidaturaCandidata = c.Candidatura
        FROM MissFotogenica mf
        INNER JOIN Candidatas c ON mf.CandidataID = c.ID
        WHERE mf.MatriculaEstudiante = @MatriculaEstudiante;
    END
    ELSE
    BEGIN
        SET @Existe = 0;
        SET @NombreCandidata = NULL;
        SET @ApellidoCandidata = NULL;
        SET @CandidaturaCandidata = NULL;
    END
END
go


go
CREATE PROCEDURE ObtenerMatricula
    @Username VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Matricula
    FROM Estudiante
    WHERE Username = @Username;
END
go
---------------------

CREATE PROCEDURE NombresEstudiante
    @Matricula INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Nombres, Apellidos
    FROM Estudiante
    WHERE Matricula = @Matricula;
END;





------------------------
create PROCEDURE InsertarComentario
    @MatriculaEst INT,
    @CandidataID INT,
    @FotoID INT,
    @Comentario NVARCHAR(MAX)
 
AS
BEGIN
    INSERT INTO Comentarios (MatriculaEst, CandidataID, FotoID, Comentario)
    VALUES (@MatriculaEst, @CandidataID, @FotoID, @Comentario);
END;
-------------

go
CREATE PROCEDURE ConsultarComentarios
    @CandidataID INT
AS
BEGIN
    SELECT C.MatriculaEst, E.Nombres, E.Apellidos, C.CandidataID, C.FotoID, C.Comentario, C.FechaCreacion
    FROM Comentarios C
    INNER JOIN Estudiante E ON C.MatriculaEst = E.Matricula
    WHERE C.CandidataID = @CandidataID;
END
go

-------------------------

go
create PROCEDURE VotarReinaFotogenica
    @MatriculaEstudiante INT,
    @CandidataID INT
AS
BEGIN
    INSERT INTO MissFotogenica (MatriculaEstudiante, CandidataID)
    VALUES (@MatriculaEstudiante, @CandidataID);
END
go


-------
CREATE PROCEDURE VotarReinaFCMF
    @MatriculaEstudiante INT,
    @CandidataID INT
AS
BEGIN
    INSERT INTO MissFCMF (MatriculaEstudiante, CandidataID)
    VALUES (@MatriculaEstudiante, @CandidataID);
END




------fin-------------



-------------------CANDIDATA-----------

create PROCEDURE IngresarCandidata
    @Nombres NVARCHAR(100),
    @Apellidos VARCHAR(100),
    @Mail VARCHAR(100),
    @Usuario NVARCHAR(50),
    @Contrasena NVARCHAR(20),
    @Rol NVARCHAR(20)
    
AS
BEGIN
    INSERT INTO Candidatas (Nombres, Apellidos, Mail, Usuario, Contrasena, Rol )
    VALUES (@Nombres, @Apellidos, @Mail, @Usuario, @Contrasena, @Rol);
END
go
--------------------------------
go
CREATE PROCEDURE VerificarCandidata
    @Usuario NVARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Candidatas WHERE Usuario = @Usuario)
        SELECT 1 AS Result
    ELSE
        SELECT 0 AS Result;
END;
GO




---------------------
go
create PROCEDURE ConsultarCandidatas
    @candidatura NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
	    ID,
        Nombres,
        Apellidos,
        Foto,
        InformacionAcademica,
        Pasatiempos,
        Habilidades,
        Intereses,
        AspiracionesFuturas,
        Candidatura
    FROM Candidatas
    WHERE Candidatura = @candidatura;
END
go
-----------------------


 
go
CREATE PROCEDURE ConsultarGaleria
    --@albumID INT OUTPUT,
	@candidataID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, Titulo, Descripcion
    FROM Galeria
    WHERE CandidataID = @candidataID;
	
END
go


go
CREATE PROCEDURE ContarDatosEnGaleria
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CantidadDeDatos INT;

    SELECT @CantidadDeDatos = COUNT(*) FROM Galeria;

    SELECT @CantidadDeDatos AS 'CantidadDeAlbumes';
END

go
create PROCEDURE ConsultarFotos
    @albumID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ID, Foto, Titulo, Descripcion
    FROM Fotos
    WHERE AlbumID = @albumID;
END


go
CREATE PROCEDURE InsertarGaleria
    @candidataID INT,
    @titulo NVARCHAR(100),
    @descripcion NVARCHAR(MAX),
	 @confotos BIT,
	 @albumID INT OUTPUT
AS
BEGIN
    INSERT INTO Galeria (CandidataID, Titulo, Descripcion, confotos)
    VALUES (@candidataID, @titulo, @descripcion, @confotos);
    
    SET @albumID = SCOPE_IDENTITY();
END
go

go
CREATE PROCEDURE InsertarFotos
    @albid INT,
    @titu1 NVARCHAR(MAX),
    @descrip1 NVARCHAR(MAX),
    @Imagen1 VARBINARY(MAX),
    @titu2 NVARCHAR(MAX),
    @descrip2 NVARCHAR(MAX),
    @Imagen2 VARBINARY(MAX),
    @titu3 NVARCHAR(MAX),
    @descrip3 NVARCHAR(MAX),
    @Imagen3 VARBINARY(MAX),
    @titu4 NVARCHAR(MAX),
    @descrip4 NVARCHAR(MAX),
    @Imagen4 VARBINARY(MAX)
AS
BEGIN
    INSERT INTO Fotos (AlbumID, Titulo, Descripcion, Foto)
    VALUES
        (@albid, @titu1, @descrip1, @Imagen1),
        (@albid, @titu2, @descrip2, @Imagen2),
        (@albid, @titu3, @descrip3, @Imagen3),
        (@albid, @titu4, @descrip4, @Imagen4)
END;
go




go
CREATE PROCEDURE ingresaralbumlleno
    @albumID INT,
    @confotos BIT
AS
BEGIN
    UPDATE Galeria
    SET confotos = @confotos
    WHERE ID = @albumID;
END
go


GO
CREATE PROCEDURE albumlleno
    @albumID INT,
    @confotos BIT OUTPUT
AS
BEGIN
    SELECT @confotos = confotos
    FROM Galeria
    WHERE ID = @albumID;
END
go



go
CREATE PROCEDURE ConsultarAlbumID
    @candidataID INT,
    @albumID INT OUTPUT
AS
BEGIN
    SELECT @albumID = ID
    FROM Galeria
    WHERE CandidataID = @candidataID;
END
go

go
CREATE PROCEDURE ConsultarInscripcion
    @candidataID INT,
    @inscripcion BIT OUTPUT
AS
BEGIN
    SELECT @inscripcion = Inscripcion
    FROM InscripcionConcurso
    WHERE CandidataID = @candidataID;
END
go


go
CREATE PROCEDURE InsertarInscripcion
    @candidataID INT,
    @inscripcion BIT
AS
BEGIN
    INSERT INTO InscripcionConcurso (CandidataID, Inscripcion)
    VALUES (@candidataID, @inscripcion);
END
go


go
CREATE PROCEDURE ConsultarPerfilCandidata
    @candidataID INT
AS
BEGIN
    SELECT  ID, Nombres, Apellidos, Mail, Usuario, Contrasena, Foto,
	InformacionAcademica, Pasatiempos, Habilidades, Intereses, AspiracionesFuturas, Candidatura
    FROM Candidatas
    WHERE ID = @candidataID;
END
go

go
CREATE PROCEDURE InscribirCandidata
   @idCandidata INT,
    @foto VARBINARY(MAX),
    @informacionAcademica NVARCHAR(MAX),
    @pasatiempos NVARCHAR(MAX),
    @habilidades NVARCHAR(MAX),
    @intereses NVARCHAR(MAX),
    @aspiracionesFuturas NVARCHAR(MAX),
    @candidatura NVARCHAR(50)
AS
BEGIN
    UPDATE Candidatas
    SET Foto = @foto,
        InformacionAcademica = @informacionAcademica,
        Pasatiempos = @pasatiempos,
        Habilidades = @habilidades,
        Intereses = @intereses,
        AspiracionesFuturas = @aspiracionesFuturas,
        Candidatura = @candidatura
    WHERE ID = @idCandidata;
END
go

-------------

create PROCEDURE ModificarCandidata
    @CandidataID INT,
    @Nombres NVARCHAR(100),
    @Apellidos VARCHAR(100),
   
    @InformacionAcademica NVARCHAR(MAX),
    @Pasatiempos NVARCHAR(MAX),
    @Habilidades NVARCHAR(MAX),
    @Intereses NVARCHAR(MAX),
    @AspiracionesFuturas NVARCHAR(MAX)
AS
BEGIN
    UPDATE Candidatas
    SET Nombres = @Nombres,
        Apellidos = @Apellidos,
       
        InformacionAcademica = @InformacionAcademica,
        Pasatiempos = @Pasatiempos,
        Habilidades = @Habilidades,
        Intereses = @Intereses,
        AspiracionesFuturas = @AspiracionesFuturas
    WHERE ID = @CandidataID;
	
END;
----------------------------------
 create PROCEDURE CambiarfotoPerfil
   @CandidataID INT,
   @Foto VARBINARY(MAX)

AS
BEGIN
    UPDATE Candidatas
    SET 
       Foto =@Foto
        
    WHERE ID = @CandidataID;
	
END;





----------------------------------
go
create PROCEDURE CargarPortada
    @albumID INT,
    @foto VARBINARY(MAX) OUTPUT
AS
BEGIN
    SELECT @foto = Foto
    FROM (
        SELECT Foto, ROW_NUMBER() OVER (PARTITION BY AlbumID ORDER BY ID DESC) AS RowNum
        FROM Fotos
        WHERE AlbumID = @albumID
    ) AS SubQuery
    WHERE RowNum = 1;
END
go


create PROCEDURE CargarPortada
    @albumID INT,
    @foto VARBINARY(MAX) OUTPUT
AS
BEGIN
    SELECT TOP 1 @foto = Foto
    FROM Fotos
    WHERE AlbumID = @albumID AND Foto IS NOT NULL
    ORDER BY ID DESC;
END
go


go
create PROCEDURE EliminarFotos
    @AlbumID INT,
	@CandidataID INT
AS
BEGIN
    DELETE FROM Comentarios WHERE  CandidataID = @CandidataID;
    DELETE FROM Fotos WHERE AlbumID = @AlbumID;
	 DELETE FROM Galeria WHERE ID = @AlbumID;



	 
END
go

----FIN--------------




-------------ADMINISTRADOR---------
create PROCEDURE ModificarEstudianteAdm
    @matricula_id INT,
    @nombres VARCHAR(100),
    @apellidos VARCHAR(100),
    @username VARCHAR(50),
    @contrasena VARCHAR(50),
    @mail VARCHAR(100),
    @estado CHAR(1),
    @genero VARCHAR(50)
AS
BEGIN
    UPDATE Estudiante
    SET Nombres = @nombres,
        Apellidos = @apellidos,
        Username = @username,
        Constrasena = @contrasena,
        Mail = @mail,
        Estado = @estado,
        Genero = @genero
    WHERE Matricula = @matricula_id;
END;



---------------------
create PROCEDURE EliminarEstudianteAdm
    @matricula INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Estudiante WHERE Matricula = @matricula)
    BEGIN
	 DELETE FROM MissFotogenica WHERE MatriculaEstudiante = @matricula;
		  DELETE FROM MissFCMF WHERE MatriculaEstudiante = @matricula;
	DELETE FROM Comentarios WHERE MatriculaEst = @matricula;
        DELETE FROM Estudiante WHERE Matricula = @matricula;
		 
		  
    END
END;


go
create PROCEDURE ConsultarCandidatasADM
   
AS
BEGIN
    
    SELECT * FROM Candidatas
    
END
go

---------------------------------
create PROCEDURE ModificarCandidataADM
    @CandidataID INT,
    @Nombres NVARCHAR(100),
    @Apellidos VARCHAR(100),
   @Email  VARCHAR(100) ,
   @Candidatura NVARCHAR(50),
    @InformacionAcademica NVARCHAR(MAX),
    @Pasatiempos NVARCHAR(MAX),
    @Habilidades NVARCHAR(MAX),
    @Intereses NVARCHAR(MAX),
    @AspiracionesFuturas NVARCHAR(MAX)
AS
BEGIN
    UPDATE Candidatas
    SET Nombres = @Nombres,
        Apellidos = @Apellidos,
       Mail=@Email,
	   Candidatura=@Candidatura,
        InformacionAcademica = @InformacionAcademica,
        Pasatiempos = @Pasatiempos,
        Habilidades = @Habilidades,
        Intereses = @Intereses,
        AspiracionesFuturas = @AspiracionesFuturas
    WHERE ID = @CandidataID;
	
END;



----------------
go
create PROCEDURE EliminarCandidataADM
    @AlbumID INT,
	@CandidataID INT
AS
BEGIN
 
   DELETE FROM Comentarios WHERE CandidataID  = @CandidataID;
   DELETE FROM MissFotogenica WHERE CandidataID  = @CandidataID;
     DELETE FROM MissFCMF WHERE CandidataID  = @CandidataID;
    DELETE FROM Fotos WHERE AlbumID = @AlbumID;
	 DELETE FROM Galeria WHERE ID = @AlbumID;
	 DELETE FROM InscripcionConcurso WHERE   CandidataID = @CandidataID;
	 DELETE FROM Candidatas WHERE  ID = @CandidataID;


END
go





--------------votacion--------------------


go
create PROCEDURE ResultadosMissFCMF
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.Nombres, c.Apellidos, COUNT(mf.ID) AS CantidadVotos
    FROM MissFCMF mf
    INNER JOIN Candidatas c ON mf.CandidataID = c.ID
    GROUP BY c.Nombres, c.Apellidos
    ORDER BY CantidadVotos DESC;
END
go

create PROCEDURE ResultadosGeneroMissFCMF
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SUM(CASE WHEN e.Genero = 'Masculino' THEN 1 ELSE 0 END) AS VotosMasculinos,
           SUM(CASE WHEN e.Genero = 'Femenino' THEN 1 ELSE 0 END) AS VotosFemeninos
    FROM MissFCMF mf
    INNER JOIN Candidatas c ON mf.CandidataID = c.ID
    INNER JOIN Estudiante e ON mf.MatriculaEstudiante = e.Matricula;
END
go
exec ResultadosMissFCMF
exec ResultadosGeneroMissFCMF

---------------------
go

create PROCEDURE ResultadosGeneroMissFotogenia
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SUM(CASE WHEN e.Genero = 'Masculino' THEN 1 ELSE 0 END) AS VotosMasculinos,
           SUM(CASE WHEN e.Genero = 'Femenino' THEN 1 ELSE 0 END) AS VotosFemeninos
    FROM MissFotogenica mf
    INNER JOIN Candidatas c ON mf.CandidataID = c.ID
    INNER JOIN Estudiante e ON mf.MatriculaEstudiante = e.Matricula;
END
go

exec ResultadosGeneroMissFotogenia

--------------

go
create PROCEDURE ResultadosVotacionMissFotogenica
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.Nombres, c.Apellidos, COUNT(mf.ID) AS CantidadVotos,
           SUM(CASE WHEN e.Genero = 'Masculino' THEN 1 ELSE 0 END) AS VotosMasculinos,
           SUM(CASE WHEN e.Genero = 'Femenino' THEN 1 ELSE 0 END) AS VotosFemeninos
    FROM MissFotogenica mf
    INNER JOIN Candidatas c ON mf.CandidataID = c.ID
    INNER JOIN Estudiante e ON mf.MatriculaEstudiante = e.Matricula
    GROUP BY c.Nombres, c.Apellidos
    ORDER BY CantidadVotos DESC;
END
go



exec ResultadosVotacionMissFotogenica




CREATE PROCEDURE TotalVotosMissFotogenica
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 CandidataID, COUNT(*) AS VotosMissFotogenica
    FROM MissFotogenica
    GROUP BY CandidataID
    ORDER BY VotosMissFotogenica DESC;
END;




---------------------
CREATE PROCEDURE TotalVotosMissFCMF
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 CandidataID, COUNT(*) AS VotosMissFCMF
    FROM MissFCMF
    GROUP BY CandidataID
    ORDER BY VotosMissFCMF DESC;
END;


