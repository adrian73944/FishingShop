using FishingShop.Models;
using System;
using System.Collections.Generic;
using System.Text;
using FishingShop.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FishingShop.Repositories
{
    public class ProduktRepository
    {
        public List<ProduktWedkarski> PobierzWszystkie()
        {
            const string sql = @"
                SELECT p.ID, p.Nazwa, p.Cena, p.Producent, p.IloscMagazynowa, p.MetodaPolowu, p.TypProduktu,
                    w.DlugoscCm, w.IloscSekcji, w.CiezarMinG, w.CiezarMaxG,
                    k.Rozmiar AS RozmiarKolowrotka, k.IloscLozysk, k.Przelozenie,
                    l.RodzajLinki, l.DlugoscM, l.WytrzymaloscKg, l.SrednicaMm,
                    z.TypZestawu, z.Rozmiar AS RozmiarZestawy, z.Ilosc, z.WagaG AS WagaZestawy,
                    ps.RodzajPrzynety AS RodzajPrzynetySztucznej, ps.Kolor, ps.WagaG AS WagaPrzynety, ps.WymiaryCm,
                    pz.RodzajPrzynety AS RodzajPrzynetyZanety, pz.Smak, pz.WagaOpakowania,
                    ws.TypWyposazenia, ws.Wymiary, ws.Material, ws.PojemnoscLitry,
                    e.TypElektroniki, e.Wodoszczelnosc, e.Zasilanie
                FROM Produkty p
                    LEFT JOIN Wedki w ON w.ProduktID = p.ID
                    LEFT JOIN Kolowrotki k ON k.ProduktID = p.ID
                    LEFT JOIN LinkiWedkarskie l ON l.ProduktID = p.ID
                    LEFT JOIN ZestawyKoncowe z ON z.ProduktID = p.ID
                    LEFT JOIN PrzynetySztuczne ps ON ps.ProduktID = p.ID
                    LEFT JOIN PrzynetyZanety pz ON pz.ProduktID = p.ID
                    LEFT JOIN WyposazenieStanowiska ws ON ws.ProduktID = p.ID
                    LEFT JOIN ElektronikaISygnalizacja e ON e.ProduktID = p.ID;";

            var produkty = new List<ProduktWedkarski>();
            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var id = reader.GetInt32(reader.GetOrdinal("ID"));
                var nazwa = reader.GetString(reader.GetOrdinal("Nazwa"));
                var cena = reader.GetDecimal(reader.GetOrdinal("Cena"));
                var producent = reader.GetString(reader.GetOrdinal("Producent"));
                var iloscMagazynowa = reader.GetInt32(reader.GetOrdinal("IloscMagazynowa"));
                var metodaPolowu = Enum.Parse<TypPolowu>(reader.GetString(reader.GetOrdinal("MetodaPolowu")), ignoreCase: true);
                var typProduktu = reader.GetString(reader.GetOrdinal("TypProduktu"));

                switch (typProduktu)
                {
                    case "Wedka":
                        var dlugoscCm = reader.GetInt32(reader.GetOrdinal("DlugoscCm"));
                        var iloscSekcji = reader.GetInt32(reader.GetOrdinal("IloscSekcji"));
                        var ciezarMinG = reader.GetInt32(reader.GetOrdinal("CiezarMinG"));
                        var ciezarMaxG = reader.GetInt32(reader.GetOrdinal("CiezarMaxG"));
                        produkty.Add(new Wedka(id, nazwa, cena, producent, iloscMagazynowa, dlugoscCm, ciezarMinG, ciezarMaxG, iloscSekcji, metodaPolowu));
                        break;

                    case "Kolowrotek":
                        var rozmiarKolowrotka = reader.GetInt32(reader.GetOrdinal("RozmiarKolowrotka"));
                        var iloscLozysk = reader.GetInt32(reader.GetOrdinal("IloscLozysk"));
                        var przelozenie = reader.GetString(reader.GetOrdinal("Przelozenie"));
                        produkty.Add(new Kolowrotek(id, nazwa, cena, producent, iloscMagazynowa, iloscLozysk, przelozenie, rozmiarKolowrotka, metodaPolowu));
                        break;

                    case "LinkaWedkarska":
                        var rodzajLinki = Enum.Parse<TypLinki>(reader.GetString(reader.GetOrdinal("RodzajLinki")), ignoreCase: true);
                        var dlugoscM = reader.GetInt32(reader.GetOrdinal("DlugoscM"));
                        var wytrzymaloscKg = reader.GetInt32(reader.GetOrdinal("WytrzymaloscKg"));
                        var srednicaMm = reader.GetDouble(reader.GetOrdinal("SrednicaMm"));
                        produkty.Add(new LinkaWedkarska(id, nazwa, cena, producent, iloscMagazynowa, wytrzymaloscKg, srednicaMm, dlugoscM, rodzajLinki, metodaPolowu));
                        break;

                    case "ZestawKoncowy":
                        var typZestawKoncowy = Enum.Parse<ZestawKoncowyTyp>(reader.GetString(reader.GetOrdinal("TypZestawu")), ignoreCase: true);
                        var idxRozmiarZ = reader.GetOrdinal("RozmiarZestawy");
                        var rozmiarZestawy = reader.IsDBNull(idxRozmiarZ) ? string.Empty : reader.GetString(idxRozmiarZ);
                        var ilosc = reader.GetInt32(reader.GetOrdinal("Ilosc"));
                        var idxWagaZ = reader.GetOrdinal("WagaZestawy");
                        var wagaZestawy = reader.IsDBNull(idxWagaZ) ? 0.0 : reader.GetDouble(idxWagaZ);
                        produkty.Add(new ZestawKoncowy(id, nazwa, cena, producent, iloscMagazynowa, typZestawKoncowy, metodaPolowu, ilosc, rozmiarZestawy, wagaZestawy));
                        break;

                    case "PrzynetaSztuczna":
                        var rodzajPrzynetySztucznej = reader.GetString(reader.GetOrdinal("RodzajPrzynetySztucznej"));
                        var kolor = reader.GetString(reader.GetOrdinal("Kolor"));
                        var wagaPrzynetySztucznej = reader.GetDouble(reader.GetOrdinal("WagaPrzynety"));
                        var idxWymiaryCm = reader.GetOrdinal("WymiaryCm");
                        var wymiaryCm = reader.IsDBNull(idxWymiaryCm) ? 0.0 : reader.GetDouble(idxWymiaryCm);
                        produkty.Add(new PrzynetaSztuczna(id, nazwa, cena, producent, iloscMagazynowa, rodzajPrzynetySztucznej, wagaPrzynetySztucznej, wymiaryCm, kolor, metodaPolowu));
                        break;

                    case "PrzynetaZaneta":
                        var rodzajPrzynetyZanety = reader.GetString(reader.GetOrdinal("RodzajPrzynetyZanety"));
                        var smak = reader.GetString(reader.GetOrdinal("Smak"));
                        var idxWagaOp = reader.GetOrdinal("WagaOpakowania");
                        var wagaOpakowania = reader.IsDBNull(idxWagaOp) ? 0.0 : reader.GetDouble(idxWagaOp);
                        produkty.Add(new PrzynetaZaneta(id, nazwa, cena, producent, iloscMagazynowa, rodzajPrzynetyZanety, wagaOpakowania, smak, metodaPolowu));
                        break;

                    case "WyposazenieStanowiska":
                        var typWyposazeniaStanowiska = Enum.Parse<TypWyposazenia>(reader.GetString(reader.GetOrdinal("TypWyposazenia")), ignoreCase: true);
                        var idxWymiary = reader.GetOrdinal("Wymiary");
                        var wymiary = reader.IsDBNull(idxWymiary) ? string.Empty : reader.GetString(idxWymiary);
                        var material = reader.GetString(reader.GetOrdinal("Material"));
                        var idxPoj = reader.GetOrdinal("PojemnoscLitry");
                        double? pojemnoscLitry = reader.IsDBNull(idxPoj) ? null : reader.GetDouble(idxPoj);
                        produkty.Add(new WyposazenieStanowiska(id, nazwa, cena, producent, iloscMagazynowa, material, typWyposazeniaStanowiska, metodaPolowu, wymiary, pojemnoscLitry));
                        break;

                    case "ElektronikaISygnalizacja":
                        var typElektroniki = Enum.Parse<TypElektroniki>(reader.GetString(reader.GetOrdinal("TypElektroniki")), ignoreCase: true);
                        var idxWodo = reader.GetOrdinal("Wodoszczelnosc");
                        var wodoszczelnosc = reader.IsDBNull(idxWodo) ? string.Empty : reader.GetString(idxWodo);
                        var zasilanie = reader.GetString(reader.GetOrdinal("Zasilanie"));
                        produkty.Add(new ElektronikaISygnalizacja(id, nazwa, cena, producent, iloscMagazynowa, typElektroniki, metodaPolowu, zasilanie, wodoszczelnosc));
                        break;
                }
            }

            return produkty;
        }

        public int Dodaj(ProduktWedkarski produkt)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string sqlBase = @"
                    INSERT INTO Produkty (Nazwa, Cena, Producent, IloscMagazynowa, MetodaPolowu, TypProduktu)
                    OUTPUT INSERTED.ID
                    VALUES (@Nazwa, @Cena, @Producent, @IloscMagazynowa, @MetodaPolowu, @TypProduktu);";

                int noweId;
                using (var cmdBase = new SqlCommand(sqlBase, connection, transaction))
                {
                    cmdBase.Parameters.AddWithValue("@Nazwa", produkt.Nazwa);
                    cmdBase.Parameters.AddWithValue("@Cena", produkt.Cena);
                    cmdBase.Parameters.AddWithValue("@Producent", produkt.Producent);
                    cmdBase.Parameters.AddWithValue("@IloscMagazynowa", produkt.IloscMagazynowa);
                    cmdBase.Parameters.AddWithValue("@MetodaPolowu", produkt.MetodaPolowu.ToString());
                    cmdBase.Parameters.AddWithValue("@TypProduktu", produkt.GetType().Name);

                    noweId = (int)cmdBase.ExecuteScalar()!;
                }

                switch (produkt)
                {
                    case Wedka w:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Wedki (ProduktID, DlugoscCm, CiezarMinG, CiezarMaxG, IloscSekcji)
                            VALUES (@ProduktID, @DlugoscCm, @CiezarMinG, @CiezarMaxG, @IloscSekcji);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@DlugoscCm", w.DlugoscCm);
                            cmd.Parameters.AddWithValue("@CiezarMinG", w.CiezarMinG);
                            cmd.Parameters.AddWithValue("@CiezarMaxG", w.CiezarMaxG);
                            cmd.Parameters.AddWithValue("@IloscSekcji", w.IloscSekcji);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case Kolowrotek k:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Kolowrotki (ProduktID, Rozmiar, IloscLozysk, Przelozenie)
                            VALUES (@ProduktID, @Rozmiar, @IloscLozysk, @Przelozenie);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@Rozmiar", k.Rozmiar);
                            cmd.Parameters.AddWithValue("@IloscLozysk", k.IloscLozysk);
                            cmd.Parameters.AddWithValue("@Przelozenie", k.Przelozenie);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case LinkaWedkarska l:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO LinkiWedkarskie (ProduktID, RodzajLinki, DlugoscM, WytrzymaloscKg, SrednicaMm)
                            VALUES (@ProduktID, @RodzajLinki, @DlugoscM, @WytrzymaloscKg, @SrednicaMm);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@RodzajLinki", l.RodzajLinki.ToString());
                            cmd.Parameters.AddWithValue("@DlugoscM", l.DlugoscM);
                            cmd.Parameters.AddWithValue("@WytrzymaloscKg", l.WytrzymaloscKg);
                            cmd.Parameters.AddWithValue("@SrednicaMm", l.SrednicaMm);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case ZestawKoncowy z:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO ZestawyKoncowe (ProduktID, TypZestawu, Rozmiar, Ilosc, WagaG)
                            VALUES (@ProduktID, @TypZestawu, @Rozmiar, @Ilosc, @WagaG);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@TypZestawu", z.TypZestawu.ToString());
                            cmd.Parameters.AddWithValue("@Rozmiar", string.IsNullOrWhiteSpace(z.Rozmiar) ? DBNull.Value : (object)z.Rozmiar);
                            cmd.Parameters.AddWithValue("@Ilosc", z.Ilosc);
                            cmd.Parameters.AddWithValue("@WagaG", z.WagaG <= 0 ? DBNull.Value : (object)z.WagaG);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case PrzynetaSztuczna ps:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO PrzynetySztuczne (ProduktID, RodzajPrzynety, Kolor, WagaG, WymiaryCm)
                            VALUES (@ProduktID, @RodzajPrzynety, @Kolor, @WagaG, @WymiaryCm);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@RodzajPrzynety", ps.RodzajPrzynety);
                            cmd.Parameters.AddWithValue("@Kolor", ps.Kolor);
                            cmd.Parameters.AddWithValue("@WagaG", ps.WagaG);
                            cmd.Parameters.AddWithValue("@WymiaryCm", ps.WymiaryCm <= 0 ? DBNull.Value : (object)ps.WymiaryCm);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case PrzynetaZaneta pz:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO PrzynetyZanety (ProduktID, RodzajPrzynety, Smak, WagaOpakowania)
                            VALUES (@ProduktID, @RodzajPrzynety, @Smak, @WagaOpakowania);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@RodzajPrzynety", pz.RodzajPrzynety);
                            cmd.Parameters.AddWithValue("@Smak", pz.Smak);
                            cmd.Parameters.AddWithValue("@WagaOpakowania", pz.WagaOpakowania <= 0 ? DBNull.Value : (object)pz.WagaOpakowania);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case WyposazenieStanowiska ws:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO WyposazenieStanowiska (ProduktID, TypWyposazenia, Material, Wymiary, PojemnoscLitry)
                            VALUES (@ProduktID, @TypWyposazenia, @Material, @Wymiary, @PojemnoscLitry);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@TypWyposazenia", ws.TypWyposazenia.ToString());
                            cmd.Parameters.AddWithValue("@Material", ws.Material);
                            cmd.Parameters.AddWithValue("@Wymiary", string.IsNullOrWhiteSpace(ws.Wymiary) ? DBNull.Value : (object)ws.Wymiary);
                            cmd.Parameters.AddWithValue("@PojemnoscLitry", ws.PojemnoscLitry <= 0 ? DBNull.Value : (object)ws.PojemnoscLitry);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case ElektronikaISygnalizacja e:
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO ElektronikaISygnalizacja (ProduktID, TypElektroniki, Zasilanie, Wodoszczelnosc)
                            VALUES (@ProduktID, @TypElektroniki, @Zasilanie, @Wodoszczelnosc);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", noweId);
                            cmd.Parameters.AddWithValue("@TypElektroniki", e.TypElektroniki.ToString());
                            cmd.Parameters.AddWithValue("@Zasilanie", e.Zasilanie);
                            cmd.Parameters.AddWithValue("@Wodoszczelnosc", string.IsNullOrWhiteSpace(e.Wodoszczelnosc) ? DBNull.Value : (object)e.Wodoszczelnosc);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    default:
                        throw new NotSupportedException($"Nieobsługiwany typ produktu: {produkt.GetType().Name}");
                }

                transaction.Commit();
                produkt.ID = noweId;
                return noweId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Aktualizuj(ProduktWedkarski produkt)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string sqlBase = @"
                    UPDATE Produkty
                    SET Nazwa = @Nazwa,
                        Cena = @Cena,
                        Producent = @Producent,
                        IloscMagazynowa = @IloscMagazynowa,
                        MetodaPolowu = @MetodaPolowu
                    WHERE ID = @ID;";

                using (var cmdBase = new SqlCommand(sqlBase, connection, transaction))
                {
                    cmdBase.Parameters.AddWithValue("@ID", produkt.ID);
                    cmdBase.Parameters.AddWithValue("@Nazwa", produkt.Nazwa);
                    cmdBase.Parameters.AddWithValue("@Cena", produkt.Cena);
                    cmdBase.Parameters.AddWithValue("@Producent", produkt.Producent);
                    cmdBase.Parameters.AddWithValue("@IloscMagazynowa", produkt.IloscMagazynowa);
                    cmdBase.Parameters.AddWithValue("@MetodaPolowu", produkt.MetodaPolowu.ToString());
                    cmdBase.ExecuteNonQuery();
                }

                switch (produkt)
                {
                    case Wedka w:
                        using (var cmd = new SqlCommand(@"
                            UPDATE Wedki
                            SET DlugoscCm = @DlugoscCm, CiezarMinG = @CiezarMinG, CiezarMaxG = @CiezarMaxG, IloscSekcji = @IloscSekcji
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", w.ID);
                            cmd.Parameters.AddWithValue("@DlugoscCm", w.DlugoscCm);
                            cmd.Parameters.AddWithValue("@CiezarMinG", w.CiezarMinG);
                            cmd.Parameters.AddWithValue("@CiezarMaxG", w.CiezarMaxG);
                            cmd.Parameters.AddWithValue("@IloscSekcji", w.IloscSekcji);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case Kolowrotek k:
                        using (var cmd = new SqlCommand(@"
                            UPDATE Kolowrotki
                            SET Rozmiar = @Rozmiar, IloscLozysk = @IloscLozysk, Przelozenie = @Przelozenie
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", k.ID);
                            cmd.Parameters.AddWithValue("@Rozmiar", k.Rozmiar);
                            cmd.Parameters.AddWithValue("@IloscLozysk", k.IloscLozysk);
                            cmd.Parameters.AddWithValue("@Przelozenie", k.Przelozenie);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case LinkaWedkarska l:
                        using (var cmd = new SqlCommand(@"
                            UPDATE LinkiWedkarskie
                            SET RodzajLinki = @RodzajLinki, DlugoscM = @DlugoscM, WytrzymaloscKg = @WytrzymaloscKg, SrednicaMm = @SrednicaMm
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", l.ID);
                            cmd.Parameters.AddWithValue("@RodzajLinki", l.RodzajLinki.ToString());
                            cmd.Parameters.AddWithValue("@DlugoscM", l.DlugoscM);
                            cmd.Parameters.AddWithValue("@WytrzymaloscKg", l.WytrzymaloscKg);
                            cmd.Parameters.AddWithValue("@SrednicaMm", l.SrednicaMm);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case ZestawKoncowy z:
                        using (var cmd = new SqlCommand(@"
                            UPDATE ZestawyKoncowe
                            SET TypZestawu = @TypZestawu, Rozmiar = @Rozmiar, Ilosc = @Ilosc, WagaG = @WagaG
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", z.ID);
                            cmd.Parameters.AddWithValue("@TypZestawu", z.TypZestawu.ToString());
                            cmd.Parameters.AddWithValue("@Rozmiar", string.IsNullOrWhiteSpace(z.Rozmiar) ? DBNull.Value : (object)z.Rozmiar);
                            cmd.Parameters.AddWithValue("@Ilosc", z.Ilosc);
                            cmd.Parameters.AddWithValue("@WagaG", z.WagaG <= 0 ? DBNull.Value : (object)z.WagaG);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case PrzynetaSztuczna ps:
                        using (var cmd = new SqlCommand(@"
                            UPDATE PrzynetySztuczne
                            SET RodzajPrzynety = @RodzajPrzynety, Kolor = @Kolor, WagaG = @WagaG, WymiaryCm = @WymiaryCm
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", ps.ID);
                            cmd.Parameters.AddWithValue("@RodzajPrzynety", ps.RodzajPrzynety);
                            cmd.Parameters.AddWithValue("@Kolor", ps.Kolor);
                            cmd.Parameters.AddWithValue("@WagaG", ps.WagaG);
                            cmd.Parameters.AddWithValue("@WymiaryCm", ps.WymiaryCm <= 0 ? DBNull.Value : (object)ps.WymiaryCm);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case PrzynetaZaneta pz:
                        using (var cmd = new SqlCommand(@"
                            UPDATE PrzynetyZanety
                            SET RodzajPrzynety = @RodzajPrzynety, Smak = @Smak, WagaOpakowania = @WagaOpakowania
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", pz.ID);
                            cmd.Parameters.AddWithValue("@RodzajPrzynety", pz.RodzajPrzynety);
                            cmd.Parameters.AddWithValue("@Smak", pz.Smak);
                            cmd.Parameters.AddWithValue("@WagaOpakowania", pz.WagaOpakowania <= 0 ? DBNull.Value : (object)pz.WagaOpakowania);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case WyposazenieStanowiska ws:
                        using (var cmd = new SqlCommand(@"
                            UPDATE WyposazenieStanowiska
                            SET TypWyposazenia = @TypWyposazenia, Material = @Material, Wymiary = @Wymiary, PojemnoscLitry = @PojemnoscLitry
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", ws.ID);
                            cmd.Parameters.AddWithValue("@TypWyposazenia", ws.TypWyposazenia.ToString());
                            cmd.Parameters.AddWithValue("@Material", ws.Material);
                            cmd.Parameters.AddWithValue("@Wymiary", string.IsNullOrWhiteSpace(ws.Wymiary) ? DBNull.Value : (object)ws.Wymiary);
                            cmd.Parameters.AddWithValue("@PojemnoscLitry", ws.PojemnoscLitry <= 0 ? DBNull.Value : (object)ws.PojemnoscLitry);
                            cmd.ExecuteNonQuery();
                        }
                        break;

                    case ElektronikaISygnalizacja e:
                        using (var cmd = new SqlCommand(@"
                            UPDATE ElektronikaISygnalizacja
                            SET TypElektroniki = @TypElektroniki, Zasilanie = @Zasilanie, Wodoszczelnosc = @Wodoszczelnosc
                            WHERE ProduktID = @ProduktID;", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProduktID", e.ID);
                            cmd.Parameters.AddWithValue("@TypElektroniki", e.TypElektroniki.ToString());
                            cmd.Parameters.AddWithValue("@Zasilanie", e.Zasilanie);
                            cmd.Parameters.AddWithValue("@Wodoszczelnosc", string.IsNullOrWhiteSpace(e.Wodoszczelnosc) ? DBNull.Value : (object)e.Wodoszczelnosc);
                            cmd.ExecuteNonQuery();
                        }
                        break;
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Usun(int id)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Usuwa z podtabel przed tabelą bazową (działa nawet bez ON DELETE CASCADE)
                string[] podtabele =
                {
                    "Wedki", "Kolowrotki", "LinkiWedkarskie", "ZestawyKoncowe",
                    "PrzynetySztuczne", "PrzynetyZanety", "WyposazenieStanowiska", "ElektronikaISygnalizacja"
                };

                foreach (var tabela in podtabele)
                {
                    using var cmdSub = new SqlCommand($"DELETE FROM {tabela} WHERE ProduktID = @ID;", connection, transaction);
                    cmdSub.Parameters.AddWithValue("@ID", id);
                    cmdSub.ExecuteNonQuery();
                }

                using var cmdBase = new SqlCommand("DELETE FROM Produkty WHERE ID = @ID;", connection, transaction);
                cmdBase.Parameters.AddWithValue("@ID", id);
                cmdBase.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
