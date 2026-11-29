using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly LogYoneticisi _logYoneticisi = new LogYoneticisi();
        private bool _kayitAktif = true;

        // Midnight Cyber Renk Paleti
        private readonly Color _bgAna = Color.FromArgb(13, 17, 23);
        private readonly Color _bgKart = Color.FromArgb(22, 27, 34);
        private readonly Color _bgGiris = Color.FromArgb(30, 37, 46);
        private readonly Color _renkTurkuaz = Color.FromArgb(0, 229, 255);
        private readonly Color _renkMor = Color.FromArgb(163, 113, 247);
        private readonly Color _renkYesil = Color.FromArgb(46, 160, 67);
        private readonly Color _renkTuruncu = Color.FromArgb(210, 153, 34);
        private readonly Color _renkKirmizi = Color.FromArgb(218, 54, 51);
        private readonly Color _yaziAna = Color.FromArgb(230, 237, 243);
        private readonly Color _yaziSoluk = Color.FromArgb(139, 148, 158);

        private Button _btnDurum = null!;
        private Label _lblSonTusDeger = null!;
        private Label _lblToplamDeger = null!;
        private Label _lblEnSikDeger = null!;
        private TextBox _txtTestAlani = null!;
        private DataGridView _dgvLoglar = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            OlaylariBagla();
        }

        private void ArayuzuOlustur()
        {
            Text = "YMH219 — Klavye Olay Analiz Konsolu (Key Event Logger)";
            Size = new Size(1060, 660);
            MinimumSize = new Size(920, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bgAna;
            ForeColor = _yaziAna;
            Font = new Font("Segoe UI", 9.5f);
            KeyPreview = true;

            // 1. Üst Başlık ve Kayıt Kontrol Çubuğu
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = _bgKart,
                Padding = new Padding(20, 12, 20, 12)
            };

            Label lblBaslik = new Label
            {
                Text = "⌨  KEY EVENT LOGGER // MIDNIGHT CONSOLE",
                Font = new Font("Consolas", 13f, FontStyle.Bold),
                ForeColor = _renkTurkuaz,
                AutoSize = true,
                Location = new Point(20, 13)
            };

            Label lblAltBaslik = new Label
            {
                Text = "Uygulama içi KeyDown • KeyPress • KeyUp gerçek zamanlı yakalama ve analiz motoru",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = _yaziSoluk,
                AutoSize = true,
                Location = new Point(22, 38)
            };

            _btnDurum = new Button
            {
                Text = "●  KAYIT AKTİF (Duraklat)",
                Size = new Size(210, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlUst.Width - 230, 15),
                BackColor = _renkYesil,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnDurum.FlatAppearance.BorderSize = 0;
            _btnDurum.Click += (s, e) => KayitDurumunuDegistir();

            pnlUst.Controls.AddRange(new Control[] { lblBaslik, lblAltBaslik, _btnDurum });

            // 2. İstatistik Kartları Paneli
            TableLayoutPanel tlpKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 105,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(15, 12, 15, 6),
                BackColor = _bgAna
            };
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));

            Panel kartSonTus = KartOlustur("SON BASILAN TUŞ", "[ BEKLENİYOR ]", _renkTurkuaz, out _lblSonTusDeger);
            Panel kartToplam = KartOlustur("TOPLAM OLAY SAYISI", "0", _renkMor, out _lblToplamDeger);
            Panel kartEnSik = KartOlustur("EN SIK BASILAN TUŞ", "-", _yaziAna, out _lblEnSikDeger);

            tlpKartlar.Controls.Add(kartSonTus, 0, 0);
            tlpKartlar.Controls.Add(kartToplam, 1, 0);
            tlpKartlar.Controls.Add(kartEnSik, 2, 0);

            // 3. Alt Eylem Çubuğu
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                BackColor = _bgKart,
                Padding = new Padding(20, 10, 20, 10)
            };

            Label lblBilgi = new Label
            {
                Text = "İpucu: Ctrl, Shift, Alt kombinasyonlarını ve özel tuşları (Enter, Esc, F1-F12) test edebilirsiniz.",
                ForeColor = _yaziSoluk,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Button btnTemizle = ButonOlustur("🗑  Logları Temizle", _renkKirmizi, 160);
            btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTemizle.Location = new Point(pnlAlt.Width - 365, 11);
            btnTemizle.Click += (s, e) => LoglariTemizle();

            Button btnKaydet = ButonOlustur("💾  Dışa Aktar (.CSV / .TXT)", _renkMor, 185);
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Location = new Point(pnlAlt.Width - 195, 11);
            btnKaydet.Click += (s, e) => RaporuKaydet();

            pnlAlt.Controls.AddRange(new Control[] { lblBilgi, btnTemizle, btnKaydet });

            // 4. Orta Çift Panelli İçerik Alanı
            SplitContainer splitOrta = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 320,
                SplitterWidth = 8,
                BackColor = _bgAna,
                Padding = new Padding(18, 6, 18, 12)
            };

            // Sol Panel: Test Editörü
            Panel pnlSol = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgKart,
                Padding = new Padding(14)
            };

            Label lblTestBaslik = new Label
            {
                Text = "CANLI YAZIM TEST ALANI",
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = _renkMor,
                Dock = DockStyle.Top,
                Height = 26
            };

            _txtTestAlani = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                BackColor = _bgGiris,
                ForeColor = _yaziAna,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 11f),
                ScrollBars = ScrollBars.Vertical,
                PlaceholderText = "Buraya yazmaya başlayın veya herhangi bir tuşa basın..."
            };

            pnlSol.Controls.Add(_txtTestAlani);
            pnlSol.Controls.Add(lblTestBaslik);

            // Sağ Panel: Canlı Olay Tablosu
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgKart,
                Padding = new Padding(14)
            };

            Label lblTabloBaslik = new Label
            {
                Text = "GERÇEK ZAMANLI OLAY AKIŞI (EVENT STREAM)",
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = _renkTurkuaz,
                Dock = DockStyle.Top,
                Height = 26
            };

            _dgvLoglar = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = _bgGiris,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(48, 54, 61),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                Font = new Font("Consolas", 9.5f)
            };

            _dgvLoglar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 27, 34);
            _dgvLoglar.ColumnHeadersDefaultCellStyle.ForeColor = _renkTurkuaz;
            _dgvLoglar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _dgvLoglar.ColumnHeadersHeight = 32;

            _dgvLoglar.DefaultCellStyle.BackColor = _bgGiris;
            _dgvLoglar.DefaultCellStyle.ForeColor = _yaziAna;
            _dgvLoglar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 55, 72);
            _dgvLoglar.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvLoglar.RowTemplate.Height = 28;

            _dgvLoglar.Columns.Add("Zaman", "Zaman");
            _dgvLoglar.Columns.Add("Olay", "Olay Türü");
            _dgvLoglar.Columns.Add("Tus", "Tuş Adı");
            _dgvLoglar.Columns.Add("Kod", "KeyCode");
            _dgvLoglar.Columns.Add("Karakter", "Karakter");
            _dgvLoglar.Columns.Add("Modifiers", "Yardımcı Tuşlar");

            _dgvLoglar.Columns["Zaman"].FillWeight = 18;
            _dgvLoglar.Columns["Olay"].FillWeight = 15;
            _dgvLoglar.Columns["Tus"].FillWeight = 20;
            _dgvLoglar.Columns["Kod"].FillWeight = 12;
            _dgvLoglar.Columns["Karakter"].FillWeight = 13;
            _dgvLoglar.Columns["Modifiers"].FillWeight = 22;

            pnlSag.Controls.Add(_dgvLoglar);
            pnlSag.Controls.Add(lblTabloBaslik);

            splitOrta.Panel1.Controls.Add(pnlSol);
            splitOrta.Panel2.Controls.Add(pnlSag);

            Controls.Add(splitOrta);
            Controls.Add(tlpKartlar);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
        }

        private Panel KartOlustur(string baslik, string ilkDeger, Color vurguRengi, out Label lblDeger)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgKart,
                Margin = new Padding(5),
                Padding = new Padding(14, 10, 14, 10)
            };

            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = _yaziSoluk,
                Dock = DockStyle.Top,
                Height = 18
            };

            lblDeger = new Label
            {
                Text = ilkDeger,
                Font = new Font("Consolas", 14f, FontStyle.Bold),
                ForeColor = vurguRengi,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblBaslik);
            return kart;
        }

        private Button ButonOlustur(string metin, Color arkaPlan, int genislik)
        {
            Button btn = new Button
            {
                Text = metin,
                Size = new Size(genislik, 36),
                BackColor = arkaPlan,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void OlaylariBagla()
        {
            KeyDown += Form1_KeyDown;
            KeyPress += Form1_KeyPress;
            KeyUp += Form1_KeyUp;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!_kayitAktif) return;

            string modifiers = YardimciTuslariGetir(e);
            string gorunenTus = modifiers == "Yok" ? $"[ {e.KeyCode} ]" : $"[ {modifiers} + {e.KeyCode} ]";
            _lblSonTusDeger.Text = gorunenTus;

            KayitIsleniyor(new TusKaydi
            {
                Zaman = DateTime.Now,
                OlayTuru = "KeyDown",
                TusAdi = e.KeyCode.ToString(),
                TusKodu = e.KeyValue,
                Karakter = "-",
                YardimciTuslar = modifiers
            }, _renkMor);
        }

        private void Form1_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!_kayitAktif) return;

            string karakterMetni = char.IsControl(e.KeyChar)
                ? $"Kontrol (#{(int)e.KeyChar})"
                : $"'{e.KeyChar}'";

            KayitIsleniyor(new TusKaydi
            {
                Zaman = DateTime.Now,
                OlayTuru = "KeyPress",
                TusAdi = "-",
                TusKodu = e.KeyChar,
                Karakter = karakterMetni,
                YardimciTuslar = ModifierKeys == Keys.None ? "Yok" : ModifierKeys.ToString()
            }, _renkTurkuaz);
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (!_kayitAktif) return;

            KayitIsleniyor(new TusKaydi
            {
                Zaman = DateTime.Now,
                OlayTuru = "KeyUp",
                TusAdi = e.KeyCode.ToString(),
                TusKodu = e.KeyValue,
                Karakter = "-",
                YardimciTuslar = YardimciTuslariGetir(e)
            }, _yaziSoluk);
        }

        private void KayitIsleniyor(TusKaydi kayit, Color satirRengi)
        {
            _logYoneticisi.KayitEkle(kayit);

            int satirIndeksi = _dgvLoglar.Rows.Add(
                kayit.ZamanMetni,
                kayit.OlayTuru,
                kayit.TusAdi,
                kayit.TusKodu,
                kayit.Karakter,
                kayit.YardimciTuslar
            );

            _dgvLoglar.Rows[satirIndeksi].Cells["Olay"].Style.ForeColor = satirRengi;
            _dgvLoglar.FirstDisplayedScrollingRowIndex = satirIndeksi;

            _lblToplamDeger.Text = _logYoneticisi.ToplamKayitSayisi.ToString();
            _lblEnSikDeger.Text = _logYoneticisi.EnSikBasilanTusuBul();
        }

        private static string YardimciTuslariGetir(KeyEventArgs e)
        {
            var liste = new System.Collections.Generic.List<string>();
            if (e.Control) liste.Add("Ctrl");
            if (e.Shift) liste.Add("Shift");
            if (e.Alt) liste.Add("Alt");
            return liste.Count == 0 ? "Yok" : string.Join(" + ", liste);
        }

        private void KayitDurumunuDegistir()
        {
            _kayitAktif = !_kayitAktif;
            if (_kayitAktif)
            {
                _btnDurum.Text = "●  KAYIT AKTİF (Duraklat)";
                _btnDurum.BackColor = _renkYesil;
            }
            else
            {
                _btnDurum.Text = "❚❚  DURAKLATILDI (Devam Et)";
                _btnDurum.BackColor = _renkTuruncu;
            }
        }

        private void LoglariTemizle()
        {
            _logYoneticisi.Temizle();
            _dgvLoglar.Rows.Clear();
            _txtTestAlani.Clear();
            _lblSonTusDeger.Text = "[ BEKLENİYOR ]";
            _lblToplamDeger.Text = "0";
            _lblEnSikDeger.Text = "-";
        }

        private void RaporuKaydet()
        {
            if (_logYoneticisi.ToplamKayitSayisi == 0)
            {
                MessageBox.Show("Dışa aktarılacak henüz bir klavye kaydı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Klavye Olay Raporunu Kaydet",
                Filter = "CSV Tablo Dosyası (*.csv)|*.csv|Metin Raporu (*.txt)|*.txt",
                FileName = $"KeyLog_Rapor_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _logYoneticisi.DosyayaAktar(sfd.FileName);
                MessageBox.Show("Klavye olay kayıtları başarıyla dışa aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}