Create Database MoviesDB

create table Movies
(
    Mid int identity(1,1) primary key,
    Moviename nvarchar(200) not null,
    DirectorName nvarchar(150) not null,
    DateofRelease date not null
);

