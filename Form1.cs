using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Kule_Savunma_Oyunu.Dusman;
using Kule_Savunma_Oyunu.Kule;
using Kule_Savunma_Oyunu.Projectile;

namespace Kule_Savunma_Oyunu
{
    public partial class Form1 : Form
    {
        // =====================================================
        // OYUN DURUMU
        // =====================================================
        private int altin = 300;
        private int can = 20;
        private int maxCan = 25;
        private int skor = 0;
        private int dalga = 1;

        private bool dalgaBekliyor = false;
        private int beklemeSayaci = 0;

        // =====================================================
        // OYUN NESNELERİ
        // =====================================================
        public static List<Dusman.Dusman> dusmanlar = new();
        public static List<Projectile.Projectile> projectiles = new();
        private List<Kule.Kule> kuleler = new();

        private Kule.Kule seciliKuleNesnesi = null;
        private string seciliKule = null;

        // =====================================================
        // YOL (LOGICAL KOORDİNATLAR)
        // =====================================================
        private readonly List<Point> yolNoktalari = new()
        {
            new Point(0, 200),
            new Point(200, 200),
            new Point(200, 350),
            new Point(500, 350),
            new Point(500, 150),
            new Point(900, 150)
        };

        // =====================================================
        // KAMERA / ZOOM (ESKİ MANTIĞIN SAĞLAM HALİ)
        // =====================================================
        private Size logicalSize;           // oyun dünyasının referans boyutu
        private float viewScale = 1f;       // uniform scale
        private float viewOffsetX = 0f;     // center offset
        private float viewOffsetY = 0f;

        // true: yatayı doldur (senin önceki mantık), false: aspect fit
        private bool stretchToWidth = true;

        // =====================================================
        // UI SCALE (üst/alt panel büyüsün istiyorsan kalsın)
        // =====================================================
        private Size uiDesignSize;
        private readonly Dictionary<Control, Size> uiOriginalSizes = new();
        private readonly Dictionary<Control, Font> uiOriginalFonts = new();
        private readonly Dictionary<Control, Point> uiOriginalLocations = new();

        // =====================================================
        // MENZİL ÇİZİMİ (ZOOM'DAN ETKİLENMESİN)
        // =====================================================
        private bool drawRanges = true;          // istersen false yaparsın
        private int rangeCircleAlpha = 150;
        private float rangeCirclePenWidth = 2f;

        // =====================================================
        // CTOR
        // =====================================================
        public Form1()
        {
            InitializeComponent();

            // --- Double buffer (flicker azaltır)
            typeof(Panel).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null,
                panelOyun,
                new object[] { true }
            );

            // --- UI scale için tasarım boyunu yakala
            uiDesignSize = ClientSize;
            CaptureOriginalUi();
            UpdateUiScale();

         
            logicalSize = new Size(900, 450);

            // --- Başlangıç ekranı: Üst/alt gizli, oyun paneli açık (BUTON çalışsın!)
            panelUst.Visible = false;
            panelAlt.Visible = false;

            panelOyun.Enabled = true;           // <-- önemli: false olursa btnBasla click gelmez
            panelBaslangic.Visible = true;
            panelBaslangic.BringToFront();

            timerOyun.Stop();

            // Oyun başlatma hazırlığı (düşmanları şimdiden basmak istiyorsun diye burada)
            DalgaBaslat();

            // Resize olunca zoom güncelle
            panelOyun.Resize += (s, e) =>
            {
                UpdateViewTransform();
                panelOyun.Invalidate();
            };

            this.Resize += (s, e) =>
            {
                UpdateUiScale();
                UpdateViewTransform();
                panelOyun.Invalidate();
            };

            UpdateViewTransform();
        }

        // =====================================================
        // BAŞLA BUTONU
        // =====================================================
        private void btnBasla_Click(object sender, EventArgs e)
        {
            // Başlangıç panelini gizle (istersen Remove da yaparsın)
            panelBaslangic.Visible = false;

            panelUst.Visible = true;
            panelAlt.Visible = true;

            // zoom hesapla ve oyunu çalıştır
            UpdateViewTransform();

            timerOyun.Start();
            panelOyun.Invalidate();
        }

