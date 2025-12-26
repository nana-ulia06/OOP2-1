CREATE DATABASE LIBRARY_DB;
GO
USE LIBRARY_DB;
CREATE TABLE Books (
    book_id INT PRIMARY KEY IDENTITY(1,1),
    book_title NVARCHAR(100),
    book_author NVARCHAR(100),
    book_genre NVARCHAR(50),
    book_year INT,
    book_image_path NVARCHAR(200)
);
CREATE TABLE Authors (
    author_id INT PRIMARY KEY IDENTITY(1,1),
    author_name NVARCHAR(60),
    author_genre NVARCHAR(30)
);
CREATE TABLE NEWS (
    news_id INT PRIMARY KEY IDENTITY(1,1),
    news_title NVARCHAR(200),
    news_image_path NVARCHAR(200)
);