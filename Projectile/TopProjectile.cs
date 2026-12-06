using System;
using System.Drawing;
using System.Collections.Generic;
using Kule_Savunma_Oyunu.Dusman;

namespace Kule_Savunma_Oyunu.Projectile
{
    public class TopProjectile : Projectile
    {
        public float PatlamaYaricapi = 40f;
        private float collisionRadius = 10f; // merminin "dokunma" mesafesi

        public TopProjectile(PointF baslangic, Dusman.Dusman hedef, int hasar)
            : base(baslangic, hedef, hasar, 6f) { }

        public override bool Ilerle()
        {
            // Eğer hedef yoksa yine de çevredeki düşmanları kontrol edip patlat
            if (Hedef == null || Hedef.OlduMu)
            {
                // çevredeki düşmana çarptıysa patla, yoksa sil
                foreach (var d in Form1.dusmanlar)
                {
                    float mdx = d.Konum.X - Konum.X;
                    float mdy = d.Konum.Y - Konum.Y;
                    float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                    if (mMesafe <= collisionRadius)
                    {
                        Explode();
                        return true;
                    }
                }
                return true;
            }

            float dx = Hedef.Konum.X - Konum.X;
            float dy = Hedef.Konum.Y - Konum.Y;
            float mesafe = (float)Math.Sqrt(dx * dx + dy * dy);

            // Uçuş sırasında herhangi bir düşmana temas kontrolü (hedef dışı temasları da yakala)
            foreach (var d in Form1.dusmanlar)
            {
                float mdx = d.Konum.X - Konum.X;
                float mdy = d.Konum.Y - Konum.Y;
                float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                if (mMesafe <= collisionRadius)
                {
                    Explode();
                    return true;
                }
            }

            // Eğer adım hedefi geçecekse doğrudan hedefin konumuna git ve patla
            float step = Hiz;
            if (mesafe <= step)
            {
                Konum = new PointF(Hedef.Konum.X, Hedef.Konum.Y);
                Explode();
                return true;
            }

            // Normal hareket
            Konum.X += step * dx / mesafe;
            Konum.Y += step * dy / mesafe;

            // Hareket sonrası yakınlık kontrolü (hedef veya çevre)
            foreach (var d in Form1.dusmanlar)
            {
                float mdx = d.Konum.X - Konum.X;
                float mdy = d.Konum.Y - Konum.Y;
                float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                if (mMesafe <= collisionRadius)
                {
                    Explode();
                    return true;
                }
            }

            return false;
        }

        private void Explode()
        {
            foreach (var d in Form1.dusmanlar)
            {
                float mdx = d.Konum.X - Konum.X;
                float mdy = d.Konum.Y - Konum.Y;
                float mMesafe = (float)Math.Sqrt(mdx * mdx + mdy * mdy);
                if (mMesafe <= PatlamaYaricapi)
                    d.HasarAl(Hasar);
            }
        }

        public override void Ciz(Graphics g)
        {
            g.FillEllipse(Brushes.DarkGray, Konum.X - 6, Konum.Y - 6, 12, 12);
        }
    }
}