        // =====================================================
        // CAN EKLE (Can çalan kule burayı kullanıyor)
        // =====================================================
        public void CanEkle(int miktar)
        {
            can += miktar;
            if (can > maxCan) can = maxCan;
        }

        // =====================================================
        // DALGA
        // =====================================================
        private void DalgaBaslat()
        {
            int dusmanSayisi = 5 + (dalga - 1) * 2;
            int dusmanCan = 20 + (dalga - 1) * 20;
            int dusmanHiz = 2 + (dalga - 1);


            for (int i = 0; i < dusmanSayisi; i++)
            {
                dusmanlar.Add(new Dusman.Dusman(
                    dusmanCan,
                    dusmanHiz,
                    new Point(yolNoktalari[0].X - i * 40, yolNoktalari[0].Y)
                ));
            }

            lblDalga.Text = "Dalga: " + dalga;
        }

        // =====================================================
        // UI SCALE
        // =====================================================
        private void CaptureOriginalUi()
        {
            Control[] controls =
            {
                panelUst, panelAlt,panelBaslangic,btnBasla,label1,label2,label3,
                btnOk, btnTop, btnBuyu, btnCanCalan, btnYukselt,
                lblAltin, lblCan, lblDalga, lblSkor
            };

            foreach (var c in controls)
            {
                if (c == null) continue;
                uiOriginalSizes[c] = c.Size;
                uiOriginalFonts[c] = c.Font;
                uiOriginalLocations[c] = c.Location;

                if (c is Button b) b.AutoSize = false;
            }
        }

        private void UpdateUiScale()
        {
            if (uiDesignSize.Width <= 0 || uiDesignSize.Height <= 0) return;

            float scaleX = (float)ClientSize.Width / uiDesignSize.Width;
            float scaleY = (float)ClientSize.Height / uiDesignSize.Height;
            float scale = Math.Min(scaleX, scaleY);

            // panel yüksekliği min koru
            if (panelUst != null) panelUst.Height = Math.Max(40, (int)(uiOriginalSizes[panelUst].Height * scale));
            if (panelAlt != null) panelAlt.Height = Math.Max(70, (int)(uiOriginalSizes[panelAlt].Height * scale));

            foreach (var kv in uiOriginalSizes)
            {
                Control c = kv.Key;

                // BOYUT
                c.Size = new Size(
                    (int)(kv.Value.Width * scale),
                    (int)(kv.Value.Height * scale)
                );

                // FONT
                c.Font = new Font(
                    uiOriginalFonts[c].FontFamily,
                    uiOriginalFonts[c].Size * scale,
                    uiOriginalFonts[c].Style
                );

                // KONUM → SADECE DOCK'LU DEĞİLSE
                if (c.Dock == DockStyle.None)
                {
                    Point p = uiOriginalLocations[c];
                    c.Location = new Point(
                        (int)(p.X * scale),
                        (int)(p.Y * scale)
                    );
                }
            }

        }

        // =====================================================
        // VIEW TRANSFORM (ZOOM)
        // =====================================================
        private void UpdateViewTransform()
        {
            var client = panelOyun.ClientSize;
            if (client.Width <= 0 || client.Height <= 0) return;

            float sx = (float)client.Width / logicalSize.Width;
            float sy = (float)client.Height / logicalSize.Height;

            viewScale = stretchToWidth ? sx : Math.Min(sx, sy);

            // center
            viewOffsetX = (client.Width - logicalSize.Width * viewScale) / 2f;
            viewOffsetY = (client.Height - logicalSize.Height * viewScale) / 2f;
        }

        private void ApplyViewTransform(Graphics g)
        {
            UpdateViewTransform();
            g.TranslateTransform(viewOffsetX, viewOffsetY);
            g.ScaleTransform(viewScale, viewScale);
        }

