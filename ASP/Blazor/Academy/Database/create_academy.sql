-- Создание базы Academy и тестовые данные.
-- ВНИМАНИЕ: хранимая процедура sp_InsertSchedule сюда не входит - она из курса (репозиторий P_421_ASP).
-- Без неё страница выставления расписания (/lessons/create) не сработает.
SET NOCOUNT ON;
IF DB_ID(N'P_421_Academy') IS NOT NULL BEGIN ALTER DATABASE P_421_Academy SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE P_421_Academy; END
CREATE DATABASE P_421_Academy;
GO
USE P_421_Academy;
GO
CREATE TABLE Directions(direction_id TINYINT IDENTITY PRIMARY KEY, direction_name NVARCHAR(150) NOT NULL);
CREATE TABLE Groups(group_id INT IDENTITY PRIMARY KEY, group_name NCHAR(10) NOT NULL, direction TINYINT NOT NULL REFERENCES Directions, start_date DATE NULL, start_time TIME(0) NULL, learning_days TINYINT NULL);
CREATE TABLE Students(stud_id INT IDENTITY PRIMARY KEY, last_name NVARCHAR(50) NOT NULL, first_name NVARCHAR(50) NOT NULL, middle_name NVARCHAR(50) NULL, birth_date DATE NOT NULL, email NVARCHAR(50), phone NVARCHAR(50), photo VARBINARY(MAX), [group] INT NOT NULL REFERENCES Groups);
CREATE TABLE Teachers(teacher_id SMALLINT IDENTITY PRIMARY KEY, last_name NVARCHAR(50) NOT NULL, first_name NVARCHAR(50) NOT NULL, middle_name NVARCHAR(50) NULL, birth_date DATE NOT NULL, email NVARCHAR(50), phone NVARCHAR(50), photo VARBINARY(MAX), work_since DATE NOT NULL, rate SMALLMONEY NOT NULL);
CREATE TABLE Disciplines(discipline_id SMALLINT IDENTITY PRIMARY KEY, discipline_name NVARCHAR(150) NOT NULL, number_of_lessons TINYINT NOT NULL);
CREATE TABLE TeachersDisciplinesRelation(teacher SMALLINT REFERENCES Teachers, discipline SMALLINT REFERENCES Disciplines, PRIMARY KEY(teacher, discipline));
CREATE TABLE DisciplinesDirectionsRelation(direction TINYINT REFERENCES Directions, discipline SMALLINT REFERENCES Disciplines, PRIMARY KEY(direction, discipline));
CREATE TABLE DependentDisciplines(discipline SMALLINT REFERENCES Disciplines, dependent_discipline SMALLINT REFERENCES Disciplines, PRIMARY KEY(discipline, dependent_discipline));
CREATE TABLE Schedule(lesson_id BIGINT IDENTITY PRIMARY KEY, [group] INT NOT NULL REFERENCES Groups, discipline SMALLINT NOT NULL REFERENCES Disciplines, teacher SMALLINT NOT NULL REFERENCES Teachers, [date] DATE NOT NULL, [time] TIME(0) NOT NULL, spent BIT NOT NULL DEFAULT 0);
GO
INSERT Directions VALUES (N'Разработка программного обеспечения'), (N'Компьютерная графика');
INSERT Groups VALUES (N'PV_421', 1, '2026-11-02', '18:30', 1|4|16), (N'SPU_411', 1, '2026-10-01', '14:30', 2|8|32), (N'KG_401', 2, '2026-09-01', '10:00', 1|2|4|8|16);
INSERT Students VALUES (N'Иванов', N'Иван', N'Иванович', '2005-03-14', NULL, NULL, NULL, 1), (N'Петрова', N'Анна', NULL, '2004-07-02', NULL, NULL, NULL, 1), (N'Сидоров', N'Олег', NULL, '2003-01-20', NULL, NULL, NULL, 3);
INSERT Teachers VALUES (N'Ковтун', N'Олег', NULL, '1985-05-05', NULL, NULL, NULL, '2010-09-01', 1000), (N'Петров', N'Пётр', NULL, '1980-01-01', NULL, NULL, NULL, '2005-09-01', 900);
INSERT Disciplines VALUES (N'Основы C++', 4), (N'ООП C++', 3), (N'ASP.NET', 5), (N'Photoshop', 4), (N'HTML/CSS', 3);
INSERT TeachersDisciplinesRelation VALUES (1,1),(1,2),(1,3),(2,4),(2,5),(1,5);
INSERT DisciplinesDirectionsRelation VALUES (1,1),(1,2),(1,3),(1,5),(2,4),(2,5);
INSERT DependentDisciplines VALUES (1,2),(2,3),(5,3);
GO

