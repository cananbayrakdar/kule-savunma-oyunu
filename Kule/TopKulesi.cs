using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Kule_Savunma_Oyunu.Projectile;

namespace Kule_Savunma_Oyunu.Kule
{
    public class TopKulesi : Kule
    {
        private static Image cachedImage = null;

        public TopKulesi(Point konum) : base(konum)
        {
            Hasar = 50;
            Menzil = 120;
            AtesHizi = 3.0;
            Fiyat = 250;
            MenzilRengi = Color.Gray;
        }

        public override void Saldir(List<Dusman.Dusman> dusmanlar)
        {
            var hedef = dusmanlar
                .Where(d => d.Can > 0 && d.MesafeHesapla(Konum) <= Menzil)
                .OrderBy(d => d.MesafeHesapla(Konum))
                .FirstOrDefault();

            if (hedef == null)
                return;

            if (AtesSayaci > 0)
            {
                AtesSayaci--;
                return;
            }

            AtesSayaci = (int)(60 / AtesHizi);

            Form1.projectiles.Add(new TopProjectile(
                new PointF(Konum.X, Konum.Y),
                hedef,
                Hasar
            ));
        }

        private static void EnsureImageLoaded()
        {
            if (cachedImage != null)
                return;

            //Project > Properties > Resources içinden al
            try
            {
                var res = Properties.Resources.topcukulesi; // Resource adı: topcukulesi
                if (res != null)
                {
                    cachedImage = res;
                    return;
                }
            }
            catch { }

            // Fallback: çalışma dizininde ara
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new[]
            {
                Path.Combine(baseDir, "topcukulesi.png"),
                Path.Combine(Application.StartupPath, "topcukulesi.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "topcukulesi.png"),
                Path.Combine(baseDir, "..", "..", "..", "Downloads", "topcukulesi.png")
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

            // Fallback: top + namlu, Boyut'a göre ölçekli
            g.FillEllipse(Brushes.DarkGray, Konum.X - half, Konum.Y - half, size, size);

            int barrelW = Math.Max(4, size / 8);
            int barrelH = Math.Max(6, size / 3);
            g.FillRectangle(Brushes.DimGray, Konum.X - barrelW / 2, Konum.Y - half - barrelH + 6, barrelW, barrelH);
            g.DrawEllipse(Pens.Black, Konum.X - half, Konum.Y - half, size, size);
        }
       
    }
}
