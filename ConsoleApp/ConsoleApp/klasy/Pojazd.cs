using ConsoleApp.narzędzia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.klasy
{
    internal abstract class Pojazd
    {
        Generator generator = Generator.pobierzInstancje();
        Trajektoria trajektoria = new Trajektoria();
        public bool w_podrozy { get; private set; }
        
        private CancellationTokenSource cancellationTokenSource;
        private CancellationToken cancellationToken;
        public Pojazd() {
            w_podrozy = false;
        }
        void zarejestruj_przejazd() {
            w_podrozy = true; //tu powinno zaczac sie odpytywanie pojazdu o pozycje co jakis czas
        }
        void zarejestruj_przystanek(decimal x, decimal y) {
            DateTime teraz = DateTime.Now;
            trajektoria.dodaj_punkt(new Punkt() { Dlugosc = x, Szerokosc = y, t = teraz});
        }
        void zarejestruj_koniec() {
            w_podrozy = false;
        }

        public void rozpocznijPrzejazd()
        {
            if (!w_podrozy)
            {
                cancellationTokenSource = new CancellationTokenSource(); //pojazd jest wielokrotnego uzytku
                cancellationToken = cancellationTokenSource.Token;
                //tu uruchamiamy wstek ktory co iles bedzie informowal o tym gdzie pojazd sie znajduje 
                jedź();
            }
        }

        public void zakonczPrzejazd()
        {
            if (w_podrozy)
            {
                //zatrzymuje watek za pomoca cancellation token
                cancellationTokenSource.Cancel();
            }
        }

        private async Task jedź() {
            zarejestruj_przejazd();

            (decimal x_poczatkowe, decimal y_poczatkowe) = generator.generujPoczątekTrasy();
            zarejestruj_przystanek(x_poczatkowe, y_poczatkowe);
            decimal x_poprzednie = x_poczatkowe;
            decimal y_poprzednie = y_poczatkowe;

            while (!cancellationToken.IsCancellationRequested) {
                try
                {
                    //to generator generuje kolejny punkt trasy
                    (decimal x, decimal y) = generator.generujLokalizacje(x_poprzednie, y_poprzednie);
                    //idziemy dalej
                    zarejestruj_przystanek(x, y);
                    //powtarzamy co krok
                    x_poprzednie = x;
                    y_poprzednie = y;
                    await Task.Delay(5000, cancellationToken);
                }
                catch (OperationCanceledException) 
                { 
                    //anulowanie w trakcie oczekiwania
                }
            }

            zarejestruj_koniec();
        } 
    }
}
