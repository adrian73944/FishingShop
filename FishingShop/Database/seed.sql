USE FishingShopDB;
GO

-- 1. PRACOWNICY (do logowania w aplikacji)
INSERT INTO Pracownicy (Imie, Nazwisko, Login, Haslo, TypPracownika) VALUES
(N'Jan', N'Kowalski', N'admin', N'admin123', N'Kierownik'),
(N'Anna', N'Nowak', N'anowak', N'kasjer123', N'Sprzedawca'),
(N'Piotr', N'Zieliński', N'pzielinski', N'magazyn123', N'Magazynier');
GO

-- 2. KLIENCI
INSERT INTO Klienci (Imie, Nazwisko, Telefon, Email, NumerKartyPZW, CzyAktywnyPZW) VALUES
(N'Marek', N'Wójcik', N'501234567', N'marek.wojcik@example.com', N'PZW-KRO-1042', 1),
(N'Tomasz', N'Kamiński', N'602345678', N'tomasz.k@example.com', N'PZW-RZE-8811', 0),
(N'Katarzyna', N'Lewandowska', N'703456789', N'kasia.l@example.com', NULL, 0);
GO

-- 3. DOSTAWCY
INSERT INTO Dostawcy (NazwaFirmy, Adres, Nip, Telefon, Email) VALUES
(N'Shimano Polska Sp. z o.o.', N'ul. Wędkarska 12, 60-101 Poznań', N'7792345678', N'618123456', N'hurt@shimano-polska.pl'),
(N'Mikado Total Fishing', N'ul. Łąkowa 44, 05-092 Łomianki', N'1181928374', N'227512233', N'zamowienia@mikado.pl');
GO

-- 4. PRODUKTY (Tabela bazowa + tabele szczegółowe TPT)

-- Wędka
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Shimano Catana FX Spinning 240M', 249.00, N'Shimano', 12, N'spinning', N'Wedka');
INSERT INTO Wedki (ProduktID, DlugoscCm, CiezarMinG, CiezarMaxG, IloscSekcji)
VALUES (SCOPE_IDENTITY(), 240, 7, 21, 2);

-- Kołowrotek
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Shimano Sahara FJ 2500', 389.00, N'Shimano', 8, N'spinning', N'Kolowrotek');
INSERT INTO Kolowrotki (ProduktID, IloscLozysk, Przelozenie, Rozmiar)
VALUES (SCOPE_IDENTITY(), 4, N'5.0:1', 2500);

-- Linka wędkarska
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Mikado Octa Braid 150m Fluo', 69.90, N'Mikado', 25, N'spinning', N'LinkaWedkarska');
INSERT INTO LinkiWedkarskie (ProduktID, WytrzymaloscKg, SrednicaMm, DlugoscM, RodzajLinki)
VALUES (SCOPE_IDENTITY(), 11, 0.14, 150, N'Plecionka');

-- Przynęta sztuczna
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Salmo Hornet 4S', 34.50, N'Salmo', 40, N'spinning', N'PrzynetaSztuczna');
INSERT INTO PrzynetySztuczne (ProduktID, RodzajPrzynety, WagaG, WymiaryCm, Kolor)
VALUES (SCOPE_IDENTITY(), N'Wobler tonący', 4.0, 4.0, N'Hot Perch');

-- Przynęta / Zanęta
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Sensas 3000 Feeder Leszcz', 24.00, N'Sensas', 30, N'feeder', N'PrzynetaZaneta');
INSERT INTO PrzynetyZanety (ProduktID, RodzajPrzynety, WagaOpakowania, Smak)
VALUES (SCOPE_IDENTITY(), N'Zanęta sypka', 1000, N'Piernik-Karmel');

-- Zestaw końcowy
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Gamakatsu LS-2210B Haczyki nr 10', 14.90, N'Gamakatsu', 50, N'spławik', N'ZestawKoncowy');
INSERT INTO ZestawyKoncowe (ProduktID, Rozmiar, WagaG, Ilosc, TypZestawu)
VALUES (SCOPE_IDENTITY(), N'10', NULL, 25, N'Haczyki');

-- Wyposażenie stanowiska
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Mikado Podbierak Składany Gumowany', 119.00, N'Mikado', 6, N'spinning', N'WyposazenieStanowiska');
INSERT INTO WyposazenieStanowiska (ProduktID, Material, Wymiary, PojemnoscLitry, TypWyposazenia)
VALUES (SCOPE_IDENTITY(), N'Aluminium / Siatka gumowana', N'60x50 cm', NULL, N'Podbierak');

