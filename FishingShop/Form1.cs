using FishingShop.Data;
using FishingShop.Models;
using FishingShop.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace FishingShop
{
    public partial class Form1 : Form
    {
        private readonly Pracownik _pracownik;
        public bool CzyWylogowano { get; private set; }

        // Repozytoria
        private readonly ProduktRepository _produktRepo = new();
        private readonly KlientRepository _klientRepo = new();
        private readonly DostawcaRepository _dostawcaRepo = new();
        private readonly ZamowienieRepository _zamowienieRepo = new();
        private readonly DostawaRepository _dostawaRepo = new();

        // Dane w pamięci
        private List<ProduktWedkarski> _produkty = new();
        private List<Klient> _klienci = new();
        private List<Dostawca> _dostawcy = new();

        // Koszyki robocze
        private readonly List<PozycjaZamowienia> _koszykZamowienia = new();
        private readonly List<PozycjaDostawy> _koszykDostawy = new();

        // Paleta barw: Fresh Sage & Emerald
        private readonly Color _colSidebar = Color.FromArgb(42, 102, 75);
        private readonly Color _colSidebarHover = Color.FromArgb(54, 122, 91);
        private readonly Color _colSidebarActive = Color.FromArgb(68, 148, 112);
        private readonly Color _colAccent = Color.FromArgb(217, 119, 6);
        private readonly Color _colBg = Color.FromArgb(245, 248, 246);
        private readonly Color _colCard = Color.White;
        private readonly Color _colBorder = Color.FromArgb(220, 232, 224);
        private readonly Color _colPrimary = Color.FromArgb(52, 132, 96);
        private readonly Color _colPrimaryHover = Color.FromArgb(42, 112, 81);
        private readonly Color _colDanger = Color.FromArgb(190, 48, 48);
        private readonly Color _colDangerHover = Color.FromArgb(160, 38, 38);
        private readonly Color _colMuted = Color.FromArgb(110, 128, 119);
        private readonly Color _colText = Color.FromArgb(28, 46, 36);

        // Nawigacja (Sidebar + panele stron)
        private Panel _contentArea = null!;
        private Label _lblPageTitle = null!;
        private readonly List<Button> _navButtons = new();
        private Panel _pageProdukty = null!;
        private Panel _pageKlienci = null!;
        private Panel _pageZamowienia = null!;
        private Panel _pageDostawy = null!;
        private Panel _pageHistoria = null!;

        // Kontrolki: Produkty + KPI
        private DataGridView _dgvProdukty = null!;
        private TextBox _txtSzukajProdukt = null!;
        private ComboBox _cmbKategoriaProdukt = null!;
        private Label _lblKpiLiczba = null!;
        private Label _lblKpiWartosc = null!;
        private Label _lblKpiNiskiStan = null!;

        // Kontrolki: Klienci
        private DataGridView _dgvKlienci = null!;
        private TextBox _txtKlImie = null!;
        private TextBox _txtKlNazwisko = null!;
        private TextBox _txtKlTel = null!;
        private TextBox _txtKlEmail = null!;
        private TextBox _txtKlPzw = null!;
        private CheckBox _chkKlAktywnyPzw = null!;
        private int? _edytowanyKlientId;
        private Label _lblKlFormTitle = null!;
        private Button _btnKlZapisz = null!;

        // Kontrolki: Zamówienia
        private ComboBox _cmbZamKlient = null!;
        private ComboBox _cmbZamProdukt = null!;
        private NumericUpDown _numZamIlosc = null!;
        private TextBox _txtZamParagon = null!;
        private DataGridView _dgvZamKoszyk = null!;
        private Label _lblZamSuma = null!;

        // Kontrolki: Dostawy
        private ComboBox _cmbDostDostawca = null!;
        private ComboBox _cmbDostProdukt = null!;
        private NumericUpDown _numDostIlosc = null!;
        private NumericUpDown _numDostCena = null!;
        private TextBox _txtDostFaktura = null!;
        private DataGridView _dgvDostKoszyk = null!;
        private Label _lblDostSuma = null!;

        // Kontrolki: Historia
        private DataGridView _dgvHistZamowienia = null!;
        private DataGridView _dgvHistDostawy = null!;

        public Form1(Pracownik pracownik)
        {
            _pracownik = pracownik;

            Text = "Big Fish — Panel Administracyjny";
            Size = new Size(1260, 780);
            MinimumSize = new Size(1060, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _colBg;
            Font = new Font("Segoe UI", 9.5f);

            // 1. Sidebar
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = _colSidebar };

            var lblLogo = new Label
            {
                Text = "BIG FISH",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                Location = new Point(24, 24),
                AutoSize = true
            };
            var lblSubLogo = new Label
            {
                Text = "SKLEP WĘDKARSKI",
                ForeColor = _colAccent,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Location = new Point(26, 54),
                AutoSize = true
            };
            var separator = new Panel
            {
                Location = new Point(24, 80),
                Size = new Size(182, 1),
                BackColor = Color.FromArgb(72, 138, 106)
            };
            sidebar.Controls.AddRange(new Control[] { lblLogo, lblSubLogo, separator });

            int navY = 100;
            var btnNavProdukty = UtworzPrzyciskMenu("Produkty i Magazyn", navY, () => PokazStrone(_pageProdukty, "Produkty i Magazyn", 0)); navY += 46;
            var btnNavKlienci = UtworzPrzyciskMenu("Klienci i PZW", navY, () => PokazStrone(_pageKlienci, "Klienci i PZW", 1)); navY += 46;
            var btnNavZamowienia = UtworzPrzyciskMenu("Nowe Zamówienie", navY, () => PokazStrone(_pageZamowienia, "Nowe Zamówienie", 2)); navY += 46;
            var btnNavDostawy = UtworzPrzyciskMenu("Przyjęcie Dostawy", navY, () => PokazStrone(_pageDostawy, "Przyjęcie Dostawy", 3)); navY += 46;
            var btnNavHistoria = UtworzPrzyciskMenu("Historia Operacji", navY, () => { PokazStrone(_pageHistoria, "Historia Operacji", 4); ZaladujHistorie(); });

            _navButtons.AddRange(new[] { btnNavProdukty, btnNavKlienci, btnNavZamowienia, btnNavDostawy, btnNavHistoria });
            sidebar.Controls.AddRange(_navButtons.ToArray());

            // Stopka sidebara z przyciskiem Wyloguj
            var panelUser = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 104,
                BackColor = Color.FromArgb(32, 82, 59)
            };
            var lblUserRole = new Label
            {
                Text = "ZALOGOWANY PRACOWNIK",
                ForeColor = Color.FromArgb(196, 224, 209),
                Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                Location = new Point(20, 14),
                AutoSize = true
            };
            var lblUserName = new Label
            {
                Text = $"{_pracownik.Imie} {_pracownik.Nazwisko}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(20, 30),
                AutoSize = true
            };
            var btnWyloguj = StylujPrzycisk("Wyloguj się", Color.FromArgb(52, 112, 84), _colDanger, 190, 30);
            btnWyloguj.Location = new Point(20, 60);
            btnWyloguj.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnWyloguj.Click += (_, _) =>
            {
                CzyWylogowano = true;
                Close();
            };
            panelUser.Controls.AddRange(new Control[] { lblUserRole, lblUserName, btnWyloguj });
            sidebar.Controls.Add(panelUser);

            // 2. Górny pasek tytułu
            var topBar = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = _colCard };
            topBar.Paint += (_, e) =>
            {
                using var pen = new Pen(_colBorder, 1);
                e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };
            _lblPageTitle = new Label
            {
                Text = "Produkty i Magazyn",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = _colText,
                Location = new Point(24, 17),
                AutoSize = true
            };
            topBar.Controls.Add(_lblPageTitle);

            // 3. Obszar treści
            _contentArea = new Panel { Dock = DockStyle.Fill, BackColor = _colBg, Padding = new Padding(22) };

            _pageProdukty = ZbudujStroneProdukty();
            _pageKlienci = ZbudujStroneKlienci();
            _pageZamowienia = ZbudujStroneZamowienia();
            _pageDostawy = ZbudujStroneDostawy();
            _pageHistoria = ZbudujStroneHistoria();

            _contentArea.Controls.AddRange(new Control[] { _pageProdukty, _pageKlienci, _pageZamowienia, _pageDostawy, _pageHistoria });

            Controls.Add(_contentArea);
            Controls.Add(topBar);
            Controls.Add(sidebar);

            PokazStrone(_pageProdukty, "Produkty i Magazyn", 0);
            Load += (_, _) => OdswiezWszystkieDane();
        }

        // ==================== POMOCNIKI STYLU ====================

        private Button UtworzPrzyciskMenu(string tekst, int y, Action akcja)
        {
            var btn = new Button
            {
                Text = "   " + tekst,
                Location = new Point(0, y),
                Size = new Size(230, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(224, 240, 231),
                BackColor = _colSidebar,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btn.Click += (_, _) => akcja();
            btn.MouseEnter += (_, _) => { if (btn.BackColor != _colSidebarActive) btn.BackColor = _colSidebarHover; };
            btn.MouseLeave += (_, _) => { if (btn.BackColor != _colSidebarActive) btn.BackColor = _colSidebar; };
            return btn;
        }

        private void PokazStrone(Panel strona, string tytul, int aktywnyIndex)
        {
            _pageProdukty.Visible = false;
            _pageKlienci.Visible = false;
            _pageZamowienia.Visible = false;
            _pageDostawy.Visible = false;
            _pageHistoria.Visible = false;

            strona.Visible = true;
            strona.BringToFront();
            _lblPageTitle.Text = tytul;

            for (int i = 0; i < _navButtons.Count; i++)
            {
                bool active = i == aktywnyIndex;
                _navButtons[i].BackColor = active ? _colSidebarActive : _colSidebar;
                _navButtons[i].ForeColor = active ? Color.White : Color.FromArgb(224, 240, 231);
                _navButtons[i].Font = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private Panel UtworzKarte(DockStyle dock, int height = 0, int width = 0, Padding? padding = null)
        {
            var p = new Panel { Dock = dock, BackColor = _colCard, Padding = padding ?? new Padding(16) };
            if (height > 0) p.Height = height;
            if (width > 0) p.Width = width;
            p.Paint += (_, e) =>
            {
                using var pen = new Pen(_colBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            return p;
        }

        private Panel UtworzKarteKpi(string tytul, out Label lblWartosc, Color kolorWartosci)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = _colCard, Margin = new Padding(0, 0, 12, 0) };
            p.Paint += (_, e) =>
            {
                using var pen = new Pen(_colBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using var brush = new SolidBrush(kolorWartosci);
                e.Graphics.FillRectangle(brush, 0, 0, 5, p.Height);
            };

            var lblTytul = new Label
            {
                Text = tytul,
                Location = new Point(18, 12),
                AutoSize = true,
                ForeColor = _colMuted,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };
            lblWartosc = new Label
            {
                Text = "0",
                Location = new Point(18, 30),
                AutoSize = true,
                ForeColor = _colText,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold)
            };
            p.Controls.AddRange(new Control[] { lblTytul, lblWartosc });
            return p;
        }

        private Button StylujPrzycisk(string tekst, Color kolor, Color hoverKolor, int width = 150, int height = 36)
        {
            var btn = new Button
            {
                Text = tekst,
                Width = width,
                Height = height,
                BackColor = kolor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btn.MouseEnter += (_, _) => btn.BackColor = hoverKolor;
            btn.MouseLeave += (_, _) => btn.BackColor = kolor;
            return btn;
        }

        private DataGridView StylujTabele()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToOrderColumns = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                BackgroundColor = _colCard,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = _colBorder,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                RowTemplate = { Height = 36 },
                ColumnHeadersHeight = 40
            };

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(236, 244, 239),
                ForeColor = _colText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Padding(10, 0, 0, 0),
                SelectionBackColor = Color.FromArgb(236, 244, 239),
                SelectionForeColor = _colText
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = _colText,
                SelectionBackColor = Color.FromArgb(216, 238, 226),
                SelectionForeColor = _colText,
                Padding = new Padding(10, 0, 0, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(249, 252, 250),
                ForeColor = _colText,
                SelectionBackColor = Color.FromArgb(216, 238, 226),
                SelectionForeColor = _colText
            };

            return dgv;
        }

        private static void UstawSzerokosciKolumn(DataGridView dgv, Dictionary<string, int> szerokosci, int domyslna = 140)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.Width = szerokosci.TryGetValue(col.Name, out int w) ? w : domyslna;
                col.Resizable = DataGridViewTriState.False;
            }
        }

        // ==================== ŁADOWANIE DANYCH ====================

        private void OdswiezWszystkieDane()
        {
            try
            {
                _produkty = _produktRepo.PobierzWszystkie();
                _klienci = _klientRepo.PobierzWszystkich();
                _dostawcy = _dostawcaRepo.PobierzWszystkich();

                var wybranaKat = _cmbKategoriaProdukt?.SelectedItem?.ToString() ?? "Wszystkie kategorie";
                var kategorie = _produkty.Select(p => p.GetType().Name).Distinct().OrderBy(n => n).ToList();
                _cmbKategoriaProdukt.Items.Clear();
                _cmbKategoriaProdukt.Items.Add("Wszystkie kategorie");
                foreach (var kat in kategorie) _cmbKategoriaProdukt.Items.Add(kat);
                _cmbKategoriaProdukt.SelectedItem = _cmbKategoriaProdukt.Items.Contains(wybranaKat) ? wybranaKat : "Wszystkie kategorie";

                AktualizujKpi();
                WyswietlProdukty();
                WyswietlKlienci();
                OdswiezComboBoxy();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania danych:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AktualizujKpi()
        {
            int liczba = _produkty.Count;
            decimal wartosc = _produkty.Sum(p => p.Cena * p.IloscMagazynowa);
            int niskiStan = _produkty.Count(p => p.IloscMagazynowa < 5);

            _lblKpiLiczba.Text = liczba.ToString();
            _lblKpiWartosc.Text = $"{wartosc:C0}";
            _lblKpiNiskiStan.Text = $"{niskiStan} szt.";
        }

        private void OdswiezComboBoxy()
        {
            _cmbZamKlient.Items.Clear();
            _cmbZamKlient.Items.Add("— Klient detaliczny (brak rabatu) —");
            foreach (var k in _klienci) _cmbZamKlient.Items.Add(k);
            _cmbZamKlient.SelectedIndex = 0;

            _cmbZamProdukt.DataSource = null;
            _cmbZamProdukt.DataSource = _produkty.ToList();
            _cmbZamProdukt.DisplayMember = "Nazwa";

            _cmbDostProdukt.DataSource = null;
            _cmbDostProdukt.DataSource = _produkty.ToList();
            _cmbDostProdukt.DisplayMember = "Nazwa";

            _cmbDostDostawca.DataSource = null;
            _cmbDostDostawca.DataSource = _dostawcy.ToList();
            _cmbDostDostawca.DisplayMember = "NazwaFirmy";
        }

        // ==================== STRONA 1: PRODUKTY ====================

        private Panel ZbudujStroneProdukty()
        {
            var page = new Panel { Dock = DockStyle.Fill, BackColor = _colBg };

            var kpiPanel = new TableLayoutPanel { Dock = DockStyle.Top, Height = 74, ColumnCount = 3, RowCount = 1, BackColor = _colBg };
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4f));
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            kpiPanel.Controls.Add(UtworzKarteKpi("LICZBA PRODUKTÓW", out _lblKpiLiczba, _colPrimary), 0, 0);
            kpiPanel.Controls.Add(UtworzKarteKpi("WARTOŚĆ MAGAZYNU", out _lblKpiWartosc, _colAccent), 1, 0);
            kpiPanel.Controls.Add(UtworzKarteKpi("NISKI STAN (< 5 SZT.)", out _lblKpiNiskiStan, _colDanger), 2, 0);

            var spacerKpi = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = _colBg };

            var cardTop = UtworzKarte(DockStyle.Top, height: 64);
            var lblSzukaj = new Label { Text = "Szukaj:", Location = new Point(18, 22), AutoSize = true, ForeColor = _colText };
            _txtSzukajProdukt = new TextBox { Location = new Point(74, 19), Width = 250, Font = new Font("Segoe UI", 10f) };
            _txtSzukajProdukt.TextChanged += (_, _) => WyswietlProdukty();

            var lblKat = new Label { Text = "Kategoria:", Location = new Point(342, 22), AutoSize = true, ForeColor = _colText };
            _cmbKategoriaProdukt = new ComboBox { Location = new Point(416, 19), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            _cmbKategoriaProdukt.SelectedIndexChanged += (_, _) => WyswietlProdukty();

            var btnOdswiez = StylujPrzycisk("Odśwież", _colPrimary, _colPrimaryHover, 115, 32);
            btnOdswiez.Location = new Point(656, 16);
            btnOdswiez.Click += (_, _) => OdswiezWszystkieDane();

            var lblHint = new Label
            {
                Text = "",
                ForeColor = _colMuted,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cardTop.Resize += (_, _) => lblHint.Location = new Point(cardTop.Width - lblHint.Width - 18, 24);
            cardTop.Controls.AddRange(new Control[] { lblSzukaj, _txtSzukajProdukt, lblKat, _cmbKategoriaProdukt, btnOdswiez, lblHint });

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = _colBg };
            var cardGrid = UtworzKarte(DockStyle.Fill, padding: new Padding(1));
            _dgvProdukty = StylujTabele();
            _dgvProdukty.CellFormatting += DgvProdukty_CellFormatting;
            _dgvProdukty.CellDoubleClick += DgvProdukty_CellDoubleClick;
            cardGrid.Controls.Add(_dgvProdukty);

            page.Controls.Add(cardGrid);
            page.Controls.Add(spacer);
            page.Controls.Add(cardTop);
            page.Controls.Add(spacerKpi);
            page.Controls.Add(kpiPanel);
            return page;
        }

        private void WyswietlProdukty()
        {
            string fraza = _txtSzukajProdukt?.Text.Trim().ToLower() ?? "";
            string kat = _cmbKategoriaProdukt?.SelectedItem?.ToString() ?? "Wszystkie kategorie";

            _dgvProdukty.DataSource = _produkty
                .Where(p =>
                    (string.IsNullOrEmpty(fraza) || p.Nazwa.ToLower().Contains(fraza)) &&
                    (kat == "Wszystkie kategorie" || p.GetType().Name == kat))
                .Select(p => new
                {
                    p.ID,
                    p.Nazwa,
                    Kategoria = p.GetType().Name,
                    Cena = $"{p.Cena:C}",
                    Stan = p.IloscMagazynowa
                })
                .ToList();

            UstawSzerokosciKolumn(_dgvProdukty, new() { ["ID"] = 60, ["Nazwa"] = 360, ["Kategoria"] = 190, ["Cena"] = 120, ["Stan"] = 90 });
        }

        private void DgvProdukty_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _dgvProdukty.Columns[e.ColumnIndex].Name != "Stan") return;
            if (e.Value is not int stan) return;

            var row = _dgvProdukty.Rows[e.RowIndex];
            if (stan == 0)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                e.CellStyle.Font = new Font(_dgvProdukty.Font, FontStyle.Bold);
            }
            else if (stan < 5)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                e.CellStyle.Font = new Font(_dgvProdukty.Font, FontStyle.Bold);
            }
        }

        private void DgvProdukty_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(_dgvProdukty.Rows[e.RowIndex].Cells["ID"].Value);
            var produkt = _produkty.FirstOrDefault(p => p.ID == id);
            if (produkt == null) return;

            PokazOknoSzczegolowProduktu(produkt);
        }

        private void PokazOknoSzczegolowProduktu(ProduktWedkarski produkt)
        {
            using var dialog = new Form
            {
                Text = "Szczegóły produktu",
                ClientSize = new Size(460, 500),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = _colBg,
                Font = new Font("Segoe UI", 9.5f)
            };

            var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = _colSidebar };
            var lblKategoria = new Label
            {
                Text = FormatujNazweKategorii(produkt.GetType().Name).ToUpper(),
                Location = new Point(24, 18),
                AutoSize = true,
                ForeColor = _colAccent,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };
            var lblNazwa = new Label
            {
                Text = produkt.Nazwa,
                Location = new Point(24, 38),
                Size = new Size(412, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold)
            };
            header.Controls.AddRange(new Control[] { lblKategoria, lblNazwa });

            var contentWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 18, 20, 14), BackColor = _colBg };
            var card = new Panel { Dock = DockStyle.Fill, BackColor = _colCard, Padding = new Padding(18, 14, 18, 14), AutoScroll = true };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(_colBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var tabela = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, BackColor = _colCard };
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));

            void DodajNaglowekSekcji(string tekst)
            {
                var lbl = new Label
                {
                    Text = tekst,
                    AutoSize = true,
                    ForeColor = _colPrimary,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Margin = new Padding(0, tabela.RowCount > 0 ? 12 : 2, 0, 6)
                };
                int r = tabela.RowCount++;
                tabela.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tabela.Controls.Add(lbl, 0, r);
                tabela.SetColumnSpan(lbl, 2);
            }

            void DodajWiersz(string etykieta, string wartosc, Color? kolorWartosci = null, bool pogrubiony = false)
            {
                int r = tabela.RowCount++;
                tabela.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var lblKey = new Label { Text = etykieta, AutoSize = true, ForeColor = _colMuted, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(0, 4, 8, 4) };
                var lblVal = new Label { Text = wartosc, AutoSize = true, ForeColor = kolorWartosci ?? _colText, Font = new Font("Segoe UI", 9.5f, pogrubiony ? FontStyle.Bold : FontStyle.Regular), Margin = new Padding(0, 4, 0, 4) };
                tabela.Controls.Add(lblKey, 0, r);
                tabela.Controls.Add(lblVal, 1, r);
            }

            DodajNaglowekSekcji("INFORMACJE PODSTAWOWE");
            DodajWiersz("ID produktu", $"#{produkt.ID}");
            DodajWiersz("Producent", string.IsNullOrWhiteSpace(produkt.Producent) ? "—" : produkt.Producent);
            DodajWiersz("Cena", $"{produkt.Cena:C}", _colPrimary, true);
            Color kolorStanu = produkt.IloscMagazynowa == 0 ? _colDanger : produkt.IloscMagazynowa < 5 ? _colAccent : _colText;
            DodajWiersz("Stan magazynowy", $"{produkt.IloscMagazynowa} szt.", kolorStanu, true);

            var polaBazowe = new HashSet<string> { "ID", "Nazwa", "Cena", "Producent", "IloscMagazynowa" };
            var specyficzne = produkt.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => !polaBazowe.Contains(p.Name))
                .ToList();

            if (specyficzne.Count > 0)
            {
                DodajNaglowekSekcji("SPECYFIKACJA TECHNICZNA");
                foreach (var prop in specyficzne)
                {
                    var val = prop.GetValue(produkt);
                    string valText = val switch { null => "—", bool b => b ? "Tak" : "Nie", _ => val.ToString() ?? "—" };
                    DodajWiersz(FormatujEtykieteWlasciwosci(prop.Name), valText);
                }
            }

            card.Controls.Add(tabela);
            contentWrapper.Controls.Add(card);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 58, BackColor = _colBg };
            var btnZamknij = StylujPrzycisk("Zamknij", _colPrimary, _colPrimaryHover, 130, 36);
            btnZamknij.Location = new Point(dialog.ClientSize.Width - btnZamknij.Width - 20, 10);
            btnZamknij.Click += (_, _) => dialog.Close();
            footer.Controls.Add(btnZamknij);

            dialog.AcceptButton = btnZamknij;
            dialog.CancelButton = btnZamknij;
            dialog.Controls.Add(contentWrapper);
            dialog.Controls.Add(footer);
            dialog.Controls.Add(header);
            dialog.ShowDialog(this);
        }

        private static string FormatujNazweKategorii(string nazwa) => nazwa switch
        {
            "Wedka" => "Wędka",
            "Kolowrotek" => "Kołowrotek",
            "LinkaWedkarska" => "Linka wędkarska",
            "PrzynetaSztuczna" => "Przynęta sztuczna",
            "PrzynetaZaneta" => "Przynęta / zanęta",
            "ZestawKoncowy" => "Zestaw końcowy",
            "WyposazenieStanowiska" => "Wyposażenie stanowiska",
            "ElektronikaISygnalizacja" => "Elektronika i sygnalizacja",
            _ => System.Text.RegularExpressions.Regex.Replace(nazwa, "(?<!^)([A-Z])", " $1")
        };

        private static string FormatujEtykieteWlasciwosci(string nazwa) => nazwa switch
        {
            "DlugoscCm" => "Długość (cm)",
            "CiezarMinG" => "Ciężar wyrzutu min. (g)",
            "CiezarMaxG" => "Ciężar wyrzutu max. (g)",
            "IloscSekcji" => "Liczba sekcji",
            "MetodaPolowu" => "Metoda połowu",
            "PojemnoscLitry" => "Pojemność (l)",
            "TypWyposazenia" => "Typ wyposażenia",
            _ => System.Text.RegularExpressions.Regex.Replace(nazwa, "(?<!^)([A-Z])", " $1")
        };

        // ==================== STRONA 2: KLIENCI ====================

        private Panel ZbudujStroneKlienci()
        {
            var page = new Panel { Dock = DockStyle.Fill, BackColor = _colBg };

            var cardForm = UtworzKarte(DockStyle.Right, width: 325, padding: new Padding(18));
            _lblKlFormTitle = new Label
            {
                Text = "Dodaj nowego klienta",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = _colText,
                Location = new Point(18, 16),
                AutoSize = true
            };

            int y = 52;
            Label Lbl(string t) => new() { Text = t, Location = new Point(18, y), AutoSize = true, ForeColor = _colMuted, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            TextBox Txt() { var tb = new TextBox { Location = new Point(18, y + 19), Width = 286, Font = new Font("Segoe UI", 10f) }; y += 54; return tb; }

            var l1 = Lbl("IMIĘ"); _txtKlImie = Txt();
            var l2 = Lbl("NAZWISKO"); _txtKlNazwisko = Txt();
            var l3 = Lbl("TELEFON"); _txtKlTel = Txt();
            var l4 = Lbl("EMAIL"); _txtKlEmail = Txt();
            var l5 = Lbl("NR KARTY PZW (OPCJONALNIE)"); _txtKlPzw = Txt();

            _chkKlAktywnyPzw = new CheckBox { Text = "Aktywna karta PZW (rabat 10%)", Location = new Point(18, y + 2), AutoSize = true, ForeColor = _colText };
            y += 38;

            _btnKlZapisz = StylujPrzycisk("Zapisz klienta", _colPrimary, _colPrimaryHover, 286, 36);
            _btnKlZapisz.Location = new Point(18, y);
            _btnKlZapisz.Click += BtnZapiszKlienta_Click;
            y += 44;

            var btnNowy = StylujPrzycisk("Wyczyść / Nowy", _colMuted, Color.FromArgb(88, 105, 96), 286, 32);
            btnNowy.Location = new Point(18, y);
            btnNowy.Click += (_, _) => WyczyscFormularzKlienta();
            y += 40;

            var btnUsun = StylujPrzycisk("Usuń zaznaczonego", _colDanger, _colDangerHover, 286, 34);
            btnUsun.Location = new Point(18, y);
            btnUsun.Click += BtnUsunKlienta_Click;

            cardForm.Controls.AddRange(new Control[]
            {
                _lblKlFormTitle, l1, _txtKlImie, l2, _txtKlNazwisko, l3, _txtKlTel, l4, _txtKlEmail, l5, _txtKlPzw,
                _chkKlAktywnyPzw, _btnKlZapisz, btnNowy, btnUsun
            });

            var spacer = new Panel { Dock = DockStyle.Right, Width = 14, BackColor = _colBg };
            var cardGrid = UtworzKarte(DockStyle.Fill, padding: new Padding(1));
            _dgvKlienci = StylujTabele();
            _dgvKlienci.CellClick += DgvKlienci_CellClick;
            cardGrid.Controls.Add(_dgvKlienci);

            page.Controls.Add(cardGrid);
            page.Controls.Add(spacer);
            page.Controls.Add(cardForm);
            return page;
        }

        private void DgvKlienci_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(_dgvKlienci.Rows[e.RowIndex].Cells["ID"].Value);
            var k = _klienci.FirstOrDefault(x => x.ID == id);
            if (k == null) return;

            _edytowanyKlientId = k.ID;
            _txtKlImie.Text = k.Imie;
            _txtKlNazwisko.Text = k.Nazwisko;
            _txtKlTel.Text = k.Telefon;
            _txtKlEmail.Text = k.Email;
            _txtKlPzw.Text = k.NumerKartyPZW ?? "";
            _chkKlAktywnyPzw.Checked = k.CzyAktywnyPZW;
            _lblKlFormTitle.Text = $"Edycja klienta (ID: {k.ID})";
            _btnKlZapisz.Text = "Zapisz zmiany";
        }

        private void WyczyscFormularzKlienta()
        {
            _edytowanyKlientId = null;
            _txtKlImie.Clear(); _txtKlNazwisko.Clear(); _txtKlTel.Clear();
            _txtKlEmail.Clear(); _txtKlPzw.Clear(); _chkKlAktywnyPzw.Checked = false;
            _lblKlFormTitle.Text = "Dodaj nowego klienta";
            _btnKlZapisz.Text = "Zapisz klienta";
        }

        private void WyswietlKlienci()
        {
            _dgvKlienci.DataSource = _klienci.Select(k => new
            {
                k.ID,
                k.Imie,
                k.Nazwisko,
                k.Telefon,
                k.Email,
                KartaPZW = k.NumerKartyPZW ?? "-",
                Rabat10 = k.CzyAktywnyPZW ? "Tak" : "Nie"
            }).ToList();

            UstawSzerokosciKolumn(_dgvKlienci, new() { ["ID"] = 55, ["Imie"] = 110, ["Nazwisko"] = 130, ["Telefon"] = 115, ["Email"] = 190, ["KartaPZW"] = 135, ["Rabat10"] = 85 });
        }

        private void BtnZapiszKlienta_Click(object? sender, EventArgs e)
        {
            try
            {
                var k = new Klient(
                    _edytowanyKlientId ?? 0,
                    _txtKlImie.Text.Trim(),
                    _txtKlNazwisko.Text.Trim(),
                    _txtKlTel.Text.Trim(),
                    _txtKlEmail.Text.Trim(),
                    string.IsNullOrWhiteSpace(_txtKlPzw.Text) ? null : _txtKlPzw.Text.Trim(),
                    _chkKlAktywnyPzw.Checked
                );

                if (_edytowanyKlientId.HasValue)
                {
                    _klientRepo.Aktualizuj(k);
                    MessageBox.Show("Dane klienta zostały zaktualizowane.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _klientRepo.Dodaj(k);
                    MessageBox.Show("Klient został dodany.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                WyczyscFormularzKlienta();
                OdswiezWszystkieDane();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd: {ex.Message}", "Walidacja / Baza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUsunKlienta_Click(object? sender, EventArgs e)
        {
            if (_dgvKlienci.CurrentRow == null) return;
            int id = Convert.ToInt32(_dgvKlienci.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Usunąć wybranego klienta?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _klientRepo.Usun(id);
                    WyczyscFormularzKlienta();
                    OdswiezWszystkieDane();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Nie można usunąć klienta:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== STRONA 3: ZAMÓWIENIA ====================

        private Panel ZbudujStroneZamowienia()
        {
            var page = new Panel { Dock = DockStyle.Fill, BackColor = _colBg };

            var cardTop = UtworzKarte(DockStyle.Top, height: 128, padding: new Padding(18, 14, 18, 14));
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = _colCard };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            Panel Pole(string etykieta, Control kontrolka)
            {
                var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0), BackColor = _colCard };
                var lbl = new Label { Text = etykieta, Dock = DockStyle.Top, Height = 18, ForeColor = _colMuted, Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
                kontrolka.Dock = DockStyle.Top;
                kontrolka.Font = new Font("Segoe UI", 9.5f);
                p.Controls.Add(kontrolka);
                p.Controls.Add(lbl);
                return p;
            }

            _txtZamParagon = new TextBox { Text = $"PAR/{DateTime.Now:yyyyMMddHHmm}" };
            _cmbZamKlient = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbZamKlient.SelectedIndexChanged += (_, _) => OdswiezKoszykZamowienia();
            _cmbZamProdukt = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _numZamIlosc = new NumericUpDown { Minimum = 1, Maximum = 999, Value = 1 };

            var btnDodaj = StylujPrzycisk("Dodaj do koszyka", _colAccent, Color.FromArgb(180, 95, 5), 160, 32);
            btnDodaj.Dock = DockStyle.Bottom;
            btnDodaj.Click += BtnDodajDoZamowienia_Click;

            grid.Controls.Add(Pole("NR PARAGONU", _txtZamParagon), 0, 0);
            var pKlient = Pole("KLIENT", _cmbZamKlient);
            grid.Controls.Add(pKlient, 1, 0);
            grid.SetColumnSpan(pKlient, 3);

            var pProd = Pole("PRODUKT", _cmbZamProdukt);
            grid.Controls.Add(pProd, 0, 1);
            grid.SetColumnSpan(pProd, 2);
            grid.Controls.Add(Pole("ILOŚĆ", _numZamIlosc), 2, 1);

            var pBtn = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 16, 0, 2), BackColor = _colCard };
            pBtn.Controls.Add(btnDodaj);
            grid.Controls.Add(pBtn, 3, 1);
            cardTop.Controls.Add(grid);

            var cardBottom = UtworzKarte(DockStyle.Bottom, height: 68);
            _lblZamSuma = new Label { Text = "Do zapłaty: 0,00 zł", Location = new Point(18, 21), AutoSize = true, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = _colText };

            var btnUsunPoz = StylujPrzycisk("Usuń zaznaczoną", _colDanger, _colDangerHover, 145, 36);
            var btnWyczysc = StylujPrzycisk("Wyczyść koszyk", _colMuted, Color.FromArgb(88, 105, 96), 135, 36);
            var btnZapisz = StylujPrzycisk("Złóż zamówienie", _colPrimary, _colPrimaryHover, 175, 36);

            btnUsunPoz.Click += (_, _) =>
            {
                if (_dgvZamKoszyk.CurrentRow == null) return;
                _koszykZamowienia.RemoveAt(_dgvZamKoszyk.CurrentRow.Index);
                OdswiezKoszykZamowienia();
            };
            btnWyczysc.Click += (_, _) => { _koszykZamowienia.Clear(); OdswiezKoszykZamowienia(); };
            btnZapisz.Click += BtnZapiszZamowienie_Click;

            cardBottom.Resize += (_, _) =>
            {
                btnZapisz.Location = new Point(cardBottom.Width - btnZapisz.Width - 18, 16);
                btnWyczysc.Location = new Point(btnZapisz.Left - btnWyczysc.Width - 10, 16);
                btnUsunPoz.Location = new Point(btnWyczysc.Left - btnUsunPoz.Width - 10, 16);
            };
            cardBottom.Controls.AddRange(new Control[] { _lblZamSuma, btnUsunPoz, btnWyczysc, btnZapisz });

            var spacerTop = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = _colBg };
            var spacerBot = new Panel { Dock = DockStyle.Bottom, Height = 14, BackColor = _colBg };

            var cardGrid = UtworzKarte(DockStyle.Fill, padding: new Padding(1));
            _dgvZamKoszyk = StylujTabele();
            cardGrid.Controls.Add(_dgvZamKoszyk);

            page.Controls.Add(cardGrid);
            page.Controls.Add(spacerTop);
            page.Controls.Add(spacerBot);
            page.Controls.Add(cardTop);
            page.Controls.Add(cardBottom);
            return page;
        }

        private void BtnDodajDoZamowienia_Click(object? sender, EventArgs e)
        {
            if (_cmbZamProdukt.SelectedItem is not ProduktWedkarski produkt) return;
            int ilosc = (int)_numZamIlosc.Value;

            var istniejaca = _koszykZamowienia.FirstOrDefault(p => p.ProduktID == produkt.ID);
            int lacznaIlosc = (istniejaca?.Ilosc ?? 0) + ilosc;

            if (lacznaIlosc > produkt.IloscMagazynowa)
            {
                MessageBox.Show($"Brak wystarczającej ilości na magazynie (dostępne: {produkt.IloscMagazynowa}).", "Stan magazynowy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (istniejaca != null) istniejaca.Ilosc += ilosc;
            else _koszykZamowienia.Add(new PozycjaZamowienia(_koszykZamowienia.Count + 1, 0, produkt, ilosc));

            OdswiezKoszykZamowienia();
        }

        private void OdswiezKoszykZamowienia()
        {
            _dgvZamKoszyk.DataSource = _koszykZamowienia.Select(p => new
            {
                Produkt = p.Produkt.Nazwa,
                p.Ilosc,
                Cena = $"{p.Cena:C}",
                Wartosc = $"{p.ObliczWartoscPozycji():C}"
            }).ToList();

            UstawSzerokosciKolumn(_dgvZamKoszyk, new() { ["Produkt"] = 420, ["Ilosc"] = 90, ["Cena"] = 130, ["Wartosc"] = 140 });

            decimal suma = _koszykZamowienia.Sum(p => p.ObliczWartoscPozycji());
            var klient = _cmbZamKlient.SelectedItem as Klient;
            decimal rabat = (klient != null && klient.CzyAktywnyPZW) ? 0.1m : 0m;
            decimal doZaplaty = Math.Round(suma * (1 - rabat), 2);

            _lblZamSuma.Text = rabat > 0
                ? $"Brutto: {suma:C} | PZW -10% | Razem: {doZaplaty:C}"
                : $"Do zapłaty: {doZaplaty:C}";
        }

        private void BtnZapiszZamowienie_Click(object? sender, EventArgs e)
        {
            try
            {
                var klient = _cmbZamKlient.SelectedItem as Klient;
                var zam = new Zamowienie(0, _txtZamParagon.Text.Trim(), _pracownik, null, klient);
                zam.PozycjeZamowienia.AddRange(_koszykZamowienia);

                int id = _zamowienieRepo.Dodaj(zam);
                _koszykZamowienia.Clear();
                _txtZamParagon.Text = $"PAR/{DateTime.Now:yyyyMMddHHmm}";
                OdswiezKoszykZamowienia();
                OdswiezWszystkieDane();

                MessageBox.Show($"Zamówienie nr {id} zostało zapisane. Stany magazynowe zaktualizowane.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd zapisu zamówienia:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== STRONA 4: DOSTAWY ====================

        private Panel ZbudujStroneDostawy()
        {
            var page = new Panel { Dock = DockStyle.Fill, BackColor = _colBg };

            var cardTop = UtworzKarte(DockStyle.Top, height: 128, padding: new Padding(18, 14, 18, 14));
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = _colCard };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            Panel Pole(string etykieta, Control kontrolka)
            {
                var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0), BackColor = _colCard };
                var lbl = new Label { Text = etykieta, Dock = DockStyle.Top, Height = 18, ForeColor = _colMuted, Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
                kontrolka.Dock = DockStyle.Top;
                kontrolka.Font = new Font("Segoe UI", 9.5f);
                p.Controls.Add(kontrolka);
                p.Controls.Add(lbl);
                return p;
            }

            _txtDostFaktura = new TextBox { Text = $"PZ/{DateTime.Now:yyyyMMddHHmm}" };
            _cmbDostDostawca = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbDostProdukt = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _numDostIlosc = new NumericUpDown { Minimum = 1, Maximum = 9999, Value = 10 };
            _numDostCena = new NumericUpDown { DecimalPlaces = 2, Minimum = 0.01m, Maximum = 100000, Value = 50.00m };

            var btnDodaj = StylujPrzycisk("Dodaj pozycję", _colAccent, Color.FromArgb(180, 95, 5), 160, 32);
            btnDodaj.Dock = DockStyle.Bottom;
            btnDodaj.Click += BtnDodajDoDostawy_Click;

            grid.Controls.Add(Pole("NR FAKTURY PZ", _txtDostFaktura), 0, 0);
            var pDost = Pole("DOSTAWCA", _cmbDostDostawca);
            grid.Controls.Add(pDost, 1, 0);
            grid.SetColumnSpan(pDost, 3);

            grid.Controls.Add(Pole("PRODUKT", _cmbDostProdukt), 0, 1);
            grid.Controls.Add(Pole("ILOŚĆ", _numDostIlosc), 1, 1);
            grid.Controls.Add(Pole("CENA NETTO", _numDostCena), 2, 1);

            var pBtn = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 16, 0, 2), BackColor = _colCard };
            pBtn.Controls.Add(btnDodaj);
            grid.Controls.Add(pBtn, 3, 1);
            cardTop.Controls.Add(grid);

            var cardBottom = UtworzKarte(DockStyle.Bottom, height: 68);
            _lblDostSuma = new Label { Text = "Wartość netto: 0,00 zł", Location = new Point(18, 21), AutoSize = true, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = _colText };

            var btnUsunPoz = StylujPrzycisk("Usuń zaznaczoną", _colDanger, _colDangerHover, 145, 36);
            var btnWyczysc = StylujPrzycisk("Wyczyść listę", _colMuted, Color.FromArgb(88, 105, 96), 135, 36);
            var btnZapisz = StylujPrzycisk("Przyjmij dostawę", _colPrimary, _colPrimaryHover, 175, 36);

            btnUsunPoz.Click += (_, _) =>
            {
                if (_dgvDostKoszyk.CurrentRow == null) return;
                _koszykDostawy.RemoveAt(_dgvDostKoszyk.CurrentRow.Index);
                OdswiezKoszykDostawy();
            };
            btnWyczysc.Click += (_, _) => { _koszykDostawy.Clear(); OdswiezKoszykDostawy(); };
            btnZapisz.Click += BtnZapiszDostawe_Click;

            cardBottom.Resize += (_, _) =>
            {
                btnZapisz.Location = new Point(cardBottom.Width - btnZapisz.Width - 18, 16);
                btnWyczysc.Location = new Point(btnZapisz.Left - btnWyczysc.Width - 10, 16);
                btnUsunPoz.Location = new Point(btnWyczysc.Left - btnUsunPoz.Width - 10, 16);
            };
            cardBottom.Controls.AddRange(new Control[] { _lblDostSuma, btnUsunPoz, btnWyczysc, btnZapisz });

            var spacerTop = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = _colBg };
            var spacerBot = new Panel { Dock = DockStyle.Bottom, Height = 14, BackColor = _colBg };

            var cardGrid = UtworzKarte(DockStyle.Fill, padding: new Padding(1));
            _dgvDostKoszyk = StylujTabele();
            cardGrid.Controls.Add(_dgvDostKoszyk);

            page.Controls.Add(cardGrid);
            page.Controls.Add(spacerTop);
            page.Controls.Add(spacerBot);
            page.Controls.Add(cardTop);
            page.Controls.Add(cardBottom);
            return page;
        }

        private void BtnDodajDoDostawy_Click(object? sender, EventArgs e)
        {
            if (_cmbDostProdukt.SelectedItem is not ProduktWedkarski produkt) return;
            int ilosc = (int)_numDostIlosc.Value;
            decimal cena = _numDostCena.Value;

            var istniejaca = _koszykDostawy.FirstOrDefault(p => p.ProduktID == produkt.ID);
            if (istniejaca != null) { istniejaca.Ilosc += ilosc; istniejaca.CenaNetto = cena; }
            else _koszykDostawy.Add(new PozycjaDostawy(_koszykDostawy.Count + 1, 0, produkt, ilosc, cena));

            OdswiezKoszykDostawy();
        }

        private void OdswiezKoszykDostawy()
        {
            _dgvDostKoszyk.DataSource = _koszykDostawy.Select(p => new
            {
                Produkt = p.Produkt.Nazwa,
                p.Ilosc,
                CenaNetto = $"{p.CenaNetto:C}",
                Wartosc = $"{p.ObliczWartoscPozycji():C}"
            }).ToList();

            UstawSzerokosciKolumn(_dgvDostKoszyk, new() { ["Produkt"] = 420, ["Ilosc"] = 90, ["CenaNetto"] = 130, ["Wartosc"] = 140 });

            decimal suma = _koszykDostawy.Sum(p => p.ObliczWartoscPozycji());
            _lblDostSuma.Text = $"Wartość netto: {suma:C}";
        }

        private void BtnZapiszDostawe_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_cmbDostDostawca.SelectedItem is not Dostawca dostawca)
                    throw new InvalidOperationException("Wybierz dostawcę.");

                var dostawa = new Dostawa(0, _txtDostFaktura.Text.Trim(), dostawca, _pracownik);
                dostawa.PozycjeDostawy.AddRange(_koszykDostawy);

                int id = _dostawaRepo.Dodaj(dostawa);
                _koszykDostawy.Clear();
                _txtDostFaktura.Text = $"PZ/{DateTime.Now:yyyyMMddHHmm}";
                OdswiezKoszykDostawy();
                OdswiezWszystkieDane();

                MessageBox.Show($"Dostawa nr {id} została przyjęta. Stany magazynowe zwiększone.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd zapisu dostawy:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== STRONA 5: HISTORIA ====================

        private Panel ZbudujStroneHistoria()
        {
            var page = new Panel { Dock = DockStyle.Fill, BackColor = _colBg };

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = _colBg };
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            var cardZam = UtworzKarte(DockStyle.Fill, padding: new Padding(12));
            cardZam.Margin = new Padding(0, 0, 0, 10);
            var lblZam = new Label
            {
                Text = "Historia zamówień",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = _colText
            };
            _dgvHistZamowienia = StylujTabele();
            _dgvHistZamowienia.CellDoubleClick += DgvHistZamowienia_CellDoubleClick;
            cardZam.Controls.Add(_dgvHistZamowienia);
            cardZam.Controls.Add(lblZam);

            var cardDost = UtworzKarte(DockStyle.Fill, padding: new Padding(12));
            cardDost.Margin = new Padding(0, 6, 0, 0);
            var lblDost = new Label
            {
                Text = "Historia dostaw",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = _colText
            };
            _dgvHistDostawy = StylujTabele();
            _dgvHistDostawy.CellDoubleClick += DgvHistDostawy_CellDoubleClick;
            cardDost.Controls.Add(_dgvHistDostawy);
            cardDost.Controls.Add(lblDost);

            split.Controls.Add(cardZam, 0, 0);
            split.Controls.Add(cardDost, 0, 1);

            page.Controls.Add(split);
            return page;
        }

        private void ZaladujHistorie()
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();

                var dtZam = new DataTable();
                using (var da = new SqlDataAdapter("SELECT * FROM Zamowienia ORDER BY 1 DESC", conn))
                    da.Fill(dtZam);
                _dgvHistZamowienia.DataSource = dtZam;
                UstawSzerokosciKolumn(_dgvHistZamowienia, new(), 150);

                var dtDost = new DataTable();
                using (var da = new SqlDataAdapter("SELECT * FROM Dostawy ORDER BY 1 DESC", conn))
                    da.Fill(dtDost);
                _dgvHistDostawy.DataSource = dtDost;
                UstawSzerokosciKolumn(_dgvHistDostawy, new(), 150);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd ładowania historii:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvHistZamowienia_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = _dgvHistZamowienia.Rows[e.RowIndex];
            int zamowienieId = Convert.ToInt32(row.Cells[0].Value);
            string nrParagonu = row.Cells.Count > 1 ? row.Cells[1].Value?.ToString() ?? $"#{zamowienieId}" : $"#{zamowienieId}";

            PokazSzczegolyZamowienia(zamowienieId, nrParagonu);
        }

        private void PokazSzczegolyZamowienia(int zamowienieId, string tytulDokumentu)
        {
            var dtPozycje = new DataTable();
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT
                        p.Nazwa AS Produkt,
                        pz.Ilosc,
                        pz.Cena,
                        (pz.Ilosc * pz.Cena) AS Wartosc
                    FROM PozycjeZamowien pz
                    INNER JOIN Produkty p ON p.ID = pz.ProduktID
                    WHERE pz.ZamowienieID = @id";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", zamowienieId);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dtPozycje);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas pobierania pozycji zamówienia:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PokazOknoPozycji($"Szczegóły zamówienia #{zamowienieId}", "SZCZEGÓŁY ZAMÓWIENIA", $"{tytulDokumentu}  (ID: #{zamowienieId})", dtPozycje, "Cena", "Suma pozycji");
        }

        private void DgvHistDostawy_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = _dgvHistDostawy.Rows[e.RowIndex];
            int dostawaId = Convert.ToInt32(row.Cells[0].Value);
            string nrFaktury = row.Cells.Count > 1 ? row.Cells[1].Value?.ToString() ?? $"#{dostawaId}" : $"#{dostawaId}";

            PokazSzczegolyDostawy(dostawaId, nrFaktury);
        }

        private void PokazSzczegolyDostawy(int dostawaId, string tytulDokumentu)
        {
            var dtPozycje = new DataTable();
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT
                        p.Nazwa AS Produkt,
                        pd.Ilosc,
                        pd.CenaNetto,
                        (pd.Ilosc * pd.CenaNetto) AS Wartosc
                    FROM PozycjeDostaw pd
                    INNER JOIN Produkty p ON p.ID = pd.ProduktID
                    WHERE pd.DostawaID = @id";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", dostawaId);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dtPozycje);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas pobierania pozycji dostawy:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PokazOknoPozycji($"Szczegóły dostawy #{dostawaId}", "SZCZEGÓŁY DOSTAWY", $"{tytulDokumentu}  (ID: #{dostawaId})", dtPozycje, "CenaNetto", "Wartość netto");
        }

        private void PokazOknoPozycji(string tytulOkna, string podtytul, string naglowek, DataTable dtPozycje, string kolumnaCeny, string etykietaSumy)
        {
            using var dialog = new Form
            {
                Text = tytulOkna,
                ClientSize = new Size(680, 480),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = _colBg,
                Font = new Font("Segoe UI", 9.5f)
            };

            var header = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = _colSidebar };
            var lblSub = new Label
            {
                Text = podtytul,
                Location = new Point(22, 16),
                AutoSize = true,
                ForeColor = _colAccent,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };
            var lblTitle = new Label
            {
                Text = naglowek,
                Location = new Point(22, 36),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold)
            };
            header.Controls.AddRange(new Control[] { lblSub, lblTitle });

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18), BackColor = _colBg };
            var card = UtworzKarte(DockStyle.Fill, padding: new Padding(1));
            var dgv = StylujTabele();
            dgv.DataSource = dtPozycje;
            if (dgv.Columns.Count > 0)
            {
                UstawSzerokosciKolumn(dgv, new() { ["Produkt"] = 330, ["Ilosc"] = 75, [kolumnaCeny] = 110, ["Wartosc"] = 115 });
                if (dgv.Columns.Contains(kolumnaCeny)) dgv.Columns[kolumnaCeny].DefaultCellStyle.Format = "C2";
                if (dgv.Columns.Contains("Wartosc")) dgv.Columns["Wartosc"].DefaultCellStyle.Format = "C2";
            }
            card.Controls.Add(dgv);
            body.Controls.Add(card);

            decimal suma = 0;
            foreach (DataRow r in dtPozycje.Rows)
                if (r["Wartosc"] != DBNull.Value) suma += Convert.ToDecimal(r["Wartosc"]);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = _colCard };
            var lblSuma = new Label
            {
                Text = $"{etykietaSumy}: {suma:C2}",
                Location = new Point(20, 19),
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = _colText
            };
            var btnZamknij = StylujPrzycisk("Zamknij", _colPrimary, _colPrimaryHover, 125, 36);
            btnZamknij.Location = new Point(dialog.ClientSize.Width - btnZamknij.Width - 18, 12);
            btnZamknij.Click += (_, _) => dialog.Close();
            footer.Controls.AddRange(new Control[] { lblSuma, btnZamknij });

            dialog.AcceptButton = btnZamknij;
            dialog.CancelButton = btnZamknij;
            dialog.Controls.Add(body);
            dialog.Controls.Add(footer);
            dialog.Controls.Add(header);
            dialog.ShowDialog(this);
        }
    }
}