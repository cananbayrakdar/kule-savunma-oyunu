using Kule_Savunma_Oyunu.Projectile;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Kule_Savunma_Oyunu.Kule
{
    public class CanCalanKule : Kule
    {
        public CanCalanKule(Point konum) : base(konum)
        {
            Hasar = 20;
            Menzil = 130;
            AtesHizi = 1.5;
            Fiyat = 220;
            MenzilRengi = Color.DarkRed;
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

            // ✅ SADECE MERMİ FIRLAT
            Form1.projectiles.Add(
                new CanCalanProjectile(
                    new PointF(Konum.X, Konum.Y),
                    hedef,
                    Hasar
                )
            );
        }

        public override void Ciz(Graphics g)
        {
            int size = Boyut;
            int half = size / 2;

            g.FillEllipse(Brushes.DarkRed, Konum.X - half, Konum.Y - half, size, size);
            g.DrawEllipse(Pens.Black, Konum.X - half, Konum.Y - half, size, size);

            using var f = new Font("Arial", Math.Max(10, size / 3), FontStyle.Bold);
            g.DrawString("♥", f, Brushes.White,
                Konum.X - size / 6, Konum.Y - size / 3);
        }
    }
}
