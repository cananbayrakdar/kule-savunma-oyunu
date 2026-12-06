using System;
using System.Drawing;

namespace Kule_Savunma_Oyunu.Projectile
{
    public class BuyuProjectile : Projectile
    {
        private float collisionRadius = 8f;

        public BuyuProjectile(PointF baslangic, Dusman.Dusman hedef, int hasar)
            : base(baslangic, hedef, hasar, 8f) { }

        public override bool Ilerle()
        {
            // Eğer hedef yoksa sil
            if (Hedef == null || Hedef.OlduMu)
            {
                // çevrede temasa bak
                foreach (var d in Form1.dusmanlar)
                {
                    float mdx = d.Konum.X - Konum.X;
                    float mdy = d.Konum.Y - Konum.Y;
                    float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                    if (mMesafe <= collisionRadius)
                    {
                        d.HasarAl(Hasar);
                        d.Yavaslat(0.5f, 40);
                        return true;
                    }
                }
                return true;
            }

            float dx = Hedef.Konum.X - Konum.X;
            float dy = Hedef.Konum.Y - Konum.Y;
            float mesafe = (float)Math.Sqrt(dx * dx + dy * dy);

            // Uçuş sırasında çevre kontrolü
            foreach (var d in Form1.dusmanlar)
            {
                float mdx = d.Konum.X - Konum.X;
                float mdy = d.Konum.Y - Konum.Y;
                float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                if (mMesafe <= collisionRadius)
                {
                    d.HasarAl(Hasar);
                    d.Yavaslat(0.5f, 40);
                    return true;
                }
            }

            float step = Hiz;
            if (mesafe <= step)
            {
                Konum = new PointF(Hedef.Konum.X, Hedef.Konum.Y);
                Hedef.HasarAl(Hasar);
                Hedef.Yavaslat(0.5f, 40);
                return true;
            }

            Konum.X += step * dx / mesafe;
            Konum.Y += step * dy / mesafe;

            // Hareket sonrası çarpışma kontrolü
            foreach (var d in Form1.dusmanlar)
            {
                float mdx = d.Konum.X - Konum.X;
                float mdy = d.Konum.Y - Konum.Y;
                float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                if (mMesafe <= collisionRadius)
                {
                    d.HasarAl(Hasar);
                    d.Yavaslat(0.5f, 40);
                    return true;
                }
            }

            return false;
        }

        public override void Ciz(Graphics g)
        {
            g.FillEllipse(Brushes.MediumPurple, Konum.X - 5, Konum.Y - 5, 10, 10);
        }
    }
}
