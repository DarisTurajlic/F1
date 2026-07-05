create database Formula1
use Formula1


create table Drzava(
DrzavaID int primary key identity(1,1),
Naziv nvarchar(20)
)
create table Staza(
StazaID int primary key identity(1,1),
Naziv nvarchar(50),
Lokacija nvarchar(50),
DuzinaStaze int,
BrojKrivina int,
RekordStaze int
)
create table Utrka(
UtrkaID int primary key identity(1,1),
Naziv nvarchar(50),
DatumOdrzavanja datetime,
DrzavaID int foreign key references Drzava(DrzavaID),
BrojKrugova int,
StazaID int foreign key references Staza(StazaID)
)
create table Natjecanje(
NatjecanjeID int primary key identity(1,1),
Naziv nvarchar(50)
)
create table Timovi(
TimID int primary key identity(1,1),
Naziv nvarchar(20),
DrzavaID int foreign key references Drzava(DrzavaID),
UtrkaID int foreign key references Utrka(UtrkaID),
NatjecanjeID int foreign key references Natjecanje(NatjecanjeID)
)
create table Vozaci(
VozacID int primary key identity(1,1),
Ime nvarchar(20),
Prezime nvarchar(20),
DatumRodjenja datetime,
DrzavaID int foreign key references Drzava(DrzavaID),
TimID int foreign key references Timovi(TimID)
)
create table Bolidi(
BolidID int primary key identity(1,1),
Naziv nvarchar(30),
GodinaProizvodnje int,
Motor nvarchar(20),
TimID int foreign key references Timovi(TimID)
)