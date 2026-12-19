-- Isolated reference demo only. Never execute against another application database.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'AssessmentDB_ReferenceDemo' OR ISNULL(CONVERT(int,SERVERPROPERTY('IsLocalDB')),0) <> 1
    THROW 51000, 'Only the dedicated LocalDB AssessmentDB_ReferenceDemo is permitted.', 1;

IF EXISTS (SELECT 1 FROM dbo.Users) OR EXISTS (SELECT 1 FROM dbo.Subjects)
   OR EXISTS (SELECT 1 FROM dbo.AcademicTerms) OR EXISTS (SELECT 1 FROM dbo.GradingScales)
   OR EXISTS (SELECT 1 FROM dbo.Questions) OR EXISTS (SELECT 1 FROM dbo.SystemSettings)
    THROW 51001, 'Reference seed requires fresh empty application tables.', 1;
BEGIN TRY
BEGIN TRANSACTION;

-- Development-only synthetic accounts. Passwords from existing verified seeder.

DECLARE @AdminHash nvarchar(100) = N'$2a$11$.BN2rQ93zz9DR0DTwYLG.e5uz5Qek0FaP8hK2dX8pfzTyT95k5/Cy';
DECLARE @TeacherHash nvarchar(100) = N'$2a$11$LfJMoYb9T7AVEclAAICequKhQ.m9jlxQzBVF7NDhkpQEZ9b2Tty0.';
DECLARE @StudentHash nvarchar(100) = N'$2a$11$Lwidak0tDhLAFU/CC6zQWOTLUl7KpjC41xufgbhhnWPX6XqgWGl2a';
INSERT INTO dbo.GradingScales (Letter,MinPercent,MaxPercent) VALUES
('A',90,100),('B',85,89.99),('C',80,84.99),('D',75,79.99),('F',0,74.99);
INSERT INTO dbo.SystemSettings (SettingKey,SettingValue) VALUES
('PassingScore','75'),('UpperLowerFraction','0.27'),('MinResponses','30'),
('EasyCutoff','0.75'),('DifficultCutoff','0.25'),('VeryGoodD','0.40'),('GoodD','0.30'),('MarginalD','0.20');

-- Exact reference term; normalized AY text to match updated schema.
INSERT INTO dbo.AcademicTerms (Name,AcademicYear,StartDate,EndDate,IsCurrent)
VALUES ('1st Semester','2026-2027','2026-08-11','2026-12-19',1);
DECLARE @TermId int=CONVERT(int,SCOPE_IDENTITY());
DECLARE @UserId int,@QId int,@TestId int,@LiveId int;
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'carlo.reyes',@AdminHash,N'Carlo Reyes',N'Carlo',N'Reyes',NULL,'Admin',1);

INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'andrea.santos',@TeacherHash,N'Ms. Andrea Santos',N'Andrea',N'Santos',NULL,'Teacher',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Teachers (UserId,EmployeeNo,Department,Email,ContactNo)
VALUES (@UserId,N'EMP-2026-001',N'Department of Computing Education',N'a.santos@umtagum.edu.ph',N'0917-100-0001');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'paolo.bautista',@TeacherHash,N'Engr. Paolo Bautista',N'Paolo',N'Bautista',NULL,'Teacher',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Teachers (UserId,EmployeeNo,Department,Email,ContactNo)
VALUES (@UserId,N'EMP-2026-002',N'Department of Computing Education',N'p.bautista@umtagum.edu.ph',N'0917-100-0002');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'clarissa.mendoza',@TeacherHash,N'Prof. Clarissa Mendoza',N'Clarissa',N'Mendoza',NULL,'Teacher',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Teachers (UserId,EmployeeNo,Department,Email,ContactNo)
VALUES (@UserId,N'EMP-2026-003',N'Department of Computing Education',N'c.mendoza@umtagum.edu.ph',N'0917-100-0003');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'rafael.navarro',@TeacherHash,N'Mr. Rafael Navarro',N'Rafael',N'Navarro',NULL,'Teacher',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Teachers (UserId,EmployeeNo,Department,Email,ContactNo)
VALUES (@UserId,N'EMP-2026-004',N'Department of Computing Education',N'r.navarro@umtagum.edu.ph',N'0917-100-0004');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'elena.villanueva',@TeacherHash,N'Dr. Elena Villanueva',N'Elena',N'Villanueva',NULL,'Teacher',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Teachers (UserId,EmployeeNo,Department,Email,ContactNo)
VALUES (@UserId,N'EMP-2026-005',N'Department of Computing Education',N'e.villanueva@umtagum.edu.ph',N'0917-100-0005');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01401',@StudentHash,N'Kevin R. Abad',N'Kevin',N'Abad',N'R','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01401',N'Abad',N'Kevin',N'Reyes',N'R',N'k.abad@umtagum.edu.ph',N'0917-000-0001',N'Magugpo Poblacion, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01402',@StudentHash,N'Joshua C. Alcantara',N'Joshua',N'Alcantara',N'C','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01402',N'Alcantara',N'Joshua',N'Cruz',N'C',N'j.alcantara@umtagum.edu.ph',N'0917-000-0002',N'Visayan Village, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01403',@StudentHash,N'Daniel S. Aquino',N'Daniel',N'Aquino',N'S','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01403',N'Aquino',N'Daniel',N'Santos',N'S',N'd.aquino@umtagum.edu.ph',N'0917-000-0003',N'Mankilam, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01404',@StudentHash,N'Camille D. Bautista',N'Camille',N'Bautista',N'D','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01404',N'Bautista',N'Camille',N'Diaz',N'D',N'c.bautista@umtagum.edu.ph',N'0917-000-0004',N'Apokon, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01405',@StudentHash,N'Bea L. Castillo',N'Bea',N'Castillo',N'L','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01405',N'Castillo',N'Bea',N'Lopez',N'L',N'b.castillo@umtagum.edu.ph',N'0917-000-0005',N'La Filipina, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01406',@StudentHash,N'Marco G. Del Rosario',N'Marco',N'Del Rosario',N'G','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01406',N'Del Rosario',N'Marco',N'Gomez',N'G',N'm.delrosario@umtagum.edu.ph',N'0917-000-0006',N'Canocotan, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01407',@StudentHash,N'Samantha T. Delos Reyes',N'Samantha',N'Delos Reyes',N'T','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01407',N'Delos Reyes',N'Samantha',N'Torres',N'T',N's.delosreyes@umtagum.edu.ph',N'0917-000-0007',N'Cuambogan, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01408',@StudentHash,N'Gabriel M. Diaz',N'Gabriel',N'Diaz',N'M','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01408',N'Diaz',N'Gabriel',N'Mendoza',N'M',N'g.diaz@umtagum.edu.ph',N'0917-000-0008',N'San Miguel, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01409',@StudentHash,N'Angela R. Fernandez',N'Angela',N'Fernandez',N'R','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01409',N'Fernandez',N'Angela',N'Ramos',N'R',N'a.fernandez@umtagum.edu.ph',N'0917-000-0009',N'Magugpo East, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01410',@StudentHash,N'Christian N. Flores',N'Christian',N'Flores',N'N','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01410',N'Flores',N'Christian',N'Navarro',N'N',N'c.flores@umtagum.edu.ph',N'0917-000-0010',N'Magugpo West, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01411',@StudentHash,N'Patricia L. Garcia',N'Patricia',N'Garcia',N'L','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01411',N'Garcia',N'Patricia',N'Lim',N'L',N'p.garcia@umtagum.edu.ph',N'0917-000-0011',N'Magugpo North, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01412',@StudentHash,N'Rafael T. Gomez',N'Rafael',N'Gomez',N'T','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01412',N'Gomez',N'Rafael',N'Tan',N'T',N'r.gomez@umtagum.edu.ph',N'0917-000-0012',N'Magugpo South, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01413',@StudentHash,N'Sophia C. Gonzales',N'Sophia',N'Gonzales',N'C','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01413',N'Gonzales',N'Sophia',N'Castro',N'C',N's.gonzales@umtagum.edu.ph',N'0917-000-0013',N'Pagsabangan, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01414',@StudentHash,N'Justin M. Gutierrez',N'Justin',N'Gutierrez',N'M','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01414',N'Gutierrez',N'Justin',N'Morales',N'M',N'j.gutierrez@umtagum.edu.ph',N'0917-000-0014',N'Pandapan, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01415',@StudentHash,N'Nicole O. Hernandez',N'Nicole',N'Hernandez',N'O','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01415',N'Hernandez',N'Nicole',N'Ortiz',N'O',N'n.hernandez@umtagum.edu.ph',N'0917-000-0015',N'Busaon, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01416',@StudentHash,N'Miguel C. Lim',N'Miguel',N'Lim',N'C','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01416',N'Lim',N'Miguel',N'Chua',N'C',N'm.lim@umtagum.edu.ph',N'0917-000-0016',N'Liboganon, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01417',@StudentHash,N'Clarisse P. Lopez',N'Clarisse',N'Lopez',N'P','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01417',N'Lopez',N'Clarisse',N'Perez',N'P',N'c.lopez@umtagum.edu.ph',N'0917-000-0017',N'Bincungan, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01418',@StudentHash,N'Ryan R. Mendoza',N'Ryan',N'Mendoza',N'R','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01418',N'Mendoza',N'Ryan',N'Rivera',N'R',N'r.mendoza@umtagum.edu.ph',N'0917-000-0018',N'New Balamban, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01419',@StudentHash,N'Alyssa S. Morales',N'Alyssa',N'Morales',N'S','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01419',N'Morales',N'Alyssa',N'Silva',N'S',N'a.morales@umtagum.edu.ph',N'0917-000-0019',N'Nueva Fuerza, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01420',@StudentHash,N'Adrian V. Navarro',N'Adrian',N'Navarro',N'V','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01420',N'Navarro',N'Adrian',N'Vargas',N'V',N'a.navarro@umtagum.edu.ph',N'0917-000-0020',N'San Isidro, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01421',@StudentHash,N'Katrina R. Ocampo',N'Katrina',N'Ocampo',N'R','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01421',N'Ocampo',N'Katrina',N'Reyes',N'R',N'k.ocampo@umtagum.edu.ph',N'0917-000-0021',N'Carmen, Davao del Norte');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01422',@StudentHash,N'Jayson C. Ortiz',N'Jayson',N'Ortiz',N'C','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01422',N'Ortiz',N'Jayson',N'Cruz',N'C',N'j.ortiz@umtagum.edu.ph',N'0917-000-0022',N'Panabo City, Davao del Norte');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01423',@StudentHash,N'Denise S. Perez',N'Denise',N'Perez',N'S','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01423',N'Perez',N'Denise',N'Santos',N'S',N'd.perez@umtagum.edu.ph',N'0917-000-0023',N'Sto. Tomas, Davao del Norte');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01424',@StudentHash,N'Kenneth D. Ramos',N'Kenneth',N'Ramos',N'D','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01424',N'Ramos',N'Kenneth',N'Diaz',N'D',N'k.ramos@umtagum.edu.ph',N'0917-000-0024',N'Asuncion, Davao del Norte');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01425',@StudentHash,N'Bianca L. Reyes',N'Bianca',N'Reyes',N'L','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01425',N'Reyes',N'Bianca',N'Lopez',N'L',N'b.reyes@umtagum.edu.ph',N'0917-000-0025',N'New Corella, Davao del Norte');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01426',@StudentHash,N'Mark G. Rivera',N'Mark',N'Rivera',N'G','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01426',N'Rivera',N'Mark',N'Gomez',N'G',N'm.rivera@umtagum.edu.ph',N'0917-000-0026',N'Kapalong, Davao del Norte');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01427',@StudentHash,N'Hannah T. Salazar',N'Hannah',N'Salazar',N'T','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01427',N'Salazar',N'Hannah',N'Torres',N'T',N'h.salazar@umtagum.edu.ph',N'0917-000-0027',N'Mabini, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01428',@StudentHash,N'Carlo M. Santiago',N'Carlo',N'Santiago',N'M','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01428',N'Santiago',N'Carlo',N'Mendoza',N'M',N'c.santiago@umtagum.edu.ph',N'0917-000-0028',N'Maco, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01429',@StudentHash,N'Jasmine R. Santos',N'Jasmine',N'Santos',N'R','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01429',N'Santos',N'Jasmine',N'Ramos',N'R',N'j.santos@umtagum.edu.ph',N'0917-000-0029',N'Mawab, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01430',@StudentHash,N'Vincent N. Serrano',N'Vincent',N'Serrano',N'N','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01430',N'Serrano',N'Vincent',N'Navarro',N'N',N'v.serrano@umtagum.edu.ph',N'0917-000-0030',N'Nabunturan, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01431',@StudentHash,N'Andrea L. Silva',N'Andrea',N'Silva',N'L','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01431',N'Silva',N'Andrea',N'Lim',N'L',N'a.silva@umtagum.edu.ph',N'0917-000-0031',N'Montevista, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01432',@StudentHash,N'Patrick T. Soriano',N'Patrick',N'Soriano',N'T','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01432',N'Soriano',N'Patrick',N'Tan',N'T',N'p.soriano@umtagum.edu.ph',N'0917-000-0032',N'Monkayo, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01433',@StudentHash,N'Michelle C. Tan',N'Michelle',N'Tan',N'C','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01433',N'Tan',N'Michelle',N'Castro',N'C',N'm.tan@umtagum.edu.ph',N'0917-000-0033',N'Compostela, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01434',@StudentHash,N'Jerome M. Tolentino',N'Jerome',N'Tolentino',N'M','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01434',N'Tolentino',N'Jerome',N'Morales',N'M',N'j.tolentino@umtagum.edu.ph',N'0917-000-0034',N'Pantukan, Davao de Oro');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01435',@StudentHash,N'Erika O. Torres',N'Erika',N'Torres',N'O','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01435',N'Torres',N'Erika',N'Ortiz',N'O',N'e.torres@umtagum.edu.ph',N'0917-000-0035',N'Visayan Village, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01436',@StudentHash,N'Angelo C. Valdez',N'Angelo',N'Valdez',N'C','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01436',N'Valdez',N'Angelo',N'Chua',N'C',N'a.valdez@umtagum.edu.ph',N'0917-000-0036',N'Mankilam, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01437',@StudentHash,N'Kristine P. Vargas',N'Kristine',N'Vargas',N'P','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01437',N'Vargas',N'Kristine',N'Perez',N'P',N'k.vargas@umtagum.edu.ph',N'0917-000-0037',N'Apokon, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01438',@StudentHash,N'Lance R. Velasco',N'Lance',N'Velasco',N'R','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01438',N'Velasco',N'Lance',N'Rivera',N'R',N'l.velasco@umtagum.edu.ph',N'0917-000-0038',N'La Filipina, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01439',@StudentHash,N'Trisha S. Villanueva',N'Trisha',N'Villanueva',N'S','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01439',N'Villanueva',N'Trisha',N'Silva',N'S',N't.villanueva@umtagum.edu.ph',N'0917-000-0039',N'Canocotan, Tagum City');
INSERT INTO dbo.Users (Username,PasswordHash,FullName,FirstName,LastName,MiddleInitial,Role,IsActive)
VALUES (N'2026-01440',@StudentHash,N'Nathan V. Zamora',N'Nathan',N'Zamora',N'V','Student',1);
SET @UserId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Students (UserId,StudentNumber,LastName,FirstName,MiddleName,MiddleInitial,Email,ContactNo,Address)
VALUES (@UserId,N'2026-01440',N'Zamora',N'Nathan',N'Vargas',N'V',N'n.zamora@umtagum.edu.ph',N'0917-000-0040',N'Magugpo Poblacion, Tagum City');
INSERT INTO dbo.Subjects (Code,Title,Units,Description)
VALUES (N'IT 11',N'Computer Programming 1',3,N'Structured programming fundamentals, variables, operators, and problem solving.');
DECLARE @S11 int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S11,N'Variables and Data Types',N'Primitive types, constants, type casting, and memory allocation.');
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S11,N'Operators and Expressions',N'Arithmetic, relational, logical, and bitwise operators.');
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S11,N'Control Flow and Loops',N'Conditional branching (if-else, switch) and iterative loops.');
INSERT INTO dbo.Subjects (Code,Title,Units,Description)
VALUES (N'IT 12',N'Data Structures and Algorithms',3,N'Linear and non-linear data structures, recursion, sorting, and searching algorithms.');
DECLARE @S12 int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S12,N'Arrays and Linked Lists',N'Contiguous vs node-based linear storage structures.');
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S12,N'Stacks, Queues, and Trees',N'LIFO, FIFO, binary search trees, and tree traversals.');
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S12,N'Sorting and Searching',N'Time complexity, Big-O notation, binary search, and sorting algorithms.');
INSERT INTO dbo.Subjects (Code,Title,Units,Description)
VALUES (N'IT 13',N'Computer Programming 2 (C#)',3,N'Object-oriented programming, encapsulation, inheritance, polymorphism, and WinForms.');
DECLARE @S13 int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S13,N'OOP Core Principles',N'Encapsulation, inheritance, polymorphism, and abstraction in C#.');
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S13,N'Exception Handling and Collections',N'Try-catch-finally blocks, generics, Lists, and Dictionaries.');
INSERT INTO dbo.Topics (SubjectId,Name,Description) VALUES (@S13,N'WinForms and ADO.NET',N'Event-driven desktop controls, parameterized SQL queries, and data binding.');

