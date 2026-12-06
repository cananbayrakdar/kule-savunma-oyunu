using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using Kule_Savunma_Oyunu.Interfaces;
using Kule_Savunma_Oyunu.Projectile;

namespace Kule_Savunma_Oyunu.Kule
{
    public abstract class Kule : ISaldirilabilir, IYukseltilebilir
    {
        // private özellikler 
        private int hasar;
        private int menzil;
        private double atesHizi;
        private int seviye;
        private int fiyat;
        private Point konum;

        // Menzil rengini belirten özellik (varsayılan koyu yeşil)
        public virtual Color MenzilRengi { get; set; } = Color.DarkGreen;


        // public özellikler
        public int Hasar { get => hasar; protected set => hasar = value; }
        public int Menzil { get => menzil; protected set => menzil = value; }
        public int Fiyat { get => fiyat; protected set => fiyat = value; }
        public double AtesHizi { get => atesHizi; protected set => atesHizi = value; }
        public Point Konum { get => konum; protected set => konum = value; }
        public int Seviye { get => seviye; protected set => seviye = value; }
        public int AtesSayaci = 0;
        public int Boyut { get; set; } = 38; // varsayılan boyut

        // Maksimum görsel boyut (seviye ile aşılmasın)
        public int MaxBoyut { get; protected set; } = 50;

        // Maksimum seviye
        public int MaxSeviye { get; protected set; } = 4;

        // Sabit yükseltme ücreti (isteğe göre override edilebilir)
        public int UpgradeCost { get; protected set; } = 50;

        // constructor
        public Kule(Point konum)
        { 
            Konum = konum; 
            Seviye = 1; 
        }

        // abstract metotlar
        public abstract void Saldir(List<Dusman.Dusman> dusmanlar);

        // Kuleyi çizmek için virtual metot — Boyut'a göre çizim yapar
        public virtual void Ciz(Graphics g)
        {
            int half = Boyut / 2;
            g.FillRectangle(Brushes.Blue, Konum.X - half, Konum.Y - half, Boyut, Boyut);
            g.DrawRectangle(Pens.Black, Konum.X - half, Konum.Y - half, Boyut, Boyut);
        }

        public virtual void Yukselt()
        {
            // Maksimum seviyeyi aşma
            if (Seviye >= MaxSeviye)
                return;

            Seviye++;
            Hasar += 5;
            Menzil += 10;
            AtesHizi = Math.Max(0.2, AtesHizi - 0.1);

            // Boyutu oransal büyüt fakat MaxBoyut'u aşma
            int yeni = Math.Max(16, (int)(Boyut * 1.15));
            Boyut = Math.Min(MaxBoyut, yeni);
    
        }


    }

}
