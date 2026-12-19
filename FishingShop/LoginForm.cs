using FishingShop.Models;
using FishingShop.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FishingShop
{
    public class LoginForm : Form
    {
        private readonly TextBox _txtLogin;
        private readonly TextBox _txtHaslo;
        private readonly Button _btnZaloguj;
        private readonly Label _lblBlad;
        private readonly PracownikRepository _pracownikRepo = new();

        // Paleta barw: Fresh Sage & Emerald (spójna z Form1)
        private readonly Color _colHeader = Color.FromArgb(42, 102, 75);        // Świeża szmaragdowa zieleń
        private readonly Color _colAccent = Color.FromArgb(217, 119, 6);        // Ciepły bursztyn
        private readonly Color _colBg = Color.FromArgb(245, 248, 246);          // Bardzo jasne tło
        private readonly Color _colCard = Color.White;                          // Biała karta
        private readonly Color _colBorder = Color.FromArgb(220, 232, 224);      // Delikatna ramka
        private readonly Color _colPrimary = Color.FromArgb(52, 132, 96);       // Główny przycisk
        private readonly Color _colPrimaryHover = Color.FromArgb(42, 112, 81);  // Hover przycisku
        private readonly Color _colMuted = Color.FromArgb(110, 128, 119);       // Etykiety
        private readonly Color _colText = Color.FromArgb(28, 46, 36);           // Ciemny tekst

        public Pracownik? ZalogowanyPracownik { get; private set; }

        public LoginForm()
        {
            Text = "Big Fish — Logowanie";
            ClientSize = new Size(380, 390);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = _colBg;
            Font = new Font("Segoe UI", 9.5f);

            // Górny zielony nagłówek
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = _colHeader
            };

            var lblLogo = new Label
            {
                Text = "BIG FISH",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(380, 36),
                Location = new Point(0, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblSubLogo = new Label
            {
                Text = "PANEL ADMINISTRACYJNY SKLEPU",
                ForeColor = _colAccent,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(380, 20),
                Location = new Point(0, 58),
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.AddRange(new Control[] { lblLogo, lblSubLogo });

            // Biała karta z formularzem
            var card = new Panel
            {
                Location = new Point(28, 118),
                Size = new Size(324, 244),
                BackColor = _colCard
            };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(_colBorder, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var lblLogin = new Label
            {
                Text = "LOGIN",
                Location = new Point(24, 22),
                AutoSize = true,
                ForeColor = _colMuted,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };

            _txtLogin = new TextBox
            {
                Location = new Point(24, 42),
                Width = 276,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = _colText
            };

            var lblHaslo = new Label
            {
                Text = "HASŁO",
                Location = new Point(24, 86),
                AutoSize = true,
                ForeColor = _colMuted,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };

            _txtHaslo = new TextBox
            {
                Location = new Point(24, 106),
                Width = 276,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = _colText,
                UseSystemPasswordChar = true
            };

            _btnZaloguj = new Button
            {
                Text = "Zaloguj się",
                Location = new Point(24, 156),
                Size = new Size(276, 40),
                BackColor = _colPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            _btnZaloguj.MouseEnter += (_, _) => _btnZaloguj.BackColor = _colPrimaryHover;
            _btnZaloguj.MouseLeave += (_, _) => _btnZaloguj.BackColor = _colPrimary;
            _btnZaloguj.Click += BtnZaloguj_Click;

            _lblBlad = new Label
            {
                Location = new Point(24, 206),
                Size = new Size(276, 26),
                ForeColor = Color.FromArgb(190, 48, 48),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.AddRange(new Control[]
            {
                lblLogin, _txtLogin, lblHaslo, _txtHaslo, _btnZaloguj, _lblBlad
            });

            AcceptButton = _btnZaloguj;

            Controls.Add(card);
            Controls.Add(header);
        }

        private void BtnZaloguj_Click(object? sender, EventArgs e)
        {
            _lblBlad.Text = string.Empty;
            string login = _txtLogin.Text.Trim();
            string haslo = _txtHaslo.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(haslo))
            {
                _lblBlad.Text = "Wpisz login i hasło.";
                return;
            }

            try
            {
                var pracownik = _pracownikRepo.Zaloguj(login, haslo);
                if (pracownik == null)
                {
                    _lblBlad.Text = "Nieprawidłowy login lub hasło.";
                    return;
                }

                ZalogowanyPracownik = pracownik;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd połączenia z bazą:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}