-- Original 3 reference sections + one IT12 demo section.
INSERT INTO dbo.Sections (SubjectId,TermId,SectionName) VALUES (@S13,@TermId,'BSIT 1-A');
DECLARE @SecA int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Sections (SubjectId,TermId,SectionName) VALUES (@S13,@TermId,'BSIT 1-B');
DECLARE @SecB int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Sections (SubjectId,TermId,SectionName) VALUES (@S11,@TermId,'BSIT 1-C');
DECLARE @SecC int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.Sections (SubjectId,TermId,SectionName) VALUES (@S12,@TermId,'BSIT Demo - IT12');
DECLARE @SecD int=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.TeacherAssignments (SectionId,TeacherId)
SELECT v.SectionId,t.TeacherId
FROM (VALUES (@SecA,'andrea.santos'),(@SecB,'paolo.bautista'),
             (@SecC,'clarissa.mendoza'),(@SecD,'paolo.bautista')) v(SectionId,Username)
JOIN dbo.Users u ON u.Username=v.Username
JOIN dbo.Teachers t ON t.UserId=u.UserId;

-- Keep original IT13 cohort split. Enroll all 40 additionally in IT11 and IT12
-- for reliable pooled analysis of all 3 course question sets.
INSERT INTO dbo.SectionStudents (SectionId,StudentId)
SELECT CASE WHEN StudentNumber BETWEEN N'2026-01401' AND N'2026-01420' THEN @SecA ELSE @SecB END,StudentId
FROM dbo.Students;
INSERT INTO dbo.SectionStudents (SectionId,StudentId)
SELECT v.SectionId,st.StudentId FROM dbo.Students st CROSS JOIN (VALUES(@SecC),(@SecD)) v(SectionId);

