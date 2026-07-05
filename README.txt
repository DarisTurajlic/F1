# F1 - Windows Forms Application (C# + SQL Server)

## Opis projekta
F1 je desktop aplikacija napravljena u C# koristeći Windows Forms i SQL Server bazu podataka.  
Aplikacija omogućava upravljanje podacima kroz korisnički interfejs i servisni sloj.

---

## Tehnologije
- C#
- Windows Forms
- SQL Server
- ADO.NET

---

## Struktura projekta
- **Formula1** → UI (forme i korisnički interfejs)
- **Formula1_servis** → poslovna logika i komunikacija sa bazom
- **Database** → SQL skripta baze podataka

---

## Funkcionalnosti
- Login korisnika
- Dodavanje podataka
- Izmjena podataka
- Brisanje podataka
- Prikaz podataka iz baze

---

## Baza podataka
U folderu `Database` nalazi se fajl `F1.sql` koji sadrži:
- tabele
- relacije
- stored procedure

---

## Pokretanje projekta
1. Otvoriti SQL Server Management Studio
2. Pokrenuti `Database/F1.sql` u SQL Server Management Studio (SSMS)
3. Otvoriti `F1.sln` u Visual Studio
4. Provjeriti connection string u `App.config`
5. Pokrenuti aplikaciju

---

## Screenshots
Snimci ekrana aplikacije nalaze se u folderu `Screenshots`.

### Login
![Login](Screenshots/login.png)

### Main
![Main](Screenshots/main.png)

### Bolids
![Bolids](Screenshots/bolids.png)

### View_Bolids
![View_Bolids](Screenshots/view_bolids.png)

---

## Autor
F1 projekat - studentski projekat