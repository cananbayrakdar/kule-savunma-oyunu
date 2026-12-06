using System;
using System.Drawing;
using Kule_Savunma_Oyunu.Dusman;

namespace Kule_Savunma_Oyunu.Projectile
{
    public abstract class Projectile
    {
        public PointF Konum;
        public Dusman.Dusman Hedef;
        public float Hiz;
        public int Hasar;

        public Projectile(PointF baslangic, Dusman.Dusman hedef, int hasar, float hiz)
        {
            Konum = baslangic;
            Hedef = hedef;
            Hasar = hasar;
            Hiz = hiz;
        }

        public abstract bool Ilerle();   // true dönerse silinecek
        public abstract void Ciz(Graphics g);
    }
}

