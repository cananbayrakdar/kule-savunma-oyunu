using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Kule_Savunma_Oyunu.Dusman
{
    public class Dusman
    {
        private int can;
        private float hiz;
        public float OrjinalHiz;
        public float YavaslatmaKatsayisi = 1f;
        public int YavaslatmaSuresi = 0;

        public Point Konum { get; private set; }
        public int Can { get => can; set => can = value; }
        public int MaxCan { get; private set; }
        public float Hiz
        {
            get => hiz;
            set => hiz = value;
        }


        public int animOffset = 0;
        private bool animUp = true;

        // Görsel önbellek
        private static Image cachedImage = null;

        public Dusman(int can, int hiz, Point baslangic)
        {
            this.Can = can;
            this.hiz = hiz;
            this.Konum = baslangic;
            this.OrjinalHiz = hiz;
            this.MaxCan = can;
        }

        public void Animasyon()
        {
            if (animUp)
            {
                animOffset++;
                if (animOffset > 3) animUp = false;
            }
            else
            {
                animOffset--;
                if (animOffset < -3) animUp = true;
            }
        }

        private int hedefIndex = 0;

        public void Ilerle(List<Point> yol)
        {
            if (hedefIndex >= yol.Count)
                return;

            Point hedef = yol[hedefIndex];

            int dx = hedef.X - Konum.X;
            int dy = hedef.Y - Konum.Y;

            double mesafe = Math.Sqrt(dx * dx + dy * dy);

            // Hedefe ulaşabilecek kadar yakınsa doğrudan hedefe geç
            if (mesafe <= Hiz)
            {
                Konum = hedef;
                hedefIndex++;
            }
            else
            {
                double moveXf = Hiz * dx / mesafe;
                double moveYf = Hiz * dy / mesafe;

                int moveX = (int)Math.Round(moveXf);
                int moveY = (int)Math.Round(moveYf);

                if (moveX == 0 && dx != 0) moveX = Math.Sign(dx);
                if (moveY == 0 && dy != 0) moveY = Math.Sign(dy);

                Konum = new Point(Konum.X + moveX, Konum.Y + moveY);
            }


            if (YavaslatmaSuresi > 0)
            {
                YavaslatmaSuresi--;

                if (YavaslatmaSuresi == 0)
                {
                    // Yavaşlatma bitti → hız normale döner
                    YavaslatmaKatsayisi = 1f;
                    Hiz = OrjinalHiz;
                }
            }

        }

        public void HasarAl(int miktar)
        {
            Can -= miktar;
        }
        public bool OlduMu => can <= 0;
        public double MesafeHesapla(Point kuleKonum)
        {
            int dx = Konum.X - kuleKonum.X;
            int dy = Konum.Y - kuleKonum.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public bool HedefeUlasti(List<Point> yol)
        {
            return hedefIndex >= yol.Count;
        }
        public void Yavaslat(float katsayi, int sure)
        {
            // Eğer zaten daha güçlü bir yavaşlatma varsa, yenisini uygulama
            if (katsayi < YavaslatmaKatsayisi)
            {
                YavaslatmaKatsayisi = katsayi;
                YavaslatmaSuresi = sure;
                Hiz = OrjinalHiz * katsayi;
            }
        }

        // Resmi yükle (ilk erişimde)
        private static void EnsureImageLoaded()
        {
            if (cachedImage != null)
                return;

            // 1) Tercih edilen: Properties.Resources içinde eklenmişse al
            try
            {
                var res = Properties.Resources.ResourceManager.GetObject("dusman");
                if (res is Image imgRes)
                {
                    cachedImage = imgRes;
                    return;
                }
            }
            catch
            {
                // yoksa diğer yollar denenir
            }

            // 2) Bilinen dosya yollarını dene
            string[] candidates = new[]
            {
                Path.Combine(Application.StartupPath, "dusman.png"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dusman.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "dusman.png"),
                Path.Combine("..","..","..","Downloads","dusman.png")
            };

            foreach (var p in candidates)
            {
                try
                {
                    var full = Path.GetFullPath(p);
                    if (File.Exists(full))
                    {
                        cachedImage = Image.FromFile(full);
                        return;
                    }
                }
                catch { }
            }
        }

        // Düşmanı çiz (Form1.panelOyun_Paint'ten çağır)
        public void Ciz(Graphics g, int dusmanBoyutu)
        {
            EnsureImageLoaded();

            int yaricap = dusmanBoyutu / 2;
            int drawX = Konum.X - yaricap;
            int drawY = Konum.Y - yaricap - animOffset;

            if (cachedImage != null)
            {
                try
                {
                    g.DrawImage(cachedImage, drawX, drawY, dusmanBoyutu, dusmanBoyutu);
                    // Konturun resmin dışına taşmaması için içe doğru küçük bir inset uyguluyoruz
                    int inset = Math.Max(1, dusmanBoyutu / 20); // boyuta göre uygun bir inset
                    var rectX = drawX + inset;
                    var rectY = drawY + inset;
                    var rectSize = dusmanBoyutu - inset * 2;
                    if (rectSize > 0)
                    {
                        using (var pen = new Pen(Color.Empty, 1f))
                        {
                            g.DrawEllipse(pen, rectX, rectY, rectSize, rectSize);
                        }
                    }
                    return;
                }
                catch
                {
                    // çizimde hata olursa fallback'a devam
                }
            }

            // Fallback: eskiden olduğu gibi dolgu elips, fakat yine inset ile kontur çiz
            g.FillEllipse(new SolidBrush(Color.FromArgb(0, 0, 139)),
                drawX,
                drawY,
                dusmanBoyutu,
                dusmanBoyutu);

            int insetFallback = Math.Max(1, dusmanBoyutu / 20);
            int rx = drawX + insetFallback;
            int ry = drawY + insetFallback;
            int rSize = dusmanBoyutu - insetFallback * 2;
            if (rSize > 0)
                g.DrawEllipse(Pens.Black, rx, ry, rSize, rSize);
        }
    }
}
