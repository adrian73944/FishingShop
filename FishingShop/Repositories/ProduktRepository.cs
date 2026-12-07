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
        public List<ProduktWedkarski> PobierzWszystkieProdukty()
        {

            const string sql = @"
                select p.ID,p.Nazwa,p.Cena,p.Producent,p.IloscMagazynowa,p.MetodaPolowu,p.TypProduktu,
                    w.DlugoscCm,w.IloscSekcji,w.CiezarMinG,w.CiezarMaxG,
                    k.Rozmiar as RozmiarKolowrotka,k.IloscLozysk,k.Przelozenie,
                    l.RodzajLinki,l.DlugoscM,l.WytrzymaloscKg,l.SrednicaMm,
                    z.TypZestawu,z.Rozmiar as RozmiarZestawy,z.Ilosc,z.WagaG as WagaZestawy,
                    ps.RodzajPrzynety as RodzajPrzynetySztucznej,ps.Kolor,ps.WagaG as WagaPrzynety,ps.WymiaryCm,
                    pz.RodzajPrzynety as RodzajPrzynetyZanety,pz.Smak,pz.WagaOpakowania,
                    ws.TypWyposazenia,ws.Wymiary,ws.Material,ws.PojemnoscLitry,
                    e.TypElektroniki,e.Wodoszczelnosc,e.Zasilanie
                from Produkty p left join Wedki w on w.ProduktID=p.ID 
                    left join Kolowrotki k on k.ProduktID=p.ID
                    left join LinkiWedkarskie l on l.ProduktID=p.ID
                    left join ZestawyKoncowe z on z.ProduktID=p.ID 
                    left join PrzynetySztuczne ps on ps.ProduktID=p.ID
                    left join PrzynetyZanety pz on pz.ProduktID=p.ID
                    left join WyposazenieStanowiska ws on ws.ProduktID=p.ID
                    left join ElektronikaISygnalizacja e on e.ProduktID=p.ID;";
            var produkty = new List<ProduktWedkarski>();
            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while(reader.Read())
            {
                var id = reader.GetInt32(reader.GetOrdinal("ID"));
                var nazwa = reader.GetString(reader.GetOrdinal("Nazwa"));
                var cena = reader.GetDecimal(reader.GetOrdinal("Cena"));
                var producent = reader.GetString(reader.GetOrdinal("Producent"));
                var iloscMagazynowa = reader.GetInt32(reader.GetOrdinal("IloscMagazynowa"));
                var metodaPolowu = Enum.Parse<TypPolowu>(reader.GetString(reader.GetOrdinal("MetodaPolowu")), ignoreCase: true);
                var typProduktu = reader.GetString(reader.GetOrdinal("TypProduktu"));

                switch(typProduktu)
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
                        produkty.Add(new Kolowrotek(id, nazwa, cena, producent, iloscMagazynowa, iloscLozysk, przelozenie,rozmiarKolowrotka, metodaPolowu));
                        break;
                    case "LinkaWedkarska":
                        var rodzajLinki = Enum.Parse<TypLinki>(reader.GetString(reader.GetOrdinal("RodzajLinki")), ignoreCase: true);
                        var dlugoscM = reader.GetInt32(reader.GetOrdinal("DlugoscM"));
                        var wytrzymaloscKg = reader.GetInt32(reader.GetOrdinal("WytrzymaloscKg"));
                        var srednicaMm = reader.GetDouble(reader.GetOrdinal("SrednicaMm"));
                        produkty.Add(new LinkaWedkarska(id, nazwa, cena, producent, iloscMagazynowa,wytrzymaloscKg, srednicaMm, dlugoscM, rodzajLinki, metodaPolowu));
                        break;
                    case "ZestawKoncowy":
                        var typZestawKoncowy = Enum.Parse<ZestawKoncowyTyp>(reader.GetString(reader.GetOrdinal("TypZestawu")), ignoreCase: true);
                        var rozmiarZestawy = reader.GetString(reader.GetOrdinal("RozmiarZestawy"));
                        var ilosc = reader.GetInt32(reader.GetOrdinal("Ilosc"));
                        var wagaZestawy = reader.GetDouble(reader.GetOrdinal("WagaZestawy"));
                        produkty.Add(new ZestawKoncowy(id, nazwa, cena, producent, iloscMagazynowa, typZestawKoncowy, metodaPolowu, ilosc,rozmiarZestawy, wagaZestawy));
                        break;
                    case "PrzynetaSztuczna":
                        var rodzajPrzynetySztucznej = reader.GetString(reader.GetOrdinal("RodzajPrzynetySztucznej"));
                        var kolor = reader.GetString(reader.GetOrdinal("Kolor"));
                        var wagaPrzynetySztucznej = reader.GetDouble(reader.GetOrdinal("WagaPrzynety"));
                        var wymiaryCm = reader.GetDouble(reader.GetOrdinal("WymiaryCm"));
                        produkty.Add(new PrzynetaSztuczna(id, nazwa, cena, producent, iloscMagazynowa, rodzajPrzynetySztucznej, wagaPrzynetySztucznej, wymiaryCm, kolor, metodaPolowu));
                        break;
                    case "PrzynetaZaneta":
                        var rodzajPrzynetyZanety = reader.GetString(reader.GetOrdinal("RodzajPrzynetyZanety"));
                        var smak = reader.GetString(reader.GetOrdinal("Smak"));
                        var wagaOpakowania = reader.GetDouble(reader.GetOrdinal("WagaOpakowania"));
                        produkty.Add(new PrzynetaZaneta(id, nazwa, cena, producent, iloscMagazynowa, rodzajPrzynetyZanety, wagaOpakowania, smak, metodaPolowu));
                        break;
                    case "WyposazenieStanowiska":
                        var typWyposazeniaStanowiska = Enum.Parse<TypWyposazenia>(reader.GetString(reader.GetOrdinal("TypWyposazenia")), ignoreCase: true);
                        var wymiary = reader.GetString(reader.GetOrdinal("Wymiary"));
                        var material = reader.GetString(reader.GetOrdinal("Material"));
                        var pojemnoscLitry = reader.GetDouble(reader.GetOrdinal("PojemnoscLitry"));
                        produkty.Add(new WyposazenieStanowiska(id, nazwa, cena, producent, iloscMagazynowa, material, typWyposazeniaStanowiska, metodaPolowu, wymiary, pojemnoscLitry));
                        break;
                    case "ElektronikaISygnalizacja":
                        var typElektroniki = Enum.Parse<TypElektroniki>(reader.GetString(reader.GetOrdinal("TypElektroniki")), ignoreCase: true);
                        var wodoszczelnosc = reader.GetString(reader.GetOrdinal("Wodoszczelnosc"));
                        var zasilanie = reader.GetString(reader.GetOrdinal("Zasilanie"));
                        produkty.Add(new ElektronikaISygnalizacja(id, nazwa, cena, producent, iloscMagazynowa, typElektroniki, metodaPolowu, zasilanie, wodoszczelnosc));
                        break;
                }
            }

            return produkty;
        }
    }
}
