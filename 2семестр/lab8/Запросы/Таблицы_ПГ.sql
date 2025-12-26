use LIBRARY_DB;
go

create table Books
(book_id int primary key,
book_title nvarchar(50),
book_author nvarchar(50),
book_genre nvarchar(20),
book_year int,
book_image_path nvarchar(255))
on [primary];

drop table Books;