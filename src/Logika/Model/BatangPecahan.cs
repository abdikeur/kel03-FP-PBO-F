using System;

namespace PecahanApp.Logika.Model
{
    public class BatangPecahan
    {
        public int Pembilang { get; private set; }
        public int Penyebut { get; private set; }

        public BatangPecahan(int pembilang, int penyebut)
        {
            if (penyebut <= 0)
            {
                throw new PecahanTidakValidException("Penyebut harus lebih besar dari 0");
            }

            if (pembilang < 0)
            {
                throw new PecahanTidakValidException("Pembilang tidak boleh negatif");
            }

            Pembilang = pembilang;
            Penyebut = penyebut;
        }

        public void Iris(int faktor)
        {
            if (faktor <= 1)
            {
                throw new PecahanTidakValidException("Faktor pengiris harus lebih besar dari 1");
            }

            Pembilang *= faktor;
            Penyebut *= faktor;
        }

        public void Gabung(int pembagi)
        {
            if (pembagi <= 1)
            {
                throw new PecahanTidakValidException("Faktor penggabung harus lebih besar dari 1");
            }

            if (Pembilang % pembagi != 0 || Penyebut % pembagi != 0)
            {
                throw new PecahanTidakValidException("Pembilang dan penyebut tidak habis dibagi oleh faktor penggabung");
            }

            Pembilang /= pembagi;
            Penyebut /= pembagi;
        }

        public BatangPecahan Sederhanakan()
        {
            if (Pembilang == 0)
            {
                return new BatangPecahan(0, 1);
            }

            int fpb = HitungFPB(Pembilang, Penyebut);
            return new BatangPecahan(Pembilang / fpb, Penyebut / fpb);
        }

        public bool SamaNilaiDengan(BatangPecahan lain)
        {
            if (lain == null)
            {
                return false;
            }

            return (long)Pembilang * lain.Penyebut == (long)lain.Pembilang * Penyebut;
        }

        private static int HitungFPB(int a, int b)
        {
            int x = Math.Abs(a);
            int y = Math.Abs(b);

            while (y != 0)
            {
                int sisa = x % y;
                x = y;
                y = sisa;
            }

            return x;
        }

        public override string ToString()
        {
            return $"{Pembilang}/{Penyebut}";
        }
    }
}