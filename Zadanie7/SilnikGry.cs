using System;
using System.Collections.Generic;

namespace SimpleRPG
{
    public abstract class Postac
    {
        public string Imie { get; set; }
        public int Poziom { get; set; }
        public int Zdrowie { get; protected set; }
        public int MaxZdrowie { get; protected set; }

        public bool CzyZyje => Zdrowie > 0;

        public Postac(string imie, int poziom, int maxZdrowie)
        {
            Imie = imie;
            Poziom = poziom;
            MaxZdrowie = maxZdrowie;
            Zdrowie = maxZdrowie;
        }

        public abstract int Atakuj();

        public virtual void OtrzymajObrazenia(int obrazenia)
        {
            Zdrowie -= obrazenia;
            if (Zdrowie < 0) Zdrowie = 0;
        }

        public void Wylecz()
        {
            Zdrowie = MaxZdrowie;
        }
    }

    public class Wojownik : Postac
    {
        private Random rnd = new Random();
        public Wojownik(string imie, int poziom) : base(imie, poziom, 150 + (poziom * 20)) { }

        public override int Atakuj()
        {
            return rnd.Next(15, 25) + (Poziom * 2);
        }
    }

    public class Mag : Postac
    {
        private Random rnd = new Random();
        public Mag(string imie, int poziom) : base(imie, poziom, 80 + (poziom * 10)) { }

        public override int Atakuj()
        {
            return rnd.Next(5, 45) + (Poziom * 3);
        }
    }

    public class Lucznik : Postac
    {
        private Random rnd = new Random();
        public Lucznik(string imie, int poziom) : base(imie, poziom, 100 + (poziom * 15)) { }

        public override int Atakuj()
        {
            return rnd.Next(18, 22) + (Poziom * 2);
        }
    }

    public class Gra
    {
        public Postac Gracz { get; private set; }
        public Postac Przeciwnik { get; private set; }
        private Random rnd = new Random();

        public void RozpocznijGre(string klasa, string imie)
        {
            switch (klasa)
            {
                case "Wojownik": Gracz = new Wojownik(imie, 1); break;
                case "Mag": Gracz = new Mag(imie, 1); break;
                case "Lucznik": Gracz = new Lucznik(imie, 1); break;
                default: Gracz = new Wojownik(imie, 1); break;
            }
            GenerujPrzeciwnika();
        }

        public void GenerujPrzeciwnika()
        {
            string[] imiona = { "Ogr", "Goblin", "Duch", "Zombie" };
            string imieP = imiona[rnd.Next(imiona.Length)];
            int typ = rnd.Next(3);
            int poziom = Gracz != null ? Gracz.Poziom : 1;

            switch (typ)
            {
                case 0: Przeciwnik = new Wojownik(imieP, poziom); break;
                case 1: Przeciwnik = new Mag(imieP, poziom); break;
                case 2: Przeciwnik = new Lucznik(imieP, poziom); break;
            }
        }

        public List<string> WykonajTure()
        {
            var log = new List<string>();
            if (!Gracz.CzyZyje || !Przeciwnik.CzyZyje) return log;

            int obrGracz = Gracz.Atakuj();
            Przeciwnik.OtrzymajObrazenia(obrGracz);
            log.Add($"[{Gracz.Imie}] uderza za {obrGracz} DMG!");

            if (Przeciwnik.CzyZyje)
            {
                int obrPrzeciwnik = Przeciwnik.Atakuj();
                Gracz.OtrzymajObrazenia(obrPrzeciwnik);
                log.Add($"[{Przeciwnik.Imie}] atakuje za {obrPrzeciwnik} DMG!");
            }
            else
            {
                log.Add($"*** {Przeciwnik.Imie} został POKONANY! ***");
                Gracz.Poziom++;
                log.Add($"[{Gracz.Imie}] awansuje na {Gracz.Poziom} poziom!");
            }

            if (!Gracz.CzyZyje)
            {
                log.Add($"*** ZGINĄŁEŚ! Koniec gry. ***");
            }

            return log;
        }
    }
}