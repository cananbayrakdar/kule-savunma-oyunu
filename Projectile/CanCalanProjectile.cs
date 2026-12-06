using System;
using System.Drawing;

namespace Kule_Savunma_Oyunu.Projectile
{
    public class CanCalanProjectile : Projectile
    {
        private float collisionRadius = 8f;
        private int lifeStealPercent = 25; // %25 can çalma

        public CanCalanProjectile(PointF baslangic, Dusman.Dusman hedef, int hasar)
            : base(baslangic, hedef, hasar, 8f)
        {
        }

        public override bool Ilerle()
        {
            // Hedef yoksa sil
            if (Hedef == null || Hedef.OlduMu)
                return true;

            float dx = Hedef.Konum.X - Konum.X;
            float dy = Hedef.Konum.Y - Konum.Y;
            float mesafe = (float)Math.Sqrt(dx * dx + dy * dy);

            float step = Hiz;

            if (mesafe <= step)
            {
                // ÇARPTI
                Hedef.HasarAl(Hasar);

                // 🩸 CAN ÇALMA
                int kazanilanCan = (Hasar * lifeStealPercent) / 100;
                Form1 aktifForm = Application.OpenForms[0] as Form1;
                aktifForm?.CanEkle(kazanilanCan);

                return true;
            }

            // Hareket
            Konum.X += step * dx / mesafe;
            Konum.Y += step * dy / mesafe;

            // Ara çarpışma kontrolü
            foreach (var d in Form1.dusmanlar)
            {
                float mdx = d.Konum.X - Konum.X;
                float mdy = d.Konum.Y - Konum.Y;
                float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);

                if (mMesafe <= collisionRadius)
                {
                    d.HasarAl(Hasar);

                    int kazanilanCan = (Hasar * lifeStealPercent) / 100;
                    Form1 aktifForm = Application.OpenForms[0] as Form1;
                    aktifForm?.CanEkle(kazanilanCan);

                    return true;
                }
            }

            return false;
        }

        public override void Ciz(Graphics g)
        {
            using Font font = new Font("Segoe UI Emoji", 12, FontStyle.Bold);
            g.DrawString(
                "💔",
                font,
                Brushes.DarkRed,
                Konum.X - 8,
                Konum.Y - 10
            );
        }

    }
}