-- Elektronika i sygnalizacja
INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
VALUES (N'Prologic Bat+ Sygnalizator Brań', 85.00, N'Prologic', 10, N'karpiarstwo', N'ElektronikaISygnalizacja');
INSERT INTO ElektronikaISygnalizacja (ProduktID, Zasilanie, Wodoszczelnosc, TypElektroniki)
VALUES (SCOPE_IDENTITY(), N'2x AAA', N'IP66', N'SygnalizatorBran');
GO
USE FishingShopDB;
GO

SET NOCOUNT ON;

-- =========================================================================
-- 1. ROZBUDOWA PRACOWNIKÓW (łącznie 10 rekordów)
-- =========================================================================
INSERT INTO Pracownicy (Imie, Nazwisko, Login, Haslo, TypPracownika) VALUES
(N'Michał', N'Kaczmarek', N'mkaczmarek', N'haslo123', N'Sprzedawca'),
(N'Karolina', N'Mazur', N'kmazur', N'haslo123', N'Sprzedawca'),
(N'Łukasz', N'Krawczyk', N'lkrawczyk', N'haslo123', N'Magazynier'),
(N'Magdalena', N'Piotrowska', N'mpiotrowska', N'haslo123', N'Sprzedawca'),
(N'Paweł', N'Grabowski', N'pgrabowski', N'haslo123', N'Magazynier'),
(N'Natalia', N'Pawłowska', N'npawlowska', N'haslo123', N'Sprzedawca'),
(N'Krzysztof', N'Michalski', N'kmichalski', N'haslo123', N'Kierownik');
GO

-- =========================================================================
-- 2. ROZBUDOWA DOSTAWCÓW (łącznie 10 rekordów)
-- =========================================================================
INSERT INTO Dostawcy (NazwaFirmy, Adres, Nip, Telefon, Email) VALUES
(N'Jaxon Sp. z o.o.', N'ul. Gdyńska 32, 62-004 Czerwonak', N'7771029384', N'618112233', N'biuro@jaxon.pl'),
(N'Daiwa-Cormoran Polska', N'ul. Logistyczna 8, 55-040 Kobierzyce', N'8961452369', N'713445566', N'zamowienia@daiwa.pl'),
(N'Savage Gear / Prologic PL', N'ul. Portowa 15, 81-350 Gdynia', N'5862233445', N'586677889', N'hurt@savage-gear.pl'),
(N'Dragon Design Sp. z o.o.', N'ul. Przemysłowa 19, 86-005 Białe Błota', N'5542678912', N'523819200', N'sklep@firmadragon.pl'),
(N'Robinson Europe S.A.', N'ul. Lwowska 47, 43-300 Bielsko-Biała', N'5470172839', N'338164500', N'kontakt@robinson.pl'),
(N'Konger Sp. z o.o.', N'ul. Połczyńska 115, 01-303 Warszawa', N'5222589631', N'226654321', N'hurt@konger.pl'),
(N'Salmo Sp. z o.o.', N'ul. Olsztyńska 22, 11-036 Gietrzwałd', N'7393124578', N'895123456', N'sales@salmo.com.pl'),
(N'Sensas Polska Dystrybucja', N'ul. Wrocławska 90, 63-800 Gostyń', N'6961827364', N'655721100', N'zamowienia@sensas.pl');
GO

-- =========================================================================
-- 3. GENERATOR KLIENTÓW (pętla WHILE -> łącznie 30 rekordów)
-- =========================================================================
DECLARE @k INT = 4;
WHILE @k <= 30
BEGIN
    INSERT INTO Klienci (Imie, Nazwisko, Telefon, Email, NumerKartyPZW, CzyAktywnyPZW)
    VALUES (
        CHOOSE((@k % 10) + 1, N'Adam', N'Bartosz', N'Cezary', N'Damian', N'Emil', N'Filip', N'Grzegorz', N'Hubert', N'Igor', N'Jakub'),
        CHOOSE((@k % 10) + 1, N'Szymański', N'Woźniak', N'Dąbrowski', N'Kozłowski', N'Jankowski', N'Wojciechowski', N'Kwiatkowski', N'Kaczmarczyk', N'Zając', N'Król'),
        CONCAT(N'50', RIGHT('0000000' + CAST(1000000 + @k * 137 AS VARCHAR(7)), 7)),
        CONCAT(N'klient', @k, N'@wedkarz.pl'),
        CASE WHEN @k % 2 = 0 THEN CONCAT(N'PZW-POD-', 2000 + @k) ELSE NULL END,
        CASE WHEN @k % 3 = 0 THEN 1 ELSE 0 END
    );
    SET @k += 1;