-- Use direct SubjectId for every question. TopicId intentionally NULL.
-- The topics remain normal catalog entries; no dependency on topic selection.
DECLARE @QuestionMap TABLE (SubjectCode nvarchar(20),ItemNo int,QuestionId int PRIMARY KEY, UNIQUE(SubjectCode,ItemNo));

INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'Which C# data type is best suited for storing exact financial and monetary calculations without floating-point rounding errors?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',1,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'double',0,1),
(@QId,N'decimal',1,2),
(@QId,N'float',0,3),
(@QId,N'int',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'Which keyword is used in C# to declare a compile-time constant whose value cannot be changed after declaration?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',2,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'static',0,1),
(@QId,N'var',0,2),
(@QId,N'volatile',0,3),
(@QId,N'const',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'How many bytes of memory does a standard 32-bit signed integer (int) occupy in C#?','MultipleChoice',N'Easy',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',3,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'4 bytes',1,1),
(@QId,N'8 bytes',0,2),
(@QId,N'1 byte',0,3),
(@QId,N'2 bytes',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'What is the output of the integer division expression 9 / 2 in C#?','MultipleChoice',N'Easy',N'Apply',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',4,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'4.5',0,1),
(@QId,N'1',0,2),
(@QId,N'4',1,3),
(@QId,N'5',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'Which operator returns the remainder after dividing one integer by another?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',5,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'%',1,1),
(@QId,N'^',0,2),
(@QId,N'/',0,3),
(@QId,N'&',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'What does the conditional logical AND operator (&&) do when its left-hand operand evaluates to false?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',6,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'It throws a NullReferenceException.',0,1),
(@QId,N'It short-circuits and skips evaluating the right-hand operand.',1,2),
(@QId,N'It always evaluates both operands before returning false.',0,3),
(@QId,N'It converts both operands to integers.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'Which loop structure is guaranteed to execute its body at least once before checking the loop condition?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',7,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'for loop',0,1),
(@QId,N'do-while loop',1,2),
(@QId,N'foreach loop',0,3),
(@QId,N'while loop',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'Which jump statement immediately terminates the nearest enclosing loop and transfers control to the statement after the loop?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',8,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'break',1,1),
(@QId,N'continue',0,2),
(@QId,N'default',0,3),
(@QId,N'yield',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'How many times will the loop body execute in: for (int i = 0; i < 5; i++) { }?','MultipleChoice',N'Average',N'Apply',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',9,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'6 times',0,1),
(@QId,N'Infinite times',0,2),
(@QId,N'4 times',0,3),
(@QId,N'5 times',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S11,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'What is the difference between Convert.ToInt32(null) and int.Parse(null) in C#?','MultipleChoice',N'Difficult',N'Analyze',2,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 11',10,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Both methods return 0 without throwing any exception.',0,1),
(@QId,N'int.Parse(null) returns -1, whereas Convert.ToInt32(null) throws a FormatException.',0,2),
(@QId,N'Convert.ToInt32(null) returns 0, whereas int.Parse(null) throws an ArgumentNullException.',1,3),
(@QId,N'Both methods fail to compile when passed null.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What is the time complexity of accessing an element by index in a one-dimensional array?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',1,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'O(log n)',0,1),
(@QId,N'O(1)',1,2),
(@QId,N'O(n^2)',0,3),
(@QId,N'O(n)',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What are the valid index bounds for a C# array declared with length 10?','MultipleChoice',N'Easy',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',2,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'0 to 9',1,1),
(@QId,N'-1 to 9',0,2),
(@QId,N'0 to 10',0,3),
(@QId,N'1 to 10',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What is a primary advantage of a singly linked list over a fixed-size static array?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',3,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Automatic sorting of elements upon insertion.',0,1),
(@QId,N'Constant-time O(1) random access to any middle node by index.',0,2),
(@QId,N'Dynamic memory allocation with O(1) insertion at the head without shifting elements.',1,3),
(@QId,N'Zero extra memory overhead per stored element.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'Which ordering principle governs a Stack data structure?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',4,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'LIFO (Last-In, First-Out)',1,1),
(@QId,N'FIFO (First-In, First-Out)',0,2),
(@QId,N'Random Priority Access',0,3),
(@QId,N'Sorted Key Order',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'Which data structure is best suited for managing print jobs in the exact order they arrive?','MultipleChoice',N'Easy',N'Apply',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',5,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Binary Heap',0,1),
(@QId,N'Stack',0,2),
(@QId,N'HashSet',0,3),
(@QId,N'Queue',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'Which Binary Search Tree (BST) traversal visits nodes in ascending sorted order?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',6,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Level-order traversal',0,1),
(@QId,N'Pre-order traversal (Root, Left, Right)',0,2),
(@QId,N'Post-order traversal (Left, Right, Root)',0,3),
(@QId,N'In-order traversal (Left, Root, Right)',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What precondition must be satisfied before applying Binary Search on an array?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',7,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'The array length must be a power of two.',0,1),
(@QId,N'The array must contain no duplicate values.',0,2),
(@QId,N'The array elements must be sorted.',1,3),
(@QId,N'All array elements must be positive integers.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What is the worst-case time complexity of Binary Search on a sorted list of n elements?','MultipleChoice',N'Average',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',8,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'O(1)',0,1),
(@QId,N'O(n log n)',0,2),
(@QId,N'O(n)',0,3),
(@QId,N'O(log n)',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What is the worst-case time complexity of Bubble Sort on an unsorted array of size n?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',9,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'O(n log n)',0,1),
(@QId,N'O(n^2)',1,2),
(@QId,N'O(n)',0,3),
(@QId,N'O(log n)',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S12,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'What occurs in a recursive function if the base case is omitted or never reached?','MultipleChoice',N'Difficult',N'Analyze',2,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 12',10,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'The function returns null immediately on the second call.',0,1),
(@QId,N'The compiler automatically inserts a return statement at depth 100.',0,2),
(@QId,N'Infinite recursive calls exhaust call-stack memory and throw a StackOverflowException.',1,3),
(@QId,N'The runtime converts the recursion into a while loop.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Which OOP principle hides internal object fields behind private modifiers and exposes controlled access through public properties?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',1,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Polymorphism',0,1),
(@QId,N'Compilation',0,2),
(@QId,N'Encapsulation',1,3),
(@QId,N'Inheritance',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Which C# modifier prevents a class from being inherited by any derived class?','MultipleChoice',N'Average',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',2,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'virtual',0,1),
(@QId,N'internal',0,2),
(@QId,N'sealed',1,3),
(@QId,N'abstract',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'How do method overloading and method overriding differ in C#?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',3,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Overloading changes only the return type, while overriding changes the method name.',0,1),
(@QId,N'Overloading uses the same method name with different parameter lists; overriding redefines a base virtual/abstract method in a derived class.',1,2),
(@QId,N'There is no functional difference between overloading and overriding in C#.',0,3),
(@QId,N'Overloading requires inheritance, while overriding occurs only inside a single static class.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Which statement about an abstract class in C# is true?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',4,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'It automatically inherits from multiple base classes.',0,1),
(@QId,N'It can be instantiated directly just like a normal concrete class.',0,2),
(@QId,N'It cannot contain any fields or implemented methods.',0,3),
(@QId,N'It cannot be instantiated directly with the new keyword and may contain both abstract and concrete members.',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Which block in a C# try-catch-finally statement executes whether or not an exception is thrown?','MultipleChoice',N'Easy',N'Remember',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',5,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'throw',0,1),
(@QId,N'catch',0,2),
(@QId,N'using',0,3),
(@QId,N'finally',1,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Why is List<T> preferred over the legacy ArrayList in modern .NET Framework applications?','MultipleChoice',N'Average',N'Understand',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',6,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'ArrayList cannot be iterated using a foreach loop.',0,1),
(@QId,N'List<T> provides compile-time type safety and avoids boxing/unboxing overhead for value types.',1,2),
(@QId,N'List<T> automatically saves items to SQL Server.',0,3),
(@QId,N'ArrayList is limited to storing at most 16 items.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Which generic collection stores unique keys mapped to values for fast key-based lookup?','MultipleChoice',N'Easy',N'Apply',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',7,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Dictionary<TKey, TValue>',1,1),
(@QId,N'LinkedList<T>',0,2),
(@QId,N'Stack<T>',0,3),
(@QId,N'Queue<T>',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Why must database repositories use parameterized SqlCommand queries instead of concatenating user input strings?','MultipleChoice',N'Average',N'Apply',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',8,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'To prevent SQL injection attacks and handle data types safely.',1,1),
(@QId,N'To bypass database authentication requirements.',0,2),
(@QId,N'Because SQL Server rejects all string literals in WHERE clauses.',0,3),
(@QId,N'Because string concatenation only works with stored procedures.',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'Which ADO.NET method is appropriate when executing an INSERT, UPDATE, or DELETE command that returns no result rows?','MultipleChoice',N'Easy',N'Apply',1,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',9,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'ExecuteNonQuery()',1,1),
(@QId,N'ExecuteScalar()',0,2),
(@QId,N'FillSchema()',0,3),
(@QId,N'ExecuteReader()',0,4);
INSERT INTO dbo.Questions (SubjectId,TopicId,CreatedBy,QuestionText,QuestionType,Difficulty,CognitiveLevel,Points,IsActive)
VALUES (@S13,NULL,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'In a layered architecture (UI -> BLL -> DAL -> SQL Server), why should WinForms screens call BLL managers rather than executing SQL directly?','MultipleChoice',N'Difficult',N'Analyze',2,1);
SET @QId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @QuestionMap VALUES (N'IT 13',10,@QId);
INSERT INTO dbo.QuestionChoices (QuestionId,ChoiceText,IsCorrect,DisplayOrder) VALUES
(@QId,N'Direct SQL calls from UI forms automatically delete database backups.',0,1),
(@QId,N'It enforces separation of concerns, centralizes validation and scoring rules, and allows business logic to be unit tested independently.',1,2),
(@QId,N'WinForms controls cannot reference System.Data.SqlClient.',0,3),
(@QId,N'BLL classes run inside the SQL Server database engine.',0,4);

-- Closed mock assessments (10 items each) and one open live test.
DECLARE @MockTest TABLE (SubjectCode nvarchar(20) PRIMARY KEY,TestId int UNIQUE);
DECLARE @Now datetime2=SYSDATETIME();
DECLARE @BaseDate datetime2=CONVERT(datetime2,CONVERT(date,DATEADD(day,-7,@Now)));

INSERT INTO dbo.Tests (SubjectId,CreatedBy,Title,Description,TestType,DurationMinutes,PassingScore,Instructions,Status,UpdatedAt)
VALUES (@S11,(SELECT UserId FROM dbo.Users WHERE Username=N'clarissa.mendoza'),N'IT 11 - Reference Mock Assessment',N'Synthetic completed assessment for item analysis.', 'Exam',50,75,N'Choose the best answer for each item.','Closed',DATEADD(day,0,@BaseDate));
SET @TestId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @MockTest VALUES (N'IT 11',@TestId);
INSERT INTO dbo.TestQuestions (TestId,QuestionId,Points,DisplayOrder)
SELECT @TestId,m.QuestionId,q.Points,m.ItemNo FROM @QuestionMap m JOIN dbo.Questions q ON q.QuestionId=m.QuestionId WHERE SubjectCode=N'IT 11';
INSERT INTO dbo.TestInstances (TestId,SectionId,StartTime,EndTime,RandomizeQuestions,RandomizeChoices,ShowCorrectAnswers,AllowReview,Status)
SELECT @TestId,SectionId,DATEADD(hour,9,@BaseDate),DATEADD(minute,90,DATEADD(hour,9,@BaseDate)),0,0,1,1,'Closed'
FROM dbo.Sections WHERE SubjectId=@S11;
INSERT INTO dbo.Tests (SubjectId,CreatedBy,Title,Description,TestType,DurationMinutes,PassingScore,Instructions,Status,UpdatedAt)
VALUES (@S12,(SELECT UserId FROM dbo.Users WHERE Username=N'paolo.bautista'),N'IT 12 - Reference Mock Assessment',N'Synthetic completed assessment for item analysis.', 'Exam',50,75,N'Choose the best answer for each item.','Closed',DATEADD(day,1,@BaseDate));
SET @TestId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @MockTest VALUES (N'IT 12',@TestId);
INSERT INTO dbo.TestQuestions (TestId,QuestionId,Points,DisplayOrder)
SELECT @TestId,m.QuestionId,q.Points,m.ItemNo FROM @QuestionMap m JOIN dbo.Questions q ON q.QuestionId=m.QuestionId WHERE SubjectCode=N'IT 12';
INSERT INTO dbo.TestInstances (TestId,SectionId,StartTime,EndTime,RandomizeQuestions,RandomizeChoices,ShowCorrectAnswers,AllowReview,Status)
SELECT @TestId,SectionId,DATEADD(hour,10,@BaseDate),DATEADD(minute,90,DATEADD(hour,10,@BaseDate)),0,0,1,1,'Closed'
FROM dbo.Sections WHERE SubjectId=@S12;
INSERT INTO dbo.Tests (SubjectId,CreatedBy,Title,Description,TestType,DurationMinutes,PassingScore,Instructions,Status,UpdatedAt)
VALUES (@S13,(SELECT UserId FROM dbo.Users WHERE Username=N'andrea.santos'),N'IT 13 - Reference Mock Assessment',N'Synthetic completed assessment for item analysis.', 'Exam',50,75,N'Choose the best answer for each item.','Closed',DATEADD(day,2,@BaseDate));
SET @TestId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO @MockTest VALUES (N'IT 13',@TestId);
INSERT INTO dbo.TestQuestions (TestId,QuestionId,Points,DisplayOrder)
SELECT @TestId,m.QuestionId,q.Points,m.ItemNo FROM @QuestionMap m JOIN dbo.Questions q ON q.QuestionId=m.QuestionId WHERE SubjectCode=N'IT 13';
INSERT INTO dbo.TestInstances (TestId,SectionId,StartTime,EndTime,RandomizeQuestions,RandomizeChoices,ShowCorrectAnswers,AllowReview,Status)
SELECT @TestId,SectionId,DATEADD(hour,11,@BaseDate),DATEADD(minute,90,DATEADD(hour,11,@BaseDate)),0,0,1,1,'Closed'
FROM dbo.Sections WHERE SubjectId=@S13;

-- Reproducible synthetic response patterns, generated against SHUFFLED answer positions.
DECLARE @Mock TABLE (SubjectCode nvarchar(20), StudentNumber nvarchar(20), AnswerPattern char(10),
    DurationMinutes int, StartOffset int, PRIMARY KEY(SubjectCode,StudentNumber));
INSERT INTO @Mock VALUES
(N'IT 11',N'2026-01401','2413113143',19,9),
(N'IT 11',N'2026-01402','2414123243',41,8),
(N'IT 11',N'2026-01403','2413223143',39,0),
(N'IT 11',N'2026-01404','2413124143',26,1),
(N'IT 11',N'2026-01405','2411122141',42,3),
(N'IT 11',N'2026-01406','2211231344',19,10),
(N'IT 11',N'2026-01407','2423112131',28,5),
(N'IT 11',N'2026-01408','2413111341',29,1),
(N'IT 11',N'2026-01409','2411133141',21,0),
(N'IT 11',N'2026-01410','2111122144',40,2),
(N'IT 11',N'2026-01411','4411232122',33,2),
(N'IT 11',N'2026-01412','2411124141',25,10),
(N'IT 11',N'2026-01413','1413122141',25,6),
(N'IT 11',N'2026-01414','2412124141',31,8),
(N'IT 11',N'2026-01415','2413321442',38,10),
(N'IT 11',N'2026-01416','2413121341',30,5),
(N'IT 11',N'2026-01417','2424133431',36,6),
(N'IT 11',N'2026-01418','4143422234',22,1),
(N'IT 11',N'2026-01419','1413122342',23,4),
(N'IT 11',N'2026-01420','3413321111',37,6),
(N'IT 11',N'2026-01421','3413122142',26,4),
(N'IT 11',N'2026-01422','1333432211',39,4),
(N'IT 11',N'2026-01423','2413121143',36,4),
(N'IT 11',N'2026-01424','3123132211',31,9),
(N'IT 11',N'2026-01425','2433212314',34,4),
(N'IT 11',N'2026-01426','2413121142',35,9),
(N'IT 11',N'2026-01427','2213123234',39,8),
(N'IT 11',N'2026-01428','1441322444',37,9),
(N'IT 11',N'2026-01429','2113142243',31,10),
(N'IT 11',N'2026-01430','1423112311',35,6),
(N'IT 11',N'2026-01431','2123122331',26,3),
(N'IT 11',N'2026-01432','1413221431',40,10),
(N'IT 11',N'2026-01433','1433122231',19,1),
(N'IT 11',N'2026-01434','2411111221',40,8),
(N'IT 11',N'2026-01435','2311122141',24,6),
(N'IT 11',N'2026-01436','2413124141',24,10),
(N'IT 11',N'2026-01437','2423123142',19,2),
(N'IT 11',N'2026-01438','2413144141',36,7),
(N'IT 11',N'2026-01439','4411333421',34,3),
(N'IT 11',N'2026-01440','2421112321',40,2),
(N'IT 12',N'2026-01401','2131441421',23,8),
(N'IT 12',N'2026-01402','2131442422',28,8),
(N'IT 12',N'2026-01403','2124443441',35,5),
(N'IT 12',N'2026-01404','3113143421',22,1),
(N'IT 12',N'2026-01405','4111123134',38,4),
(N'IT 12',N'2026-01406','2131443412',37,8),
(N'IT 12',N'2026-01407','2134233331',38,8),
(N'IT 12',N'2026-01408','3111313214',19,7),
(N'IT 12',N'2026-01409','2114443132',25,0),
(N'IT 12',N'2026-01410','2131443422',21,8),
(N'IT 12',N'2026-01411','4131443143',36,9),
(N'IT 12',N'2026-01412','2322443421',26,3),
(N'IT 12',N'2026-01413','2122441423',31,2),
(N'IT 12',N'2026-01414','2134423311',38,1),
(N'IT 12',N'2026-01415','2131443423',21,0),
(N'IT 12',N'2026-01416','2133442423',20,2),
(N'IT 12',N'2026-01417','2111443222',24,2),
(N'IT 12',N'2026-01418','2133441124',37,8),
(N'IT 12',N'2026-01419','2131223322',24,2),
(N'IT 12',N'2026-01420','2132441424',41,9),
(N'IT 12',N'2026-01421','2141242312',36,5),
(N'IT 12',N'2026-01422','2131432423',20,1),
(N'IT 12',N'2026-01423','2114423241',41,1),
(N'IT 12',N'2026-01424','2132444421',40,0),
(N'IT 12',N'2026-01425','2131443423',22,2),
(N'IT 12',N'2026-01426','2131443411',27,9),
(N'IT 12',N'2026-01427','1121144144',32,10),
(N'IT 12',N'2026-01428','2131414441',38,5),
(N'IT 12',N'2026-01429','2141444221',35,10),
(N'IT 12',N'2026-01430','2131442323',31,7),
(N'IT 12',N'2026-01431','1312413112',23,4),
(N'IT 12',N'2026-01432','2112433421',36,5),
(N'IT 12',N'2026-01433','3111233211',32,2),
(N'IT 12',N'2026-01434','1121443411',22,9),
(N'IT 12',N'2026-01435','2214413144',39,1),
(N'IT 12',N'2026-01436','1411443423',19,5),
(N'IT 12',N'2026-01437','2141442421',38,6),
(N'IT 12',N'2026-01438','2111442122',21,9),
(N'IT 12',N'2026-01439','2114443232',27,9),
(N'IT 12',N'2026-01440','1111421324',22,1),
(N'IT 13',N'2026-01401','4341421441',24,5),
(N'IT 13',N'2026-01402','3322424311',22,3),
(N'IT 13',N'2026-01403','3324421111',28,6),
(N'IT 13',N'2026-01404','3324424113',34,3),
(N'IT 13',N'2026-01405','3321413113',23,7),
(N'IT 13',N'2026-01406','3311231131',31,2),
(N'IT 13',N'2026-01407','3324422111',34,4),
(N'IT 13',N'2026-01408','3121422113',23,8),
(N'IT 13',N'2026-01409','3414211424',21,8),
(N'IT 13',N'2026-01410','3324441112',34,3),
(N'IT 13',N'2026-01411','3323421314',37,9),
(N'IT 13',N'2026-01412','2213441233',30,9),
(N'IT 13',N'2026-01413','4321321213',27,8),
(N'IT 13',N'2026-01414','3234231221',37,10),
(N'IT 13',N'2026-01415','3144433221',34,3),
(N'IT 13',N'2026-01416','3314421412',29,9),
(N'IT 13',N'2026-01417','1322111124',38,5),
(N'IT 13',N'2026-01418','3122322421',42,9),
(N'IT 13',N'2026-01419','3321423211',24,2),
(N'IT 13',N'2026-01420','3314422311',18,10),
(N'IT 13',N'2026-01421','3311421211',22,3),
(N'IT 13',N'2026-01422','2341221344',30,9),
(N'IT 13',N'2026-01423','3221322113',31,8),
(N'IT 13',N'2026-01424','3324421214',40,1),
(N'IT 13',N'2026-01425','3424422112',30,2),
(N'IT 13',N'2026-01426','3124124411',37,0),
(N'IT 13',N'2026-01427','3324421114',18,10),
(N'IT 13',N'2026-01428','2313131213',30,7),
(N'IT 13',N'2026-01429','3144421113',18,10),
(N'IT 13',N'2026-01430','1311211443',24,1),
(N'IT 13',N'2026-01431','3311321321',19,1),
(N'IT 13',N'2026-01432','3324422111',23,10),
(N'IT 13',N'2026-01433','1442111141',37,1),
(N'IT 13',N'2026-01434','3324421111',33,3),
(N'IT 13',N'2026-01435','3331211421',42,10),
(N'IT 13',N'2026-01436','3324422114',22,2),
(N'IT 13',N'2026-01437','3321432233',41,7),
(N'IT 13',N'2026-01438','3314441211',25,0),
(N'IT 13',N'2026-01439','3323422114',35,9),
(N'IT 13',N'2026-01440','3414424111',27,10);

-- Resolve each simulated response to real generated IDs; use actual choice flag and
-- TestQuestions.Points. No independent fake score or hardcoded identity assumptions.
DECLARE @Resolved TABLE (InstanceId int,StudentId int,QuestionId int,ChoiceId int,
    IsCorrect bit,PointsEarned decimal(5,2),ItemPoints decimal(5,2),
    PRIMARY KEY(InstanceId,StudentId,QuestionId));
INSERT INTO @Resolved
SELECT ti.InstanceId,st.StudentId,tq.QuestionId,c.ChoiceId,c.IsCorrect,
       CASE WHEN c.IsCorrect=1 THEN tq.Points ELSE 0 END,tq.Points
FROM @Mock m JOIN @MockTest mt ON mt.SubjectCode=m.SubjectCode
JOIN dbo.Students st ON st.StudentNumber=m.StudentNumber
JOIN dbo.SectionStudents ss ON ss.StudentId=st.StudentId
JOIN dbo.TestInstances ti ON ti.TestId=mt.TestId AND ti.SectionId=ss.SectionId
JOIN dbo.TestQuestions tq ON tq.TestId=mt.TestId
JOIN dbo.QuestionChoices c ON c.QuestionId=tq.QuestionId
    AND c.DisplayOrder=CONVERT(int,SUBSTRING(m.AnswerPattern,tq.DisplayOrder,1));
IF (SELECT COUNT(*) FROM @Resolved)<>1200 THROW 51002,'Wrong number of resolved mock answers.',1;

;WITH Scores AS (
    SELECT InstanceId,StudentId,SUM(PointsEarned) RawScore,SUM(ItemPoints) TotalPoints
    FROM @Resolved GROUP BY InstanceId,StudentId
), Percentages AS (
    SELECT *,CONVERT(decimal(5,2),ROUND(100.0*RawScore/TotalPoints,2)) Percentage FROM Scores
)
INSERT INTO dbo.TestResults (InstanceId,StudentId,RawScore,TotalPoints,Percentage,LetterGrade,Passed,StartedAt,SubmittedAt)
SELECT p.InstanceId,p.StudentId,p.RawScore,p.TotalPoints,p.Percentage,
    CASE WHEN p.Percentage>=90 THEN 'A' WHEN p.Percentage>=85 THEN 'B' WHEN p.Percentage>=80 THEN 'C'
         WHEN p.Percentage>=75 THEN 'D' ELSE 'F' END,
    CASE WHEN p.Percentage>=75 THEN 1 ELSE 0 END,
    DATEADD(minute,m.StartOffset,ti.StartTime),
    DATEADD(minute,m.StartOffset+m.DurationMinutes,ti.StartTime)
FROM Percentages p JOIN dbo.TestInstances ti ON ti.InstanceId=p.InstanceId
JOIN @MockTest mt ON mt.TestId=ti.TestId
JOIN dbo.Students st ON st.StudentId=p.StudentId
JOIN @Mock m ON m.StudentNumber=st.StudentNumber AND m.SubjectCode=mt.SubjectCode;

INSERT INTO dbo.StudentAnswers (ResultId,QuestionId,ChoiceId,IsCorrect,PointsEarned)
SELECT tr.ResultId,r.QuestionId,r.ChoiceId,r.IsCorrect,r.PointsEarned
FROM @Resolved r JOIN dbo.TestResults tr ON tr.InstanceId=r.InstanceId AND tr.StudentId=r.StudentId;

-- Separate open quiz; students have NOT submitted it yet, so they can take it manually.
INSERT INTO dbo.Tests (SubjectId,CreatedBy,Title,Description,TestType,DurationMinutes,PassingScore,Instructions,Status,UpdatedAt)
VALUES (@S13,(SELECT UserId FROM dbo.Users WHERE Username='andrea.santos'),
 N'IT 13 - Live Practice Quiz',N'Unattempted assessment for end-to-end manual testing.','Quiz',15,75,
 N'Answer all five questions and submit.','Open',@Now);
SET @LiveId=CONVERT(int,SCOPE_IDENTITY());
INSERT INTO dbo.TestQuestions (TestId,QuestionId,Points,DisplayOrder)
SELECT @LiveId,m.QuestionId,q.Points,m.ItemNo
FROM @QuestionMap m JOIN dbo.Questions q ON q.QuestionId=m.QuestionId WHERE SubjectCode='IT 13' AND ItemNo<=5;
INSERT INTO dbo.TestInstances (TestId,SectionId,StartTime,EndTime,RandomizeQuestions,RandomizeChoices,ShowCorrectAnswers,AllowReview,Status)
SELECT @LiveId,v.SectionId,DATEADD(minute,-5,@Now),DATEADD(day,7,@Now),1,1,1,1,'Open'
FROM (VALUES(@SecA),(@SecB)) v(SectionId);

IF (SELECT COUNT(*) FROM dbo.Users)<>46 OR (SELECT COUNT(*) FROM dbo.Teachers)<>5
 OR (SELECT COUNT(*) FROM dbo.Students)<>40 OR (SELECT COUNT(*) FROM dbo.Subjects)<>3
 OR (SELECT COUNT(*) FROM dbo.Questions)<>30 OR (SELECT COUNT(*) FROM dbo.QuestionChoices)<>120
 OR (SELECT COUNT(*) FROM dbo.TestResults)<>120 OR (SELECT COUNT(*) FROM dbo.StudentAnswers)<>1200
 THROW 51003,'Reference counts failed. Seed rolled back.',1;
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
END CATCH;

