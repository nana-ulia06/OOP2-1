use master
go

create database LIBRARY_DB on primary
(name = N'LIBRARY_DB_mdf', filename = N'D:\Университет\Курсовые\КП_ООП\LIBRARY_DB_mdf.mdf',
size = 10240Kb, maxsize = UNLIMITED, filegrowth=1024Kb),
filegroup HotelFG2
(name = N'LIBRARY_DB_ndf', filename = N'D:\Университет\Курсовые\КП_ООП\LIBRARY_DB_ndf.ndf',
size = 10240Kb, maxsize = UNLIMITED, filegrowth=1024Kb)
log on
(name = N'LIBRARY_DB_log', filename = N'D:\Университет\Курсовые\КП_ООП\LIBRARY_DB_log.ldf',
size = 10240Kb, maxsize = UNLIMITED, filegrowth=1024Kb)
go