END;
GO

-- =========================================================================
-- 4. GENERATOR PRODUKTÓW W ARCHITEKTURZE TPT (po 4 sztuki każdej z 8 kategorii = 32 produkty)
-- =========================================================================
DECLARE @p INT = 1;
DECLARE @newProdId INT;

WHILE @p <= 3
BEGIN
    -- Wędka
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Dragon Moderate II Spinning ', 210 + @p * 15, N'cm'), 299.00 + @p * 35, N'Dragon', 15 + @p * 2, N'spinning', N'Wedka');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO Wedki (ProduktID, DlugoscCm, CiezarMinG, CiezarMaxG, IloscSekcji)
    VALUES (@newProdId, 210 + @p * 15, 5 + @p * 2, 18 + @p * 4, 2);

    -- Kołowrotek
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Daiwa Ninja LT ', 2000 + @p * 1000), 279.00 + @p * 40, N'Daiwa', 12 + @p, N'spinning', N'Kolowrotek');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO Kolowrotki (ProduktID, IloscLozysk, Przelozenie, Rozmiar)
    VALUES (@newProdId, 4 + @p, N'5.2:1', 2000 + @p * 1000);

    -- Linka wędkarska
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Jaxon Satori Feeder 150m 0.', 16 + @p * 2, N'mm'), 22.50 + @p * 3, N'Jaxon', 40 + @p * 5, N'feeder', N'LinkaWedkarska');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO LinkiWedkarskie (ProduktID, WytrzymaloscKg, SrednicaMm, DlugoscM, RodzajLinki)
    VALUES (@newProdId, 4 + @p * 2, 0.16 + @p * 0.02, 150, N'Zylka');

    -- Przynęta sztuczna
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Savage Gear Cannibal Shad ', 6 + @p * 2, N'cm'), 8.50 + @p * 2.50, N'Savage Gear', 80 + @p * 10, N'spinning', N'PrzynetaSztuczna');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO PrzynetySztuczne (ProduktID, RodzajPrzynety, WagaG, WymiaryCm, Kolor)
    VALUES (@newProdId, N'Ripper gumowy', 5.0 + @p * 3, 6.0 + @p * 2, CHOOSE(@p, N'Firetiger', N'Motor Oil', N'Perch'));

    -- Przynęta / Zanęta
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Lorpio Magnetic Feeder ', CHOOSE(@p, N'Karp', N'Płoć', N'Brzana')), 18.90 + @p * 2, N'Lorpio', 50 + @p * 5, N'feeder', N'PrzynetaZaneta');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO PrzynetyZanety (ProduktID, RodzajPrzynety, WagaOpakowania, Smak)
    VALUES (@newProdId, N'Zanęta gruntowa', 1000, CHOOSE(@p, N'Truskawka', N'Wanilia', N'Ser-Czosnek'));

    -- Zestaw końcowy
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Mikado Koszyk Zanętowy Method ', 20 + @p * 10, N'g'), 9.90 + @p * 1.50, N'Mikado', 60 + @p * 10, N'feeder', N'ZestawKoncowy');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO ZestawyKoncowe (ProduktID, Rozmiar, WagaG, Ilosc, TypZestawu)
    VALUES (@newProdId, N'L', 20.0 + @p * 10, 1, N'KoszykZanetowy');

    -- Wyposażenie stanowiska
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Robinson Pokrowiec Na Wędki ', 120 + @p * 15, N'cm'), 89.00 + @p * 20, N'Robinson', 10 + @p * 2, N'uniwersalne', N'WyposazenieStanowiska');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO WyposazenieStanowiska (ProduktID, Material, Wymiary, PojemnoscLitry, TypWyposazenia)
    VALUES (@newProdId, N'Cordura 600D wodoodporna', CONCAT(120 + @p * 15, N'x25 cm'), NULL, N'TorbaPokrowiec');

    -- Elektronika i sygnalizacja
    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
    VALUES (CONCAT(N'Jaxon Latarka Czołowa LED Pro ', @p * 100, N'lm'), 49.00 + @p * 15, N'Jaxon', 18 + @p * 3, N'uniwersalne', N'ElektronikaISygnalizacja');
    SET @newProdId = SCOPE_IDENTITY();
    INSERT INTO ElektronikaISygnalizacja (ProduktID, Zasilanie, Wodoszczelnosc, TypElektroniki)
    VALUES (@newProdId, N'Akumulator USB-C', N'IPX5', N'LatarkaCzolowa');

    SET @p += 1;
END;
GO

