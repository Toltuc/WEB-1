-- Stored procedure sp_InsertSchedule
-- Called from Components/Pages/LessonPages/Create.razor:
--   SET DATEFIRST 1; EXEC sp_InsertSchedule @group_name, @discipline_name, @teacher_last_name, @start_date, @time
--
-- Creates lessons for one discipline of one group, starting at @start_date (or the next learning day),
-- on the group's learning days (Groups.learning_days bitmask: bit 0 = Mon ... bit 6 = Sun),
-- until the discipline has Disciplines.number_of_lessons lessons in the group.
-- Lessons already present for this group/discipline are counted and not duplicated.
--
-- Run after create_academy.sql, against database P_421_Academy:
--   sqlcmd -S localhost\SQLEXPRESS -E -d P_421_Academy -i Academy/Database/sp_InsertSchedule.sql

USE P_421_Academy;
GO

CREATE OR ALTER PROCEDURE sp_InsertSchedule
    @group_name         NCHAR(10),
    @discipline_name    NVARCHAR(150),
    @teacher_last_name  NVARCHAR(50),
    @start_date         DATE,
    @time               TIME(0)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET DATEFIRST 1;   -- Monday = 1, so bit (DATEPART(weekday) - 1) matches Groups.learning_days

    DECLARE @group         INT,
            @direction     TINYINT,
            @learning_days TINYINT,
            @discipline    SMALLINT,
            @total         TINYINT,
            @teacher       SMALLINT,
            @teachers      INT,
            @need          INT,
            @date          DATE,
            @day_bit       TINYINT;

    SELECT @group = group_id, @direction = direction, @learning_days = learning_days
    FROM Groups
    WHERE group_name = @group_name;
    IF @group IS NULL THROW 50001, N'Группа не найдена', 1;

    SELECT @discipline = discipline_id, @total = number_of_lessons
    FROM Disciplines
    WHERE discipline_name = @discipline_name;
    IF @discipline IS NULL THROW 50002, N'Дисциплина не найдена', 1;

    IF NOT EXISTS (SELECT 1 FROM DisciplinesDirectionsRelation
                   WHERE direction = @direction AND discipline = @discipline)
        THROW 50003, N'Дисциплина не входит в направление группы', 1;

    SELECT @teachers = COUNT(*)
    FROM Teachers t
    JOIN TeachersDisciplinesRelation r ON r.teacher = t.teacher_id
    WHERE t.last_name = @teacher_last_name AND r.discipline = @discipline;
    IF @teachers = 0 THROW 50004, N'Преподаватель не ведёт эту дисциплину', 1;
    IF @teachers > 1 THROW 50005, N'Фамилия преподавателя не уникальна', 1;

    SELECT @teacher = t.teacher_id
    FROM Teachers t
    JOIN TeachersDisciplinesRelation r ON r.teacher = t.teacher_id
    WHERE t.last_name = @teacher_last_name AND r.discipline = @discipline;

    -- Group without learning days: every day is a learning day (same rule as LearningCalendar.cs)
    IF @learning_days IS NULL OR (@learning_days & 127) = 0
        SET @learning_days = 127;

    SET @need = @total - (SELECT COUNT(*) FROM Schedule
                          WHERE [group] = @group AND discipline = @discipline);
    IF @need <= 0 THROW 50006, N'Все занятия по дисциплине уже выставлены', 1;

    SET @date = @start_date;

    BEGIN TRANSACTION;
    WHILE @need > 0
    BEGIN
        SET @day_bit = CAST(POWER(2, DATEPART(weekday, @date) - 1) AS TINYINT);
        IF (@learning_days & @day_bit) <> 0
        BEGIN
            INSERT INTO Schedule([group], discipline, teacher, [date], [time])
            VALUES (@group, @discipline, @teacher, @date, @time);
            SET @need = @need - 1;
        END
        SET @date = DATEADD(day, 1, @date);
    END
    COMMIT TRANSACTION;
END
GO