        private PointF DeviceToLogical(Point device)
        {
            UpdateViewTransform();
            float lx = (device.X - viewOffsetX) / (viewScale <= 0 ? 1f : viewScale);
            float ly = (device.Y - viewOffsetY) / (viewScale <= 0 ? 1f : viewScale);
            return new PointF(lx, ly);
        }

        private PointF LogicalToDevice(Point logical)
        {
            UpdateViewTransform();
            return new PointF(
                viewOffsetX + logical.X * viewScale,
                viewOffsetY + logical.Y * viewScale
            );
        }

        // =====================================================
        // ÇİZİM
        // =====================================================
        private void panelOyun_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // --- OYUNU ZOOM İLE ÇİZ
            ApplyViewTransform(g);

            // Yol (logical)
            for (int i = 0; i < yolNoktalari.Count - 1; i++)
            {
                using var pen = new Pen(Color.Bisque, 35);
                pen.StartCap = pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(pen, yolNoktalari[i], yolNoktalari[i + 1]);
            }

            // Düşmanlar (logical)
            foreach (var d in dusmanlar)
                d.Ciz(g, 45);

            // Kuleler & projectiles (logical)
            foreach (var k in kuleler)
            {
                k.Ciz(g);
                // --- KULE SEVİYESİ ---
                string seviyeText = k.Seviye.ToString();

                using (var f = new Font("Arial", Math.Max(8, k.Boyut / 6), FontStyle.Bold))
                {
                    SizeF sz = g.MeasureString(seviyeText, f);

                    float tx = k.Konum.X - sz.Width / 2f;
                    float ty = k.Konum.Y - (k.Boyut / 2f) - sz.Height - 4f;

                    using (var bg = new SolidBrush(Color.FromArgb(160, Color.White)))
                    {
                        g.FillRectangle(bg, tx - 2, ty - 1, sz.Width + 4, sz.Height + 2);
                    }

                    g.DrawString(seviyeText, f, Brushes.DarkRed, tx, ty);
                }

            }
            // --- SEÇİLİ KULE ÇERÇEVESİ ---
            if (seciliKuleNesnesi != null)
            {
                int s = seciliKuleNesnesi.Boyut;
                int padding = Math.Max(6, s / 8);
                int half = s / 2;

                int rectX = seciliKuleNesnesi.Konum.X - half - padding;
                int rectY = seciliKuleNesnesi.Konum.Y - half - padding;
                int rectW = s + padding * 2;
                int rectH = s + padding * 2;

                using (var pen = new Pen(Color.Gold, Math.Max(2, s / 16)))
                {
                    g.DrawRectangle(pen, rectX, rectY, rectW, rectH);
                }
            }

            foreach (var p in projectiles)
                p.Ciz(g);

            // --- MENZİL: ZOOM'DAN ETKİLENMESİN (device space)
            g.ResetTransform();