-- =========================================================================
-- 5. GENERATOR DOSTAW I POZYCJI DOSTAW (20 dostaw + 40 pozycji)
-- =========================================================================
DECLARE @d INT = 1;
DECLARE @dostawaId INT;

WHILE @d <= 20
BEGIN
    INSERT INTO Dostawy (NumerFaktury, DataDostawy, DostawcaID, PracownikID)
    VALUES (
        CONCAT(N'FV/2026/', RIGHT('000' + CAST(@d AS VARCHAR(3)), 3)),
        DATEADD(DAY, -120 + (@d * 5), SYSDATETIME()),
        ((@d - 1) % 10) + 1,
        ((@d - 1) % 10) + 1
    );
    SET @dostawaId = SCOPE_IDENTITY();

    -- 2 pozycje w każdej dostawie
    INSERT INTO PozycjeDostaw (DostawaID, ProduktID, Ilosc, CenaNetto)
    SELECT @dostawaId, ID, 10 + (@d % 15), ROUND(Cena * 0.62, 2)
    FROM Produkty WHERE ID = ((@d - 1) % 32) + 1;

    INSERT INTO PozycjeDostaw (DostawaID, ProduktID, Ilosc, CenaNetto)
    SELECT @dostawaId, ID, 5 + (@d % 10), ROUND(Cena * 0.60, 2)
    FROM Produkty WHERE ID = ((@d + 7) % 32) + 1;

    SET @d += 1;
END;
GO

-- =========================================================================
-- 6. GENERATOR ZAMÓWIEŃ I POZYCJI ZAMÓWIEŃ (120 zamówień + ~300 pozycji)
-- =========================================================================
DECLARE @z INT = 1;
DECLARE @zamId INT;
DECLARE @klientId INT;
DECLARE @rabat DECIMAL(5, 4);
DECLARE @ilePozycji INT;
DECLARE @j INT;
DECLARE @prodId INT;

WHILE @z <= 120
BEGIN
    -- Co 4. paragon jest anonimowy (KlientID = NULL), pozostałe przypisane do klientów 1..30
    IF @z % 4 = 0
    BEGIN
        SET @klientId = NULL;
        SET @rabat = 0.0000;
    END
    ELSE
    BEGIN
        SET @klientId = ((@z - 1) % 30) + 1;
        SELECT @rabat = CASE WHEN CzyAktywnyPZW = 1 THEN 0.1000 ELSE 0.0000 END
        FROM Klienci WHERE ID = @klientId;
    END

    INSERT INTO Zamowienia (NumerParagonu, DataZamowienia, KlientID, PracownikID, Rabat)
    VALUES (
        CONCAT(N'PAR/2026/', RIGHT('0000' + CAST(@z AS VARCHAR(4)), 4)),
        DATEADD(HOUR, -(@z * 14), SYSDATETIME()),
        @klientId,
        ((@z - 1) % 10) + 1,
        @rabat
    );
    SET @zamId = SCOPE_IDENTITY();

    -- Każde zamówienie ma od 2 do 3 pozycji (łącznie 300 pozycji w bazie)
    SET @ilePozycji = 2 + (@z % 2);
    SET @j = 1;

    WHILE @j <= @ilePozycji
    BEGIN
        SET @prodId = ((@z * 3 + @j * 5) % 32) + 1;

        INSERT INTO PozycjeZamowien (ZamowienieID, ProduktID, Ilosc, Cena)
        SELECT @zamId, ID, 1 + ((@z + @j) % 3), Cena
        FROM Produkty WHERE ID = @prodId;

        SET @j += 1;
    END

    SET @z += 1;
END;
GO

-- =========================================================================
-- 7. RAPORT KONTROLNY LICZEBNOŚCI TABEL (do zrzutu ekranu do dokumentacji)
-- =========================================================================
SELECT 'Klienci' AS Tabela, COUNT(*) AS LiczbaRekordow FROM Klienci
UNION ALL SELECT 'Pracownicy', COUNT(*) FROM Pracownicy
UNION ALL SELECT 'Dostawcy', COUNT(*) FROM Dostawcy
UNION ALL SELECT 'Produkty', COUNT(*) FROM Produkty
UNION ALL SELECT 'Dostawy', COUNT(*) FROM Dostawy
UNION ALL SELECT 'PozycjeDostaw', COUNT(*) FROM PozycjeDostaw
UNION ALL SELECT 'Zamowienia', COUNT(*) FROM Zamowienia
UNION ALL SELECT 'PozycjeZamowien', COUNT(*) FROM PozycjeZamowien;
GO