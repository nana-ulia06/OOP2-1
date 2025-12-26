use LIBRARY_DB;
go

create table Users (
id int primary key,
userName nvarchar(50),
userGenre nvarchar(50),
userDescription nvarchar(200));

select * from Users;