            if (drawRanges)
            {
                foreach (var k in kuleler)
                {
                    if (k.Menzil <= 0) continue;

                    // merkez device koordinatı
                    PointF center = LogicalToDevice(k.Konum);

                    // radius: zoom yok -> doğrudan k.Menzil (pixel gibi davranır)
                    float r = k.Menzil;

                    using var pen = new Pen(Color.FromArgb(rangeCircleAlpha, k.MenzilRengi), rangeCirclePenWidth);
                    g.DrawEllipse(pen, center.X - r, center.Y - r, r * 2, r * 2);
                }
            }
        }

        // =====================================================
        // INPUT
        // =====================================================
        private void panelOyun_MouseClick(object sender, MouseEventArgs e)
        {
            // Başlangıç ekranındayken tıklamaları yeme
            if (panelBaslangic != null && panelBaslangic.Visible) return;

            PointF logical = DeviceToLogical(e.Location);

            // kule seçme
            foreach (var k in kuleler)
            {
                double d = Math.Sqrt(
                    Math.Pow(logical.X - k.Konum.X, 2) +
                    Math.Pow(logical.Y - k.Konum.Y, 2)
                );

                double hitRadius = k.Boyut / 2.0 + Math.Max(6.0, k.Boyut * 0.15);

                if (d < hitRadius)
                {
                    seciliKuleNesnesi = k;
                    return;
                }
            }

            if (seciliKule == null) return;

            Point place = new Point((int)Math.Round(logical.X), (int)Math.Round(logical.Y));

            if (seciliKule == "ok") { kuleler.Add(new OkKulesi(place)); altin -= 100; }
            else if (seciliKule == "top") { kuleler.Add(new TopKulesi(place)); altin -= 250; }
            else if (seciliKule == "buyu") { kuleler.Add(new BuyuKulesi(place)); altin -= 200; }
            else if (seciliKule == "can") { kuleler.Add(new CanCalanKule(place)); altin -= 220; }

            seciliKule = null;
        }

        // =====================================================
        // OYUN DÖNGÜSÜ
        // =====================================================
        private void timerOyun_Tick(object sender, EventArgs e)
        {
            if (panelBaslangic != null && panelBaslangic.Visible) return;

            if (dalgaBekliyor)
            {
                beklemeSayaci--;
                if (beklemeSayaci <= 0)
                {
                    dalgaBekliyor = false;
                    dalga++;
                    DalgaBaslat();
                }
                return;
            }

            foreach (var d in dusmanlar)
            {
                d.Ilerle(yolNoktalari);
                d.Animasyon();
            }

            foreach (var k in kuleler)
                k.Saldir(dusmanlar);

            for (int i = projectiles.Count - 1; i >= 0; i--)
                if (projectiles[i].Ilerle())
                    projectiles.RemoveAt(i);

            for (int i = dusmanlar.Count - 1; i >= 0; i--)
            {
                if (dusmanlar[i].OlduMu)
                {
                    altin += 20;
                    skor++;
                    dusmanlar.RemoveAt(i);
                }
            }

            for (int i = dusmanlar.Count - 1; i >= 0; i--)
            {
                if (dusmanlar[i].HedefeUlasti(yolNoktalari))
                {
                    can--;
                    dusmanlar.RemoveAt(i);
                }
            }

            if (dusmanlar.Count == 0 && !dalgaBekliyor)
            {
                dalgaBekliyor = true;
                beklemeSayaci = 40;
            }

            lblAltin.Text = "Altın: " + altin;
            lblCan.Text = "Can: " + can;
            lblSkor.Text = "Skor: " + skor;
            lblDalga.Text = "Dalga: " + dalga;

            if (can <= 0)
            {
                timerOyun.Stop();
                MessageBox.Show("Oyun Bitti!");
            }

            panelOyun.Invalidate();
        }

        // =====================================================
        // BUTONLAR
        // =====================================================
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (altin >= 100) seciliKule = "ok";
            else MessageBox.Show("Yeterli altın yok!");
        }

        private void btnTop_Click(object sender, EventArgs e)
        {
            if (altin >= 250) seciliKule = "top";
            else MessageBox.Show("Yeterli altın yok!");
        }

        private void btnBuyu_Click(object sender, EventArgs e)
        {
            if (altin >= 200) seciliKule = "buyu";
            else MessageBox.Show("Yeterli altın yok!");
        }

        private void btnCanCalan_Click(object sender, EventArgs e)
        {
            if (altin >= 220) seciliKule = "can";
            else MessageBox.Show("Yeterli altın yok!");
        }

        private void btnYukselt_Click(object sender, EventArgs e)
        {
            if (seciliKuleNesnesi == null)
            {
                MessageBox.Show("Önce bir kule seç!");
                return;
            }

            if (seciliKuleNesnesi.Seviye >= seciliKuleNesnesi.MaxSeviye)
            {
                MessageBox.Show("Kule zaten maksimum seviyede!");
                return;
            }

            int fiyat = seciliKuleNesnesi.UpgradeCost;

            if (altin >= fiyat)
            {
                altin -= fiyat;
                seciliKuleNesnesi.Yukselt();
            }
            else
            {
                MessageBox.Show("Yeterli altın yok!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateViewTransform();
        }
    }
}
