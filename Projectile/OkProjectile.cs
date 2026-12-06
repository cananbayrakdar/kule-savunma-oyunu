using System;
using System.Drawing;

namespace Kule_Savunma_Oyunu.Projectile
{
    public class OkProjectile : Projectile
    {
        public OkProjectile(PointF baslangic, Dusman.Dusman hedef, int hasar)
            : base(baslangic, hedef, hasar, 12f) { }

        public override bool Ilerle()
        {
            if (Hedef == null || Hedef.OlduMu)
                return true;

            float dx = Hedef.Konum.X - Konum.X;
            float dy = Hedef.Konum.Y - Konum.Y;
            float mesafe = (float)Math.Sqrt(dx * dx + dy * dy);

            if (mesafe < 5)
            {
                Hedef.HasarAl(Hasar);
                return true;
            }

            Konum.X += Hiz * dx / mesafe;
            Konum.Y += Hiz * dy / mesafe;

            return false;
        }

        public override void Ciz(Graphics g)
        {
            g.DrawLine(new Pen(Color.Black, 2),
                Konum.X, Konum.Y,
                Konum.X - 6, Konum.Y - 6);
        }
    }
}
