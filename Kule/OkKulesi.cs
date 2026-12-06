    using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Drawing; // Point ve PointF için gerekli
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Resources;
using Kule_Savunma_Oyunu.Projectile;
using Kule_Savunma_Oyunu.Dusman; // Dusman tipi için gerekli

namespace Kule_Savunma_Oyunu.Kule
{
    public class OkKulesi : Kule
    {
        private static Image cachedImage = null;

        public OkKulesi(Point konum) : base(konum)
        {
            Hasar = 15;
            Menzil = 150;
            AtesHizi = 2.0;
            Fiyat = 100;
            MenzilRengi = Color.Brown;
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

            Form1.projectiles.Add(new OkProjectile(
                new PointF(Konum.X, Konum.Y),
                hedef,
                Hasar
            ));
        }

        private static void EnsureImageLoaded()
        {
            if (cachedImage != null)
                return;

            // Öncelik: Project > Properties > Resources içinden al
            try
            {
                var res = Properties.Resources.okkulesi; // Resource adı: okkulesi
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
                Path.Combine(baseDir, "okkulesi.png"),
                Path.Combine(Application.StartupPath, "okkulesi.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "okkulesi.png"),
                Path.Combine(baseDir, "..", "..", "..", "Downloads", "okkulesi.png")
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

            // Fallback: üçgen ok, Boyut'a göre ölçekli
            PointF p1 = new PointF(Konum.X, Konum.Y - half);
            PointF p2 = new PointF(Konum.X - half, Konum.Y + half);
            PointF p3 = new PointF(Konum.X + half, Konum.Y + half);

            g.FillPolygon(Brushes.SaddleBrown, new PointF[] { p1, p2, p3 });
            g.DrawPolygon(Pens.Black, new PointF[] { p1, p2, p3 });
        }
    }
}
