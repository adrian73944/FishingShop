CREATE DATABASE FishingShopDB;
GO

USE FishingShopDB;
GO

CREATE TABLE Klienci (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Imie NVARCHAR(50) NOT NULL,
    Nazwisko NVARCHAR(80) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    NumerKartyPZW NVARCHAR(30) NULL,
    CzyAktywnyPZW BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Pracownicy (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Imie NVARCHAR(50) NOT NULL,
    Nazwisko NVARCHAR(80) NOT NULL,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Haslo NVARCHAR(255) NOT NULL,
    TypPracownika NVARCHAR(30) NOT NULL
);
GO

CREATE TABLE Dostawcy (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    NazwaFirmy NVARCHAR(120) NOT NULL,
    Adres NVARCHAR(200) NOT NULL,
    Nip NVARCHAR(10) NOT NULL UNIQUE,
    Telefon NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL
);
GO

-- =========================================================================
-- 2. PRODUKTY (Architektura Table-Per-Type: 1 tabela bazowa + 8 podklas)
-- =========================================================================

CREATE TABLE Produkty (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nazwa NVARCHAR(120) NOT NULL,
    Cena DECIMAL(10, 2) NOT NULL CHECK (Cena > 0),
    Producent NVARCHAR(80) NOT NULL,
    IloscMagazynowa INT NOT NULL DEFAULT 0 CHECK (IloscMagazynowa >= 0),
    MetodaPolowu NVARCHAR(30) NOT NULL,
    TypProduktu NVARCHAR(40) NOT NULL -- np. 'Wedka', 'Kolowrotek', 'LinkaWedkarska' itp.
);
GO

CREATE TABLE Wedki (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    DlugoscCm INT NOT NULL CHECK (DlugoscCm > 0),
    CiezarMinG INT NOT NULL CHECK (CiezarMinG >= 0),
    CiezarMaxG INT NOT NULL CHECK (CiezarMaxG > 0),
    IloscSekcji INT NOT NULL CHECK (IloscSekcji > 0)
);
GO

CREATE TABLE Kolowrotki (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    IloscLozysk INT NOT NULL CHECK (IloscLozysk > 0),
    Przelozenie NVARCHAR(20) NOT NULL,
    Rozmiar INT NOT NULL CHECK (Rozmiar > 0)
);
GO

CREATE TABLE LinkiWedkarskie (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    WytrzymaloscKg INT NOT NULL CHECK (WytrzymaloscKg > 0),
    SrednicaMm FLOAT NOT NULL CHECK (SrednicaMm > 0),
    DlugoscM INT NOT NULL CHECK (DlugoscM > 0),
    RodzajLinki NVARCHAR(30) NOT NULL
);
GO

CREATE TABLE PrzynetySztuczne (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    RodzajPrzynety NVARCHAR(50) NOT NULL,
    WagaG FLOAT NOT NULL CHECK (WagaG > 0),
    WymiaryCm FLOAT NOT NULL CHECK (WymiaryCm > 0),
    Kolor NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE PrzynetyZanety (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    RodzajPrzynety NVARCHAR(50) NOT NULL,
    WagaOpakowania FLOAT NOT NULL CHECK (WagaOpakowania > 0),
    Smak NVARCHAR(60) NOT NULL
);
GO

CREATE TABLE ZestawyKoncowe (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    Rozmiar NVARCHAR(20) NULL,
    WagaG FLOAT NULL,
    Ilosc INT NOT NULL DEFAULT 1 CHECK (Ilosc > 0),
    TypZestawu NVARCHAR(30) NOT NULL
);
GO

CREATE TABLE WyposazenieStanowiska (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    Material NVARCHAR(60) NOT NULL,
    Wymiary NVARCHAR(50) NULL,
    PojemnoscLitry FLOAT NULL CHECK (PojemnoscLitry > 0),
    TypWyposazenia NVARCHAR(30) NOT NULL
);
GO

CREATE TABLE ElektronikaISygnalizacja (
    ProduktID INT PRIMARY KEY FOREIGN KEY REFERENCES Produkty(ID) ON DELETE CASCADE,
    Zasilanie NVARCHAR(60) NULL,
    Wodoszczelnosc NVARCHAR(40) NULL,
    TypElektroniki NVARCHAR(40) NOT NULL
);
GO

-- =========================================================================
-- 3. DOKUMENTY SPRZEDAŻY I PRZYJĘĆ MAGAZYNOWYCH (Relacje M:N)
-- =========================================================================

CREATE TABLE Zamowienia (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    NumerParagonu NVARCHAR(40) NOT NULL UNIQUE,
    DataZamowienia DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    KlientID INT NULL FOREIGN KEY REFERENCES Klienci(ID),
    PracownikID INT NOT NULL FOREIGN KEY REFERENCES Pracownicy(ID),
    Rabat DECIMAL(5, 4) NOT NULL DEFAULT 0 CHECK (Rabat >= 0 AND Rabat <= 1)
);
GO

CREATE TABLE PozycjeZamowien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    ZamowienieID INT NOT NULL FOREIGN KEY REFERENCES Zamowienia(ID) ON DELETE CASCADE,
    ProduktID INT NOT NULL FOREIGN KEY REFERENCES Produkty(ID),
    Ilosc INT NOT NULL CHECK (Ilosc > 0),
    Cena DECIMAL(10, 2) NOT NULL CHECK (Cena > 0)
);
GO

CREATE TABLE Dostawy (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    NumerFaktury NVARCHAR(50) NOT NULL UNIQUE,
    DataDostawy DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    DostawcaID INT NOT NULL FOREIGN KEY REFERENCES Dostawcy(ID),
    PracownikID INT NOT NULL FOREIGN KEY REFERENCES Pracownicy(ID)
);
GO

CREATE TABLE PozycjeDostaw (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    DostawaID INT NOT NULL FOREIGN KEY REFERENCES Dostawy(ID) ON DELETE CASCADE,
    ProduktID INT NOT NULL FOREIGN KEY REFERENCES Produkty(ID),
    Ilosc INT NOT NULL CHECK (Ilosc > 0),
    CenaNetto DECIMAL(10, 2) NOT NULL CHECK (CenaNetto > 0)
);
GO