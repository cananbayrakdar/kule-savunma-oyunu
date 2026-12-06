using Kule_Savunma_Oyunu.Projectile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Kule_Savunma_Oyunu.Kule
{
    public class BuyuKulesi : Kule
    {
        // Önbelleklenen resim
        private static Image cachedImage = null;

        public BuyuKulesi(Point konum) : base(konum)
        {
            Hasar = 25;
            Menzil = 130;
            AtesHizi = 2.5;
            Fiyat = 200;
            MenzilRengi = Color.CadetBlue;
        }

        public override void Saldir(List<Dusman.Dusman> dusmanlar)
        {
            var hedefler = dusmanlar
                .Where(d => d.Can > 0 && d.MesafeHesapla(Konum) <= Menzil)
                .OrderBy(d => d.MesafeHesapla(Konum))
                .Take(5)
                .ToList();

            if (hedefler.Count == 0)
                return;

            if (AtesSayaci > 0)
            {
                AtesSayaci--;
                return;
            }

            AtesSayaci = (int)(60 / AtesHizi);

            foreach (var hedef in hedefler)
            {
                Form1.projectiles.Add(new BuyuProjectile(
                    new PointF(Konum.X, Konum.Y),
                    hedef,
                    Hasar
                ));
            }
        }

        private static void EnsureImageLoaded()
        {
            if (cachedImage != null)
                return;

            // 1) Öncelik: Project > Properties > Resources içine eklediyseniz
            try
            {
                var res = Properties.Resources.buyukulesi; // Resource adı: buyukulesi
                if (res != null)
                {
                    cachedImage = res;
                    return;
                }
            }
            catch { }

            // 2) Fallback: çalışma dizininde dosya arama
            string[] candidates = new[]
            {
                Path.Combine(Application.StartupPath, "buyukulesi.png"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "buyukulesi.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "buyukulesi.png"),
                Path.Combine("..","..","..","Downloads","buyukulesi.png")
            };

            foreach (var p in candidates)
            {
                try
                {
                    if (File.Exists(p))
                    {
                        cachedImage = Image.FromFile(p);
                        return;
                    }
                }
                catch { }
            }
        }

        public override void Ciz(Graphics g)
        {
            EnsureImageLoaded();

            int size = Boyut;
            int half = size / 2;

            if (cachedImage != null)
            {
                g.DrawImage(cachedImage, Konum.X - half, Konum.Y - half, size, size);
                return;
            }

            // Resim yoksa vektörel çizim, boyuta göre ölçekli
            g.FillEllipse(Brushes.MediumPurple, Konum.X - half, Konum.Y - half, size, size);
            g.DrawEllipse(Pens.Purple, Konum.X - half, Konum.Y - half, size, size);
        }
    }
}
