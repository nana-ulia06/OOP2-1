use LIBRARY_DB;
go
drop table Authors;

go
create table Authors (
author_id int primary key identity (1,1),
author_name nvarchar(60),
author_genre nvarchar(30)
);

insert into Authors (author_name, author_genre) values
('Рина Кент', 'Любовные романы'),
('Харпер Ли', 'Роман-бестселлер'),
('Джейн Остен', 'Роман'),
('Луиза Мэй Олкотт', 'Роман'),
('Уильям Шекспир', 'Трагедия'),
('Джоан Роулинг', 'Роман'),
('Джозеф Конрад', 'Повесть'),
('Элис Уокер', 'Роман'),
('Михаил Булгаков', 'Роман'),
('Брэм Стокер', 'Роман');

select * from Authors;

-- trigger --
go
CREATE TRIGGER trg_CheckAuthorGenre
ON Authors
AFTER INSERT
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted WHERE author_genre IS NULL OR author_genre = '')
    BEGIN
        RAISERROR('Жанр автора обязателен.', 16, 1)
        ROLLBACK TRANSACTION
    END
END

-- procedure --
go
CREATE PROCEDURE GetBooksByAuthor
    @AuthorName NVARCHAR(60)
AS
BEGIN
    SELECT * FROM Books
    WHERE book_author = @AuthorName
END